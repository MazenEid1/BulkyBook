using BulkyBook.Business.Services;
using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Security.Claims;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class OrderController : Controller
    {


        private readonly IOrderService _orderService;

        [BindProperty]
        public OrderHeader OrderHeader { get; set; }
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int orderId)
        {
            OrderHeader = await _orderService.GetOrderByIdAsync(orderId, includeUser: true , includeDetails:true);
            return View(OrderHeader);
        }


        [HttpPost]
        [Authorize(Roles = SD.RoleAdmin + "," + SD.RoleEmployee)]
        // we have  orderHeader from binding property
        public async Task<IActionResult> UpdateOrderDetails()
        {
            var OrderHeaderFRomDB = await _orderService.GetOrderByIdAsync(OrderHeader.Id);
            OrderHeaderFRomDB.Name = OrderHeader.Name;
            OrderHeaderFRomDB.PhoneNumber = OrderHeader.PhoneNumber;
            OrderHeaderFRomDB.City = OrderHeader.City;
            OrderHeaderFRomDB.State = OrderHeader.State;
            OrderHeaderFRomDB.StreetAddress = OrderHeader.StreetAddress;
            OrderHeaderFRomDB.PostalCode = OrderHeader.PostalCode;


            if(!string.IsNullOrEmpty(OrderHeader.Carrier) && OrderHeaderFRomDB.OrderStatus == SD.StatusShipped)
            {
                OrderHeaderFRomDB.Carrier = OrderHeader.Carrier;
            }

            if (!string.IsNullOrEmpty(OrderHeader.TrackingNumber) && OrderHeaderFRomDB.OrderStatus == SD.StatusShipped)
            {
                OrderHeaderFRomDB.TrackingNumber = OrderHeader.TrackingNumber;
            }

            await _orderService.updateOrderAsync(OrderHeaderFRomDB);
            TempData["Success"] = "Order Details Updated Successfully";

            return RedirectToAction(nameof(Details) , new {orderId  = OrderHeader.Id});
            
        }

        public async Task<IActionResult> UpdateOrderStatus(string status)
        {
            var orderHeader = await _orderService.GetOrderByIdAsync(OrderHeader.Id); 

            if(orderHeader == null)
            {
                TempData["Error"] = "Ordernot found";
                return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
            }
            string successMessage;
            switch (status)
            {
                case SD.StatusInProcess:
                    await _orderService.updateOrderStatusAsync(OrderHeader.Id, status);
                    successMessage = "Order processing started successfully.";
                    break;
                case SD.StatusCancelled:
                case SD.StatusRefunded:
                    try
                    {
                        bool refundIssued = await _orderService.CancelOrderWithRefundAsync(OrderHeader.Id);
                        if (refundIssued)
                        {
                            successMessage = "Order cancelled and refund issued successfully. Funds will be returned to customer within 5-10 business days.";
                        }
                        else
                        {
                            successMessage = "Order cancelled successfully. (No payment was processed)";
                        }
                    }
                    catch (InvalidOperationException ex)
                    {
                        // Business rule violation (e.g., trying to cancel shipped order)
                        TempData["error"] = ex.Message;
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }
                    catch (Stripe.StripeException ex)
                    {
                        // Refund failed - order is still cancelled but admin needs to manually refund
                        TempData["error"] = $"Order cancelled but refund failed: {ex.Message}. Please process refund manually in Stripe Dashboard.";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }

                    break;
                case SD.StatusShipped:

                    if (string.IsNullOrEmpty(OrderHeader.Carrier) || string.IsNullOrEmpty(OrderHeader.TrackingNumber))
                    {
                        TempData["error"] = "Please provide both carrier and tracking number.";
                        return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
                    }

                    await _orderService.updateOrderStatusAsync(
                        OrderHeader.Id, SD.StatusShipped, OrderHeader.Carrier, OrderHeader.TrackingNumber);
                    successMessage = "Order shipped successfully.";
                    break;

                default:
                    TempData["error"] = "Invalid status update.";
                    return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });
            }

            TempData["Success"] = successMessage;
            return RedirectToAction(nameof(Details), new { orderId = OrderHeader.Id });

        }

        [AllowAnonymous]
        public async Task<IActionResult> GetAll(string status)
        {
            string ?userId = null;
            if (!User.IsInRole(SD.RoleAdmin) && !User.IsInRole(SD.RoleEmployee))
            {
                var claimsIdentity = (ClaimsIdentity)User.Identity;
                userId = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }
            }

            var orders = await _orderService.GetAllOrderAsync(userId , status);

            return Json(new { data = orders });
        }
    }
}
