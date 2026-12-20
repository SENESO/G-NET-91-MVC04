using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Plan> GetAll()
        {
            return _dbContext.Plans.AsNoTracking().OrderBy(p => p.Id).ToList();
        }

        public Plan? GetById(int id)
        {
            return _dbContext.Plans.Find(id);
        }

        public bool HasActiveMemberships(int planId)
        {
            return _dbContext.MemberPlans.Any(mp => mp.PlanId == planId && mp.EndDate > DateTime.Now);
        }

        public void Update(Plan plan) => _dbContext.Plans.Update(plan);
        public int SaveChanges() => _dbContext.SaveChanges();
    }
}
