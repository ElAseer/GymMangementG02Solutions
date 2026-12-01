using GymMangementG01.Entities;
using System.Linq.Expressions;

namespace GymMangement.Repositoires.Interfaces
{
    public interface IMemberRepository
    {

        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);

    }
}
