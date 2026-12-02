using C48GYM_System_FrontRepo.Entities;

namespace C48GYM_System_FrontRepo.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct);
    }
}
