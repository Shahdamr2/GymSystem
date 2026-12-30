using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class PlanController : Controller
    {
        public IActionResult Index()
        {
            List<Plan> plans = new List<Plan>
            {
                new Plan { Id = 10,Name = "Basic Plan" },
                new Plan { Id = 11,Name = "Standard Plan" },
                new Plan { Id = 12,Name = "Premium Plan" }
            };
            return View(plans);
        }
    }
}
