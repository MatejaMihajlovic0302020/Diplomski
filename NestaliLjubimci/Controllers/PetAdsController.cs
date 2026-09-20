using Microsoft.AspNetCore.Mvc;
using NestaliLjubimci.Data;
using NestaliLjubimci.Models;
using Microsoft.EntityFrameworkCore;

namespace NestaliLjubimci.Controllers
{
    public class PetAdsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PetAdsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(
            string? petType,
            string? location,
            DateTime? missingDate,
            string? sort)
        {
            var query = _context.PetAds
                .Include(p => p.User)
                .Where(p => p.Status == PetAdStatus.Active)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(petType))
            {
                query = query.Where(p => p.PetType == petType);
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(p =>
                    p.MissingLocation.Contains(location));
            }

            if (missingDate.HasValue)
            {
                query = query.Where(p =>
                    p.MissingDate.Date == missingDate.Value.Date);
            }

            var ads = sort == "oldest"
                ? query.OrderBy(p => p.CreatedAt).ToList()
                : query.OrderByDescending(p => p.CreatedAt).ToList();

            ViewBag.PetType = petType;
            ViewBag.Location = location;
            ViewBag.MissingDate = missingDate?.ToString("yyyy-dd-MM");
            ViewBag.Sort = sort;

            return View(ads);
        }

        public IActionResult Details(int id)
        {
            var ad = _context.PetAds
                .Include(p => p.User)
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            return View(ad);
        }

        public IActionResult ReportSighting(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            ViewBag.PetAd = ad;

            return View();
        }

        public IActionResult Sightings(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            var sightings = _context.Sightings
                .Include(s => s.User)
                .Where(s => s.PetAdId == id)
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            ViewBag.PetAd = ad;

            return View(sightings);
        }

        [HttpPost]
        public IActionResult ReportSighting(
        int petAdId,
        string message,
        string location,
        IFormFile? imageFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == petAdId);

            if (ad == null)
            {
                return NotFound();
            }

            var sighting = new Sighting
            {
                PetAdId = petAdId,
                UserId = userId.Value,
                Message = message,
                Location = location,
                CreatedAt = DateTime.Now
            };

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "sightings"
                );

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString()
                               + Path.GetExtension(imageFile.FileName);

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                sighting.ImagePath = "/images/sightings/" + fileName;
            }

            _context.Sightings.Add(sighting);
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = petAdId });
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(PetAd petAd, IFormFile? imageFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(petAd);
            }

            petAd.UserId = userId.Value;
            petAd.Status = PetAdStatus.Active;
            petAd.CreatedAt = DateTime.Now;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "pets"
                );

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString()
                               + Path.GetExtension(imageFile.FileName);

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                petAd.ImagePath = "/images/pets/" + fileName;
            }

            _context.PetAds.Add(petAd);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index)); ;
        }
        [HttpPost]
        public IActionResult MarkAsFound(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            ad.Status = PetAdStatus.Found;

            _context.SaveChanges();

            return RedirectToAction(nameof(Details), new { id = ad.Id });
        }
        public IActionResult MyAds()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ads = _context.PetAds
                .Where(p => p.UserId == userId.Value)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(ads);
        }

        public IActionResult Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            return View(ad);
        }

        [HttpPost]
        public IActionResult Edit(int id, PetAd petAd, IFormFile? imageFile)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(petAd);
            }

            ad.PetType = petAd.PetType;
            ad.Breed = petAd.Breed;
            ad.Gender = petAd.Gender;
            ad.Age = petAd.Age;
            ad.Description = petAd.Description;
            ad.Characteristics = petAd.Characteristics;
            ad.MissingLocation = petAd.MissingLocation;
            ad.MissingDate = petAd.MissingDate;
            ad.Contact = petAd.Contact;

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "pets"
                );

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var fileName = Guid.NewGuid().ToString()
                               + Path.GetExtension(imageFile.FileName);

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }

                ad.ImagePath = "/images/pets/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(MyAds));
        }
        
        [HttpPost]
        public IActionResult Archive(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            ad.Status = PetAdStatus.Archived;

            _context.SaveChanges();

            return RedirectToAction(nameof(MyAds));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            var sightings = _context.Sightings
                .Where(s => s.PetAdId == id)
                .ToList();

            _context.Sightings.RemoveRange(sightings);

            _context.PetAds.Remove(ad);

            _context.SaveChanges();

            return RedirectToAction(nameof(MyAds));
        }

        [HttpPost]
        public IActionResult Activate(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var ad = _context.PetAds
                .FirstOrDefault(p => p.Id == id);

            if (ad == null)
            {
                return NotFound();
            }

            if (ad.UserId != userId.Value)
            {
                return Forbid();
            }

            ad.Status = PetAdStatus.Active;

            _context.SaveChanges();

            return RedirectToAction(nameof(MyAds));
        }

    }
}
