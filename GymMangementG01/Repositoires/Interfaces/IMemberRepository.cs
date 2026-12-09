using GymMangementG01.Entities;
using System.Linq.Expressions;

namespace GymMangement.Repositoires.Interfaces
{
    public interface IMemberRepository:IGenaricRepository<Member>
    {

        

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);

        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);

    }
}
