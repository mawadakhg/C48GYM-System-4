using System.Linq.Expressions;
using C48GYM_System_FrontRepo.Contexts;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace C48GYM_System_FrontRepo.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _context;

        public MembershipRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _context.Memberships.AnyAsync(predicate, ct);
        }
    }
}
