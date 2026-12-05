using GymMangement.Repositoires.Interfaces;
using GymMangementG01.Entities;
using System.Linq.Expressions;

namespace GymMangementG01.Repositoires.Interfaces
{
    public interface IMemberShipRepository:IGenaricRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
    }
}
