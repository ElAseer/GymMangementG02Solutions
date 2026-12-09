using GymMangement.ViewModels.MemberShips;
using System.Collections;

namespace GymMangement.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);


        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);


        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
    }
}
