using GymMangement.Services.Classes;
using GymMangement.Services.Interfaces;
using GymMangement.ViewModels.Members;
using GymMangement.ViewModels.MemberShips;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangement.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }


        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMemberShipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Today });
        }


        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> Create (CreateMemberShipViewModel model , CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                await PopulateDropDownsAsync (ct);
                return View(model);
            }

            var result = await _memberShipService.CreateMembershipAsync(model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "membership Created Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create this membership");
                await PopulateDropDownsAsync(ct);
                return View(model);
            }
        }


        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            // Cancel??
            var result = await _memberShipService.CancelMembershipAsync(memberId, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled.";
            else
                TempData["ErrorMessage"] = "Can not Cancel this membership.";

            return RedirectToAction(nameof(Index));
        }
    }
}
