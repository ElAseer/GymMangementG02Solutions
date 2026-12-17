using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymMangement.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
      
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        #region Create Trainer
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.CreateTrainerAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A trainer with this email or phone number exists ");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer  Created Successfully.";
            return RedirectToAction(nameof(Index));
        }


        #endregion



        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id);

            if (trainer is null) return NotFound();

            return View(trainer);
        }


        #region Edite
        [HttpGet]
        public async Task<ActionResult> Edit(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditTrainerViewModel model ,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id,model, ct);

            if(!result)
            {
                ModelState.AddModelError(string.Empty, "A trainer with this email or phone number exists ");
                return View(model);
            }
          
            TempData["SuccessMessage"] = "Trainer  Updated Successfully.";
            return RedirectToAction(nameof(Index));

        }




        #endregion


        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if(trainer is null)
            {
                TempData["ErrorMassage"] = "Trainer Not Found ";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var trainer = await _trainerService.DeleteTrainerAsync(id, ct);

            if(trainer)
                TempData["SuccessMessage"] = "Trainer Deleted Successfully.";
            else
                TempData["ErrorMessage"] = "Trainer Can not be deleted.";

            return RedirectToAction(nameof (Index));
        }


        #endregion
    }
}
