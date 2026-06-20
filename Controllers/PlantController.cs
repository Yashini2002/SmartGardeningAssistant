using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartGardeningAssistant.Data;
using SmartGardeningAssistant.Models;
using SmartGardeningAssistant.ViewModels;

namespace SmartGardeningAssistant.Controllers
{
    public class PlantController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlantController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Plant
        public async Task<IActionResult> Index(string category, string searchString)
        {
            var plants = _context.Plants.Include(p => p.GrowthStages).AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                plants = plants.Where(p => p.Category == category);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                plants = plants.Where(p => p.Name.Contains(searchString) || 
                                          p.Description.Contains(searchString));
            }

            ViewBag.CurrentCategory = category;
            return View(await plants.ToListAsync());
        }

        // GET: Plant/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plant = await _context.Plants
                .Include(p => p.GrowthStages)
                .FirstOrDefaultAsync(p => p.Id == id);
            
            if (plant == null)
            {
                return NotFound();
            }

            return View(plant);
        }

        // GET: Plant/Recommend
        public IActionResult Recommend()
        {
            return View();
        }

        // POST: Plant/Recommend
        [HttpPost]
        public async Task<IActionResult> Recommend([Bind("SpaceAvailable,Sunlight,Watering,SoilType,GrowingSeason")] RecommendationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var recommendations = await _context.Plants
                .Where(p => p.SpaceRequired <= model.SpaceAvailable)
                .ToListAsync();

            // Filter by sunlight
            if (!string.IsNullOrEmpty(model.Sunlight))
            {
                recommendations = recommendations
                    .Where(p => p.SunlightRequired.Contains(model.Sunlight) || 
                               p.SunlightRequired == "Full Sun to Partial")
                    .ToList();
            }

            // Additional filtering based on other parameters
            ViewBag.Recommendations = recommendations;
            ViewBag.UserInput = model;
            
            return View("RecommendationResult", recommendations);
        }

        // GET: Plant/UserGarden
        public async Task<IActionResult> UserGarden()
        {
            // For demo, we'll show all plants
            var userPlants = await _context.UserPlants
                .Include(up => up.Plant)
                .ToListAsync();
            
            // If empty, create some demo entries
            if (!userPlants.Any())
            {
                var demoPlants = await _context.Plants.Take(3).ToListAsync();
                var newUserPlants = new List<UserPlant>
                {
                    new UserPlant 
                    { 
                        PlantId = demoPlants[0].Id, 
                        PlantName = demoPlants[0].Name,
                        DatePlanted = DateTime.Now.AddDays(-30),
                        CurrentStage = "Vegetative",
                        SpaceUsed = 5.0,
                        Notes = "Growing well in the backyard"
                    },
                    new UserPlant 
                    { 
                        PlantId = demoPlants[1].Id, 
                        PlantName = demoPlants[1].Name,
                        DatePlanted = DateTime.Now.AddDays(-15),
                        CurrentStage = "Seedling",
                        SpaceUsed = 3.0,
                        Notes = "Just transplanted"
                    }
                };
                _context.UserPlants.AddRange(newUserPlants);
                await _context.SaveChangesAsync();
                userPlants = await _context.UserPlants
                    .Include(up => up.Plant)
                    .ToListAsync();
            }

            return View(userPlants);
        }
    }
}