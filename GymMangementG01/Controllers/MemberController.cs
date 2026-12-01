using GymMangement.Services.Classes;
using GymMangement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangement.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberSerivce)
        {
            _memberService = memberSerivce;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
    }
}
