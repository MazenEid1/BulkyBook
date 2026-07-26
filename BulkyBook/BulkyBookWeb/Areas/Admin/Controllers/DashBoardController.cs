using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using BulkyBookWeb.Data;
using Mailjet.Client.Resources.SMS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BulkyBookWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashBoardController : Controller
    {
        private readonly ApplicationDbContext _db;
        public DashBoardController(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            DashBoardVM dashboardVM = new()
            {
                TotalOrders = await _db.OrderHeaders.CountAsync(),

                TotalProducts = await _db.Products.CountAsync(),

                TotalUsers = await _db.Users.CountAsync(),

                TotalRevenue = await _db.OrderHeaders
                    .Where(x =>
                        x.OrderStatus == SD.StatusApproved ||
                        x.OrderStatus == SD.StatusShipped)
                    .SumAsync(x => (double?)x.OrderTotal) ?? 0
            };

            return View(dashboardVM);
        }

        [HttpGet]
        public async Task<IActionResult> GetChartData()
        {
            var currentDate = DateTime.Now;
            DateTime firstDayOfCurrentMonth = new(year: currentDate.Year, month: currentDate.Month, day: 1);
            var Orders = await _db.OrderHeaders.Where(x => x.OrderDate >= firstDayOfCurrentMonth.AddMonths(-5) &&
            x.OrderDate <= currentDate &&
            (x.OrderStatus == SD.StatusApproved || x.OrderStatus == SD.StatusShipped)).ToListAsync();


            List<MonthlyRevenueVM> monthlyRevenueList = new();
            DateTime date6MonthsPast = firstDayOfCurrentMonth.AddMonths(-5);
            // calculate revenue
            for (int i = 0; i < 6; i++)
            {
                MonthlyRevenueVM monthlyRevenue = new();
                var orders = Orders.Where(x => x.OrderDate.Month == date6MonthsPast.Month &&
                x.OrderDate.Year == date6MonthsPast.Year);
                monthlyRevenue.Label = date6MonthsPast.ToString("MMM yyyy");
                monthlyRevenue.Revenue = orders.Sum(x => x.OrderTotal);
                date6MonthsPast = date6MonthsPast.AddMonths(1);
                monthlyRevenueList.Add(monthlyRevenue);
            }

            // calculate order count
            var monthlyOrders = Enumerable.Range(0, 6).Select(x =>
            {
                var month = firstDayOfCurrentMonth.AddMonths(-5 + x);
                var label = month.ToString("MMM yyyy");
                var count = Orders.Count(x =>
                             x.OrderDate.Month == month.Month &&
                             x.OrderDate.Year == month.Year);
                return new
                {
                    Label = label,
                    Count = count
                };
            }).ToList();

            var allOrders = await _db.OrderHeaders.ToListAsync();
            var statusBreakdown = allOrders.GroupBy(x => x.OrderStatus).Select(g =>
            {
                return new
                {
                    Status = g.Key,
                    Count = g.Count()
                };        
            }
            );

            var categories = await _db.Categories.ToListAsync();
            var products = await _db.Products.ToListAsync();
            var productsPerCategory = categories.Select(c =>
            {
                return new
                {
                    Category = c.Name,
                    Count = products.Count(p => p.CategoryId == c.Id)
                };
            }
            );

            return Json(new {monthlyRevenue = monthlyRevenueList , monthlyOrders , statusBreakdown , productsPerCategory });



        }
    }
}
