using Microsoft.EntityFrameworkCore;
using NestaliLjubimci.Models;

namespace NestaliLjubimci.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        public DbSet<PetAd> PetAds { get; set; }

        public DbSet<Sighting> Sightings { get; set; }
    }
}
