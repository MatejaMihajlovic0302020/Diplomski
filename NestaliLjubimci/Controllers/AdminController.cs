using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestaliLjubimci.Data;
using NestaliLjubimci.Models;

namespace NestaliLjubimci.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Forbid();
            }

            var ads = _context.PetAds
                .Include(p => p.User)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(ads);
        }

        public IActionResult Users()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Forbid();
            }

            var users = _context.Users
                .OrderBy(u => u.Name)
                .ToList();

            return View(users);
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var currentUserId = HttpContext.Session.GetInt32("UserId");

            if (role != "Admin")
            {
                return Forbid();
            }

            if (currentUserId == id)
            {
                return BadRequest("Administrator ne može obrisati samog sebe.");
            }

            var user = _context.Users
                .FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        public IActionResult ArchiveAd(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Forbid();
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            ad.Status = PetAdStatus.Archived;

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Statistics()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Forbid();
            }

            var totalAds = _context.PetAds.Count();

            var activeAds = _context.PetAds
                .Count(p => p.Status == PetAdStatus.Active);

            var foundAds = _context.PetAds
                .Count(p => p.Status == PetAdStatus.Found);

            var archivedAds = _context.PetAds
                .Count(p => p.Status == PetAdStatus.Archived);

            var dogAds = _context.PetAds
                .Count(p => p.PetType == "Pas");

            var catAds = _context.PetAds
                .Count(p => p.PetType == "Mačka");

            var otherAds = _context.PetAds
                .Count(p => p.PetType == "Drugo");

            var locations = _context.PetAds
                .Select(p => p.MissingLocation)
                .Distinct()
                .Count();

            ViewBag.TotalAds = totalAds;
            ViewBag.ActiveAds = activeAds;
            ViewBag.FoundAds = foundAds;
            ViewBag.ArchivedAds = archivedAds;
            ViewBag.DogAds = dogAds;
            ViewBag.CatAds = catAds;
            ViewBag.OtherAds = otherAds;
            ViewBag.Locations = locations;

            return View();
        }

        [HttpPost]
        public IActionResult DeleteAd(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Admin")
            {
                return Forbid();
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            var sightings = _context.Sightings
                .Where(s => s.PetAdId == id)
                .ToList();

            _context.Sightings.RemoveRange(sightings);

            _context.PetAds.Remove(ad);

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

    }
}