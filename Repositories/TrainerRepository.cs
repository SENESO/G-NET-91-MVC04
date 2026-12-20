using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Trainer> GetAll()
        {
            return _dbContext.Trainers.AsNoTracking().OrderBy(t => t.Name).ToList();
        }

        public Trainer? GetById(int id)
        {
            return _dbContext.Trainers.Find(id);
        }

        public void Add(Trainer trainer)
        {
            _dbContext.Trainers.Add(trainer);
        }

        public void Update(Trainer trainer)
        {
            _dbContext.Trainers.Update(trainer);
        }

        public void Delete(Trainer trainer)
        {
            _dbContext.Trainers.Remove(trainer);
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _dbContext.Trainers.Any(t => t.Email == email && t.Id != excludeId);
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return _dbContext.Trainers.Any(t => t.Phone == phone && t.Id != excludeId);
        }

        public bool HasFutureSessions(int trainerId)
        {
            return _dbContext.Sessions.Any(s => s.TrainerId == trainerId && s.StartDate > DateTime.Now);
        }

        public bool HasSessions(int trainerId)
        {
            return _dbContext.Sessions.Any(s => s.TrainerId == trainerId);
        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }
    }
}
