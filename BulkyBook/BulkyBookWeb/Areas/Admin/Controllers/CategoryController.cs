using BulkyBook.Business.Services.IServices;
using BulkyBook.Models;
using BulkyBook.Utility;
using BulkyBookWeb.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.RoleAdmin)]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return  View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!String.IsNullOrEmpty(category.Name) && ! await _categoryService.IsCategoryNameUnique(category.Name))
            {
                ModelState.AddModelError("", $"Category Name {category.Name} already exists!!");
            }

            if (ModelState.IsValid)
            {
               await _categoryService.CreateCategoryAsync(category);
                TempData["success"] = "Category was created succesfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View(category);
            }
        }

        [HttpGet]
        public async Task <IActionResult> Update(int ?id)
        {
            if (id == 0 || id == null) { return NotFound(); }

            Category? category = await _categoryService.GetCategoryByIdAsync(id.Value);
            if (category != null)
            {
                return View(category);
            }
            return(NotFound());
            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Category category)
        {
            if (!String.IsNullOrEmpty(category.Name) && ! await _categoryService.IsCategoryNameUnique(category.Name , category.Id))
               
            {
                ModelState.AddModelError("", $"Category Name {category.Name} already exists!!");
            }

            if (ModelState.IsValid)
            {
                await _categoryService.UpdateCategoryAsync(category);
                TempData["success"] = "Category was updated succesfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View(category);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == 0 || id == null) { return NotFound(); }

            Category? category = await _categoryService.GetCategoryByIdAsync(id.Value);
            if (category != null)
            {
                return View(category);
            }
            return (NotFound());

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0 ) { return NotFound(); }

            Category? category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            await _categoryService.DeleteCategoryAsync(id);
            TempData["success"] = "Category was deleted succesfully";
            return RedirectToAction("Index");
           
        }




    }
}
