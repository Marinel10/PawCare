namespace PawCare.Data.Repository
{

    using Models;
    using Common;
    using Contracts;
    public class BreedRepository : BaseRepository<Breed>, IBreedRepository
    {
        public BreedRepository(PawCareDbContext dbContext)
            : base(dbContext)
        {

        }
    }
}
