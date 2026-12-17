using GymMangement.ViewModels.Session;
using GymMangementG01.Entities;

namespace GymMangement.Services.Interfaces
{
    public interface ISessionService
    {

        Task<IEnumerable<SessionListViewModel>> GetAllSessionsAsync(CancellationToken ct  = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

        Task<IEnumerable<Trainer>> GetTrainersForDropdownAsync(CancellationToken ct = default);

        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);

        Task<EditSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateSessionAsync(int id, EditSessionViewModel model, CancellationToken ct = default);

        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
