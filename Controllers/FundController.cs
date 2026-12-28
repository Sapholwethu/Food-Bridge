using FoodBridge.Data;
using FoodBridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodBridge.Controllers
{
    public class FundController : Controller
    {
        private readonly FoodBridgeDbContext _context;

        //Goal Amount
        private const decimal GoalAmount = 60000.00m;

        public FundController(FoodBridgeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Users = _context.Users
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToList();

            //Total from Db
            decimal totalRaised = _context.Donations.Sum(d => (decimal?)d.Amount) ?? 0;

            ViewBag.TotalRaised = totalRaised;
            ViewBag.Goal = GoalAmount;
            ViewBag.Percentage = Math.Min(100, (int)((totalRaised / GoalAmount) * 100));
            ViewBag.GoalReached = totalRaised >= GoalAmount;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Donate(int userId, decimal amount)
        {
            if (amount > 0 && userId > 0)
            {
                var donation = new Donation
                {
                    UserId = userId,
                    Amount = amount,
                    DonationDate = DateTime.Now
                };

                _context.Donations.Add(donation);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult GetPhoneNumber(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            return Json(new { phone = user?.PhoneNumber ?? "" });
        }
    }
}