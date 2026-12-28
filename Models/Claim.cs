using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodBridge.Models
{
    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        public int FoodItemId { get; set; }
        [ForeignKey("FoodItemId")]
        public FoodItem? FoodItem { get; set; }

        public int ClaimedByUserId { get; set; }
        [ForeignKey("ClaimedByUserId")]
        public User? ClaimedByUser { get; set; }

        public DateTime ClaimDate { get; set; } = DateTime.Now;
    }
}