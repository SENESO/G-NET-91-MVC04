using AutoMapper;
using GymManagement.Models;
using GymManagement.ViewModels;

namespace GymManagement.Mapping
{
    public class MembershipProfile : Profile
    {
        public MembershipProfile()
        {
            CreateMap<MemberPlan, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate.ToString("dd MMM yyyy")))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate.ToString("dd MMM yyyy")));
        }
    }
}
