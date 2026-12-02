using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct)
        {
            return await _context.Plans
                .AsNoTracking()
                .OrderByDescending(p => p.IsActive)
                .ThenBy(p => p.DurationDays)
                .ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Plans.FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<int> UpdatePlanAsync(Plan plan, CancellationToken ct)
        {
            _context.Plans.Update(plan);
            return await _context.SaveChangesAsync(ct);
        }
    }
}
