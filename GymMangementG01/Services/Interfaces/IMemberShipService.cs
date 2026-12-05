using GymMangement.ViewModels.MemberShips;

namespace GymMangement.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}
