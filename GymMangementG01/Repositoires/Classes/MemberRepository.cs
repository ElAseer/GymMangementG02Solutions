using GymMangement.Repositoires.Interfaces;
using GymMangementG01.Contexts;
using GymMangementG01.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangement.Repositoires.Classes
{
    public class MemberRepository : GenaricRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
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

            /* 
              Complete flow :
              1] Find the member by id
              2] Load their subscriptions [Memberships] where enddate>
              3] Sort subscriptions based on startDate
              4] Take only one subscription
              5] Load its related plan
              6] Retrun member
            */


        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
