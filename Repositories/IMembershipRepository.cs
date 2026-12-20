using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IMembershipRepository
    {
        IEnumerable<MemberPlan> GetAll();
        IEnumerable<Member> GetMembers();
        IEnumerable<Plan> GetActivePlans();
        Member? GetMemberById(int id);
        Plan? GetPlanById(int id);
        bool HasMembershipAfter(int memberId, DateTime startDate);
        void Add(MemberPlan memberPlan);
        int SaveChanges();
    }
}
