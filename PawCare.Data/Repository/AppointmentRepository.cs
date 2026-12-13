namespace PawCare.Data.Repository
{
    using Models;
    using Common;
    using Contracts;
    public class AppointmentRepository : BaseRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(PawCareDbContext dbContext)
            : base(dbContext)
        {

        }
    }
}
