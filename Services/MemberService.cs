using AutoMapper;
using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.ViewModels;

namespace GymManagement.Services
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

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            return _mapper.Map<IEnumerable<MemberViewModel>>(_memberRepository.GetAll());
        }

        public MemberDetailsViewModel? GetMemberDetails(int id)
        {
            var member = _memberRepository.GetById(id);
            return member == null ? null : _mapper.Map<MemberDetailsViewModel>(member);
        }

        public MemberResult CreateMember(CreateMemberViewModel model)
        {
            if (_memberRepository.EmailExists(model.Email))
                return MemberResult.EmailExists;
            if (_memberRepository.PhoneExists(model.Phone))
                return MemberResult.PhoneExists;

            var member = _mapper.Map<Member>(model);
            member.JoinDate = DateTime.Now;
            member.CreatedAt = DateTime.Now;
            _memberRepository.Add(member);
            _memberRepository.SaveChanges();
            return MemberResult.Success;
        }

        public UpdateMemberViewModel? GetMemberForUpdate(int id)
        {
            var member = _memberRepository.GetById(id);
            return member == null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public MemberResult UpdateMember(int id, UpdateMemberViewModel model)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                return MemberResult.NotFound;
            if (_memberRepository.EmailExists(model.Email, id))
                return MemberResult.EmailExists;
            if (_memberRepository.PhoneExists(model.Phone, id))
                return MemberResult.PhoneExists;

            // map onto the existing member, so name and join date stay as they are
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;
            _memberRepository.Update(member);
            _memberRepository.SaveChanges();
            return MemberResult.Success;
        }

        public MemberResult DeleteMember(int id)
        {
            var member = _memberRepository.GetById(id);
            if (member == null)
                return MemberResult.NotFound;
            if (_memberRepository.HasActiveMembership(id))
                return MemberResult.HasActiveMembership;

            _memberRepository.Delete(member);
            _memberRepository.SaveChanges();
            return MemberResult.Success;
        }
    }
}
