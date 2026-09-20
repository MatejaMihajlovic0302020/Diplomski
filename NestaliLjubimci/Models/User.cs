namespace NestaliLjubimci.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public ICollection<PetAd> PetAds { get; set; } = new List<PetAd>();

        public ICollection<Sighting> Sightings { get; set; } = new List<Sighting>();
    }
}
