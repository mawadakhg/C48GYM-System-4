using AutoMapper;
using C48GYM_System_FrontRepo.Entities;
using C48GYM_System_FrontRepo.ViewModels;

namespace C48GYM_System_FrontRepo.Mapping
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Member, MemberViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));

            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.Memberships, opt => opt.Ignore());
        }
    }
}
