using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Member> GetAll()
        {
            return _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberPlans).ThenInclude(mp => mp.Plan)
                .OrderBy(m => m.Name).ToList();
        }

        public Member? GetById(int id)
        {
            return _dbContext.Members
                .Include(m => m.MemberPlans).ThenInclude(mp => mp.Plan)
                .FirstOrDefault(m => m.Id == id);
        }

        public void Add(Member member) => _dbContext.Members.Add(member);
        public void Update(Member member) => _dbContext.Members.Update(member);
        public void Delete(Member member) => _dbContext.Members.Remove(member);

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _dbContext.Members.Any(m => m.Email == email && m.Id != excludeId);
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return _dbContext.Members.Any(m => m.Phone == phone && m.Id != excludeId);
        }

        public bool HasActiveMembership(int memberId)
        {
            return _dbContext.MemberPlans.Any(mp => mp.MemberId == memberId && mp.EndDate > DateTime.Now);
        }

        public int SaveChanges() => _dbContext.SaveChanges();
    }
}
