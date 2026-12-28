using System.ComponentModel.DataAnnotations;

namespace FoodBridge.Models
{
    public class Suburb
    {
        [Key]
        public int SuburbId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public ICollection<FoodItem> FoodItems { get; set; } = new List<FoodItem>();
    }
}