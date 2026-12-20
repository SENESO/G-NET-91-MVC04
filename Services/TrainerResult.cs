namespace GymManagement.Services
{
    public enum TrainerResult
    {
        Success,
        NotFound,
        EmailExists,
        PhoneExists,
        HasFutureSessions,
        HasSessions
    }
}
