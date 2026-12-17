using GymMangementG01.Entities;

namespace GymMangement.Repositoires.Interfaces
{
    public interface ISessionRepository :IGenaricRepository<Session>
    {

        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default);

        Task<bool> IsTrainerBusyAsync(int trainerId, DateTime startDate, DateTime endDate, int? ignoreSessionId = null, CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default);
    }
}
