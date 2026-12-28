using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodBridge.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }

        [Required]
        public string ItemName { get; set; } = "";

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public int ItemTypeId { get; set; }
        [ForeignKey("ItemTypeId")]
        public ItemType? ItemType { get; set; }

        public int SuburbId { get; set; }
        [ForeignKey("SuburbId")]
        public Suburb? Suburb { get; set; }

        public int StorageId { get; set; }
        [ForeignKey("StorageId")]
        public Storage? Storage { get; set; }

        public int Quantity { get; set; }

        [Required]
        public DateTime BestBefore { get; set; }

        public string ItemNotes { get; set; } = "";

        //Images
        public string? ImagePath { get; set; }

        //Status
        [Required]
        public string Status { get; set; } = "Available";

       
        public int PostedByUserId { get; set; }
        [ForeignKey("PostedByUserId")]
        public User? PostedByUser { get; set; }

        public DateTime DatePosted { get; set; } = DateTime.Now;

        //claims
        public Claim? Claim { get; set; }
    }
}