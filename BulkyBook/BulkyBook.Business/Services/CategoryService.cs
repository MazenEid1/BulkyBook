using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBookWeb.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BulkyBook.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Category> CreateCategoryAsync(Category product)
        {
            _context.Categories.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var product = _context.Categories.Find(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Category with id:{id} is not found");
            }
            _context.Categories.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }

       
        public async Task<bool> IsCategoryNameUnique(string name , int ?id = null)
        {
            if (id.HasValue)
            {
               return! await _context.Categories.AnyAsync(c => c.Name == name && c.Id != id);
            }
            else
            {
                return !await _context.Categories.AnyAsync(c => c.Name == name);
            }
        }

        public async Task UpdateCategoryAsync(Category product)
        {
            _context.Categories.Update(product);
            await _context.SaveChangesAsync();
            
        }
    }
}
