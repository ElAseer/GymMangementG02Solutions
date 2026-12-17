using GymMangement.Repositoires.Interfaces;
using GymMangementG01.Contexts;
using GymMangementG01.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Repositoires.Classes
{
    public class SessionRepository :GenaricRepository<Session> ,ISessionRepository
    {

        public SessionRepository(GymDbContext dbContext):base(dbContext) 
        {
           
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions.Include(s => s.Trainer).AsNoTracking().ToListAsync();
        }

      

        public async Task<bool> IsTrainerBusyAsync(int trainerId, DateTime startDate, DateTime endDate, int? ignoreSessionId = null,
            CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(s =>
            s.TrainerId == trainerId && (ignoreSessionId == null || s.Id != ignoreSessionId) &&
           !(endDate <= s.StartDate || startDate >= s.EndDate), ct);

        }

        public async Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.Include(s => s.Trainer).AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);
        }
    }
}
