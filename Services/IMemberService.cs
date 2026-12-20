using GymManagement.ViewModels;

namespace GymManagement.Services
{
    public interface IMemberService
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        MemberDetailsViewModel? GetMemberDetails(int id);
        MemberResult CreateMember(CreateMemberViewModel model);
        UpdateMemberViewModel? GetMemberForUpdate(int id);
        MemberResult UpdateMember(int id, UpdateMemberViewModel model);
        MemberResult DeleteMember(int id);
    }
}
