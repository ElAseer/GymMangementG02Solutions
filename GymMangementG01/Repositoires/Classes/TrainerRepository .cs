using GymMangement.Repositoires.Interfaces;
using GymMangementG01.Contexts;
using GymMangementG01.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangement.Repositoires.Classes
{
    public class TrainerRepository : GenaricRepository<Trainer> , ITrainerRepository
    {
        //private readonly GymDbContext _dbcontext;

        public TrainerRepository(GymDbContext dbcontext) : base(dbcontext)
        {
           
        }

        public async Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(s=>s.TrainerId == trainerId && s.StartDate > DateTime.Now ,ct);
        }
    }
}
