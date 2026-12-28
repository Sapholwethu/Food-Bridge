using FoodBridge.Data;
using FoodBridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodBridge.Controllers
{
    public class ClaimController : Controller
    {
        private readonly FoodBridgeDbContext _context;

        public ClaimController(FoodBridgeDbContext context)
        {
            _context = context;
        }

        // GET:Claim item
        public IActionResult Index(int id)
        {
            var item = _context.FoodItems
                .Include(f => f.Category)
                .Include(f => f.ItemType)
                .Include(f => f.Suburb)
                .Include(f => f.Storage)
                .Include(f => f.PostedByUser)
                .FirstOrDefault(f => f.FoodItemId == id);

            if (item == null || item.Status == "Claimed")
            {
                return NotFound();
            }

            ViewBag.Users = _context.Users
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToList();

            return View(item);
        }

        // POST:Save the claimed item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClaimNow(int foodItemId, int userId)
        {
            var item = _context.FoodItems.FirstOrDefault(f => f.FoodItemId == foodItemId);

            if (item == null || item.Status == "Claimed")
            {
                return NotFound();
            }

            //Record claim 
            var claim = new Claim
            {
                FoodItemId = foodItemId,
                ClaimedByUserId = userId,
                ClaimDate = DateTime.Now
            };

            item.Status = "Claimed";

            _context.Claims.Add(claim);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        //Get phone number when user is selected
        [HttpGet]
        public IActionResult GetPhoneNumber(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return Json(new { phone = "" });

            return Json(new { phone = user.PhoneNumber });
        }
    }
}