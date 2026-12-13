namespace PawCare.Data.Repository
{
    using Models;
    using Common;
    using Contracts;

    public class SpecieRepository : BaseRepository<Species>, ISpecieRepository
        {
            public SpecieRepository(PawCareDbContext dbContext)
                : base(dbContext)
            {

            }
        }
}
