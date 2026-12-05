using GymMangement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangement.Controllers
{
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
    }
}
