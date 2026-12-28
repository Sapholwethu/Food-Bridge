using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace FoodBridge.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Required]
        public string PhoneNumber { get; set; } = "";

        // Navigation
        public ICollection<FoodItem> PostedItems { get; set; } = new List<FoodItem>();
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
        public ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}