using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();
        Plan? GetById(int id);
        bool HasActiveMemberships(int planId);
        void Update(Plan plan);
        int SaveChanges();
    }
}
