using System.Linq.Expressions;
using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct);
    }
}
