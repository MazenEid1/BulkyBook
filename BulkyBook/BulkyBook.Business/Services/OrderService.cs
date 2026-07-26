using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using BulkyBookWeb.Data;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BulkyBook.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

       

        public async Task<OrderHeader> CreateOrderAsync(OrderHeader orderHeader)
        {
             _context.OrderHeaders.Add(orderHeader);
            await _context.SaveChangesAsync();
            return orderHeader;
        }


        public async Task<IEnumerable<OrderHeader>> GetAllOrderAsync(string? userId = null, string? status = null, bool includeUser = false, bool includeDetails = false)
        {
            var Query = _context.OrderHeaders.AsQueryable();

            if (includeUser)
            {
                Query = Query.Include(x => x.ApplicationUser);
            }

            if (includeDetails)
            {
                Query = Query.Include(x => x.OrderDetails).ThenInclude(x => x.Product);
            }

            if (!string.IsNullOrEmpty(userId))
            {
                Query = Query.Where(x => x.ApplicationUserId == userId);
            }

            if (!string.IsNullOrEmpty(status) && status.ToLower() != "all")
            {
                if (status.ToLower() == "cancelled")
                {
                    Query = Query.Where(u => u.OrderStatus == SD.StatusCancelled || u.OrderStatus == SD.StatusRefunded);
                }
                else
                {
                    Query = Query.Where(u => u.OrderStatus.ToLower() == status.ToLower());
                }
            }

            return await Query.ToListAsync();
        }

        public async Task<OrderHeader?> GetOrderByIdAsync(int id, bool includeUser = false, bool includeDetails = false)
        {
            var Query = _context.OrderHeaders.AsQueryable();

            if(includeUser)
            {
                Query = Query.Include(x => x.ApplicationUser);
            }

            if(includeDetails)
            {
                Query = Query.Include(x => x.OrderDetails).ThenInclude(x => x.Product);
            }

            return await Query.FirstOrDefaultAsync(x => x.Id == id);

        }

        public async Task updateOrderAsync(OrderHeader orderHeader)
        {
            _context.OrderHeaders.Update(orderHeader);
            await _context.SaveChangesAsync();
        }

        public async Task updateOrderStatusAsync(int id, string orderStatus, string? carrier = null, string? trackingNumber = null)
        {
            var order = await _context.OrderHeaders.FindAsync(id);

            if (order == null)
            {
                throw new KeyNotFoundException($"order {id} not found");
            }

            order.OrderStatus = orderStatus;

            if (orderStatus == SD.StatusShipped)
            {
                order.ShippingDate = DateTime.UtcNow;

                if (!string.IsNullOrEmpty(carrier))
                {
                    order.Carrier = carrier;
                }

                if (!string.IsNullOrEmpty(trackingNumber))
                {
                    order.TrackingNumber = trackingNumber;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task updateStripePaymentAsync(int orderId, string sessionId, string paymentIntentId)
        {
            var order = await _context.OrderHeaders.FindAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException($"order {orderId} not found");
            }

            if(!string.IsNullOrEmpty(sessionId))
            {
                order.SessionId = sessionId;
            }

            if (!string.IsNullOrEmpty(paymentIntentId))
            {
                order.PaymentIntentId = paymentIntentId;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<string> CreateStripeCheckoutSessionAsync(OrderHeader orderHeader, IEnumerable<ShoppingCart> cartItems, string domain)
        {
            if (orderHeader == null)
            {
                throw new ArgumentNullException(nameof(orderHeader));
            }

            if (cartItems == null || !cartItems.Any())
            {
                throw new ArgumentException("Cart items cannot be empty", nameof(cartItems));
            }

            var options = new Stripe.Checkout.SessionCreateOptions
            {
                SuccessUrl = domain + $"customer/cart/OrderConfirmation?id={orderHeader.Id}",
                CancelUrl = domain + "customer/cart/index",
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                Metadata = new Dictionary<string, string>
                        {
                            { "OrderId", orderHeader.Id.ToString() }
                        }
            };


            foreach (var item in cartItems)
            {

                var sessionLineItem = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Price * 100),
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.Title
                        }
                    },
                    Quantity = item.Count,
                };
                options.LineItems.Add(sessionLineItem);
            }

            var service = new SessionService();
            Session session = service.Create(options);
            await updateStripePaymentAsync(orderHeader.Id, session.Id, session.PaymentIntentId);
            return session.Url;
        }
        public async Task<bool> VerifyStripePaymentAsync(OrderHeader orderHeader)
        {
            
            var service = new SessionService();
            Session session = service.Get(orderHeader.SessionId);
            if (session.PaymentStatus.ToLower() == "paid")
            {
                await updateStripePaymentAsync(orderHeader.Id, session.Id, session.PaymentIntentId);
                await updateOrderStatusAsync(orderHeader.Id, SD.StatusApproved);
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> CancelOrderWithRefundAsync(int orderId)
        {
            var order = await _context.OrderHeaders.FindAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException($"order {orderId} not found");
            }

            if(order.OrderStatus == SD.StatusShipped)
            {
                throw new InvalidOperationException("Can't cancel orders that have already benn shipped");
            }

            if (order.OrderStatus == SD.StatusCancelled || order.OrderStatus == SD.StatusRefunded)
            {
                throw new InvalidOperationException("This order has already been cancelled");
            }

            bool refundIssued = false;
            if(!string.IsNullOrEmpty(order.PaymentIntentId) && (order.OrderStatus == SD.StatusApproved ||
                order.OrderStatus == SD.StatusInProcess))
            {
                try 
                {
                    var options = new RefundCreateOptions
                    {
                        PaymentIntent = order.PaymentIntentId,
                        Reason = RefundReasons.RequestedByCustomer
                    };
                    var service = new RefundService();
                    Refund refund = service.Create(options);
                    if (refund.Status == "succeeded" || refund.Status == "pending")
                    {
                        refundIssued = true;
                        order.OrderStatus = SD.StatusRefunded;
                    }
                    await _context.SaveChangesAsync();
                    return refundIssued;
                }
                catch (StripeException ex)
                {
                    order.OrderStatus = SD.StatusCancelled;
                    await _context.SaveChangesAsync();
                    throw new InvalidOperationException($"stripe refund failed:{ex.Message}. Order has been cancelled");
                }
            }
            else
            {
                order.OrderStatus = SD.StatusCancelled;
                return refundIssued;
            }
        }
    }
}
