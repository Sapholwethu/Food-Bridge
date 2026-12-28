using System.ComponentModel.DataAnnotations;

namespace FoodBridge.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public ICollection<ItemType> ItemTypes { get; set; } = new List<ItemType>();
        public ICollection<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
    }
}