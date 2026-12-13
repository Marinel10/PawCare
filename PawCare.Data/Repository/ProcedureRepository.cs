namespace PawCare.Data.Repository
{
    using Models;
    using Common;
    using Contracts;
    public class ProcedureRepository : BaseRepository<Procedure>, IProcedureRepository
    {
        public ProcedureRepository(PawCareDbContext dbContext)
            : base(dbContext)
        {

        }
    }
}
