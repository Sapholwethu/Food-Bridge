using FoodBridge.Data;
using FoodBridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodBridge.Controllers
{
    public class HomeController : Controller
    {
        private readonly FoodBridgeDbContext _context;

        public HomeController(FoodBridgeDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            //Number of meals shared = number of claimed items
            ViewBag.MealsShared = _context.FoodItems
                .Count(f => f.Status == "Claimed");

            //List of people who claimed items
            var claimedList = _context.Claims
                .Include(c => c.ClaimedByUser)
                .Include(c => c.FoodItem)
                .OrderByDescending(c => c.ClaimDate)
                .Select(c => new
                {
                    UserName = c.ClaimedByUser!.FirstName + " " + c.ClaimedByUser.LastName,
                    ItemName = c.FoodItem!.ItemName
                })
                .ToList();

            ViewBag.ClaimedList = claimedList;

            return View();
        }
    }
}