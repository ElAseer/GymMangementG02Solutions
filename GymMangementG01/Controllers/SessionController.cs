using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.Session;
using GymMangementG01.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangement.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerService _trainerService;

        public SessionController(ISessionService sessionService, ITrainerService trainerService)
        {
            _sessionService = sessionService;
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var model = await _sessionService.GetAllSessionsAsync();
            return View(model);
        }



        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            var Trainers = await _sessionService.GetTrainersForDropdownAsync(ct);

            ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
                ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
                return View(model);

            }

            var result = await _sessionService.CreateSessionAsync(model);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Trainer is busy or invalid dates. ");
                var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
                ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
                return View(model);
            }

            TempData["SuccessMessage"] = "Session  Created Successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var model = await _sessionService.GetSessionDetailsAsync(id);

            if (model == null) return NotFound();

            return View(model);
        }
        #endregion


        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {

            var model = await _sessionService.GetSessionToUpdateAsync(id);


            if (model == null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");

            return View(model);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id ,EditSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {

                var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
                ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
                return View(model);
            }
            var result = await _sessionService.UpdateSessionAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Cannot update session. Trainer is busy or session has already started.");
                var trainers = await _sessionService.GetTrainersForDropdownAsync(ct);
                ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
                return View(model);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion


        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id);

            if (session is null)
            {
                TempData["ErrorMassage"] = "Session Not Found ";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        { 
         var session = await _sessionService.DeleteSessionAsync(id);

            if (session)
                TempData["SuccessMessage"] = "Session Deleted Successfully.";
            else
                TempData["ErrorMessage"] = "Session Can not be deleted.";

            return RedirectToAction(nameof(Index));


        }

        #endregion
        }
}
