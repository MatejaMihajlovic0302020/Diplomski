using System.ComponentModel.DataAnnotations;

namespace NestaliLjubimci.Models
{
    public class PetAd
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        public string PetType { get; set; } = string.Empty;

        public string Breed { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Characteristics { get; set; } = string.Empty;
        
        [Required]
        public string MissingLocation { get; set; } = string.Empty;

        [Required]
        public DateTime MissingDate { get; set; }
        
        [Required]
        public string Contact { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        
        public PetAdStatus Status { get; set; } = PetAdStatus.Active;
  
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Sighting> Sightings { get; set; } = new List<Sighting>();
    }
}
