using System.ComponentModel.DataAnnotations;

namespace FoodBridge.Models
{
    public class Storage
    {
        [Key]
        public int StorageId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public ICollection<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
    }
}