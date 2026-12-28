using FoodBridge.Data;
using FoodBridge.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodBridge.Controllers
{
    public class ListingsController : Controller
    {
        private readonly FoodBridgeDbContext _context;

        public ListingsController(FoodBridgeDbContext context)
        {
            _context = context;
        }

        //GET: Listingss
        public IActionResult Index(int? categoryId, int? itemTypeId, int? suburbId)
        {
            var query = _context.FoodItems
                .Include(f => f.Category)
                .Include(f => f.ItemType)
                .Include(f => f.Suburb)
                .Include(f => f.Storage)
                .Include(f => f.PostedByUser)
                .AsQueryable();

            
            if (categoryId.HasValue && categoryId > 0)
                query = query.Where(f => f.CategoryId == categoryId);

            if (itemTypeId.HasValue && itemTypeId > 0)
                query = query.Where(f => f.ItemTypeId == itemTypeId);

            if (suburbId.HasValue && suburbId > 0)
                query = query.Where(f => f.SuburbId == suburbId);

            var items = query.OrderByDescending(f => f.DatePosted).ToList();

            // dropdowns
            ViewBag.Categories = _context.Categories.OrderBy(c => c.Name).ToList();
            ViewBag.ItemTypes = _context.ItemTypes.OrderBy(t => t.Name).ToList();
            ViewBag.Suburbs = _context.Suburbs.OrderBy(s => s.Name).ToList();

            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedItemTypeId = itemTypeId;
            ViewBag.SelectedSuburbId = suburbId;

            return View(items);
        }

        //Item Type dropdown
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
    }
}