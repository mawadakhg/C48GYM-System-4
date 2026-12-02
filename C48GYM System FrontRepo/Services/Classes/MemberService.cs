using AutoMapper;
using C48GYM_System_FrontRepo.Repositories.Interfaces;
using C48GYM_System_FrontRepo.Services.Interfaces;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberRepository.GetAllMembersAsync(ct);
            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }
    }
}
