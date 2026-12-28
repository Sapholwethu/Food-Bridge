using FoodBridge.Data;
using FoodBridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodBridge.Controllers
{
    public class PostController : Controller
    {
        private readonly FoodBridgeDbContext _context;

        public PostController(FoodBridgeDbContext context)
        {
            _context = context;
        }

        // GET:Post Surplus form
        public IActionResult Index()
        {
            ViewBag.Users = _context.Users.OrderBy(u => u.FirstName).ThenBy(u => u.LastName).ToList();
            ViewBag.Categories = _context.Categories.OrderBy(c => c.Name).ToList();
            ViewBag.ItemTypes = _context.ItemTypes.OrderBy(t => t.Name).ToList();
            ViewBag.Suburbs = _context.Suburbs.OrderBy(s => s.Name).ToList();
            ViewBag.Storages = _context.Storages.OrderBy(s => s.Name).ToList();

            return View();
        }

        // POST: Save new surplus item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(FoodItem model, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
               
                if (imageFile != null && imageFile.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        imageFile.CopyTo(ms);
                        var fileBytes = ms.ToArray();
                        model.ImagePath = Convert.ToBase64String(fileBytes);
                    }
                }

                model.Status = "Available";
                model.DatePosted = DateTime.Now;

                _context.FoodItems.Add(model);
                _context.SaveChanges();

                return RedirectToAction("Index", "Listings");
            }

            //reload dropdowns
            ViewBag.Users = _context.Users.OrderBy(u => u.FirstName).ThenBy(u => u.LastName).ToList();
            ViewBag.Categories = _context.Categories.OrderBy(c => c.Name).ToList();
            ViewBag.ItemTypes = _context.ItemTypes.OrderBy(t => t.Name).ToList();
            ViewBag.Suburbs = _context.Suburbs.OrderBy(s => s.Name).ToList();
            ViewBag.Storages = _context.Storages.OrderBy(s => s.Name).ToList();

            return View(model);
        }

        //Item Types
        [HttpGet]
        public IActionResult GetItemTypes(int categoryId)
        {
            var itemTypes = _context.ItemTypes
                .Where(t => t.CategoryId == categoryId)
                .OrderBy(t => t.Name)
                .Select(t => new { t.ItemTypeId, t.Name })
                .ToList();

            return Json(itemTypes);
        }

        //phone number
        [HttpGet]
        public IActionResult GetPhoneNumber(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            return Json(new { phone = user?.PhoneNumber ?? "" });
        }
    }
}