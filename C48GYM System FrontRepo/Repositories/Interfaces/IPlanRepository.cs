using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct);
        Task<int> UpdatePlanAsync(Plan plan, CancellationToken ct);
    }
}
