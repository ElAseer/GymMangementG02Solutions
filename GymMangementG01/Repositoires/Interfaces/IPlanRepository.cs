using GymMangementG01.Entities;
using System.Linq.Expressions;

namespace GymMangementG01.Repositoires.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? predicate = null ,CancellationToken ct=default);

        Task<Plan?> GetPlanByIdAsync(int  id,CancellationToken ct=default);

        Task<int> UpdateAsync (CancellationToken ct);
    }
}
