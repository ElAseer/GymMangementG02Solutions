using GymMangement.Repositoires.Interfaces;
using GymMangementG01.Contexts;
using GymMangementG01.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangement.Repositoires.Classes
{
    public class MemberRepository :IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext; 
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _dbContext.Members : _dbContext.Members.AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking().ToArrayAsync();
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(m => m.MemberSubscriptions
                                                .Where(mp => mp.EndDate > now)
                                                .OrderBy(mp => mp.StartDate)
                                                .Take(1))
                                           .ThenInclude(mp => mp.Plan)
                                           .FirstOrDefaultAsync(m => m.Id == memberId, ct);

           
        }
    }
}
