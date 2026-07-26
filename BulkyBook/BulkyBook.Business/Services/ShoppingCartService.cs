using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBookWeb.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulkyBook.Business.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly ApplicationDbContext _context;

        public ShoppingCartService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ShoppingCart> AddToCartAsync(ShoppingCart cart)
        {
            var ShoppingCart = await _context.ShoppingCarts.FirstOrDefaultAsync(x => x.ApplicationUserId == cart.ApplicationUserId &&
            x.ProductId == cart.ProductId);

            if (ShoppingCart != null)
            {
                ShoppingCart.Count += cart.Count;
                await _context.SaveChangesAsync();
                return ShoppingCart;
            }
            else
            {
                _context.ShoppingCarts.Add(cart);
                await _context.SaveChangesAsync();
                return cart;
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            
            var carts = await _context.ShoppingCarts.Where(x => x.ApplicationUserId == userId).ExecuteDeleteAsync();
        }

        public async Task<ShoppingCart> GetCartByIdAsynnc(int cartId)
        {
            return await _context.ShoppingCarts.FindAsync(cartId);
        }

        public async Task<int> GetCartCountAsync(string userId)
        {
            var ShoppingCart = await _context.ShoppingCarts.Where(x => x.ApplicationUserId == userId).ToListAsync();
            int count = 0;
            foreach (var item in ShoppingCart)
            {
                count += item.Count;
            }
            return count;
        }
        


        public async Task<IEnumerable<ShoppingCart>> GetUserCartItemsAsync(string userId)
        {
            return await  _context.ShoppingCarts
                 .Where(x => x.ApplicationUserId == userId)
                 .Include(x => x.Product)
                 .ToListAsync();
        }

        

        public async Task UpdateCartAsync(ShoppingCart cart)
        {
           if (cart.Count <= 0)
            {
               _context.ShoppingCarts.Remove(cart);
            }
           else
            {
                _context.ShoppingCarts.Update(cart);
            }
            await _context.SaveChangesAsync();
        }
    }
}
