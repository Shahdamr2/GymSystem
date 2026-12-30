using GymSystem.Data;
using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbcontext = new GymDbContext();
        public async Task<IActionResult> Index()
        {
            var plans = await dbcontext.Plans.ToListAsync();
            return View(plans);
        }
    }
}
