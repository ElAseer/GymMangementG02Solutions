using GymMangement.Repositoires.Classes;
using GymMangement.Repositoires.Interfaces;
using GymMangementG01.Contexts;
using GymMangementG01.Entities;
using GymMangementG01.Repositoires.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangementG01.Repositoires.Classes
{
    public class MemberShipRepository : GenaricRepository<MemberShip>, IMemberShipRepository
    {
     //   private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext) : base(dbContext)
        {
           // _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.Memberships.AsNoTracking().Include(p => p.Plan).Include(m => m.Member);

            if (predicate is not null) query = query.Where(predicate);

            return await query.OrderBy(m => m.StartDate).ToListAsync();
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.Where(m => m.MemberId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}
