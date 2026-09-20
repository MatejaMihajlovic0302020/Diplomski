using System.ComponentModel.DataAnnotations;

namespace NestaliLjubimci.Models
{
    public class Sighting
    {
        public int Id { get; set; }

        public int PetAdId { get; set; }
        
        public PetAd PetAd { get; set; } = null!;

        public int UserId { get; set; }
        
        public User User { get; set; } = null!;

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
