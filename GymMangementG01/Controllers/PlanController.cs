using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.Plans;
using GymMangementG01.Contexts;
using GymMangementG01.Entities;
using GymMangementG01.Repositoires.Classes;
using GymMangementG01.Repositoires.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementG01.Controllers
{
    public class PlanController : Controller
    {
        // private GymDbContext dbContext = new GymDbContext();  ❌
        // private IPlanRepository planRepository = new PlanRepository(); 
        private IPlanService _planService;
       

        public PlanController(IPlanService planService)
        {
           _planService = planService;
        }
        public async Task<IActionResult> Index()
        {
            //  var Plans = await dbContext.Plans.ToListAsync();  ❌
            var PlanViewModel = await _planService.GetAllPlansAsync();

            return View(PlanViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id);

            if (plan is null)
            {
                //  return NotFound();//Browser Behavior

                TempData["ErrorMessage"] = "This plan Can't be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( int id, UpdatePlanViewModel UpdatePlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(UpdatePlan);

        
            var result = await _planService.UpdatePlanAsync(id , UpdatePlan , ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Plan Failed To Update.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof (Index));
        }

    }
}
