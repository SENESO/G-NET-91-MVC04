using GymManagement.Models;

namespace GymManagement.Repositories
{
    public interface IMemberRepository
    {
        IEnumerable<Member> GetAll();
        Member? GetById(int id);
        void Add(Member member);
        void Update(Member member);
        void Delete(Member member);
        bool EmailExists(string email, int? excludeId = null);
        bool PhoneExists(string phone, int? excludeId = null);
        bool HasActiveMembership(int memberId);
        int SaveChanges();
    }
}
