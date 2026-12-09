using GymMangementG01.Entities;

namespace GymMangement.Repositoires.Interfaces
{
    public interface ITrainerRepository : IGenaricRepository<Trainer>
    {
        public  Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
