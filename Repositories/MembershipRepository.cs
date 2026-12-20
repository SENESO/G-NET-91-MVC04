using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<MemberPlan> GetAll()
        {
            return _dbContext.MemberPlans.AsNoTracking()
                .Include(mp => mp.Member)
                .Include(mp => mp.Plan)
                .OrderByDescending(mp => mp.StartDate).ToList();
        }

        public IEnumerable<Member> GetMembers()
        {
            return _dbContext.Members.AsNoTracking().OrderBy(m => m.Name).ToList();
        }

        public IEnumerable<Plan> GetActivePlans()
        {
            return _dbContext.Plans.AsNoTracking()
                .Where(p => p.IsActive).ToList().OrderBy(p => p.Price).ToList();
        }

        public Member? GetMemberById(int id) => _dbContext.Members.Find(id);
        public Plan? GetPlanById(int id) => _dbContext.Plans.Find(id);

        public bool HasMembershipAfter(int memberId, DateTime startDate)
        {
            return _dbContext.MemberPlans.Any(mp => mp.MemberId == memberId && mp.EndDate > startDate);
        }

        public void Add(MemberPlan memberPlan) => _dbContext.MemberPlans.Add(memberPlan);
        public int SaveChanges() => _dbContext.SaveChanges();
    }
}
