namespace PawCare.Data.Repository
{
    using Common;
    using Contracts;
    using Models;

    public class PetRepository : BaseSoftDeleteableRepository<Pet>, IPetRepository
    {
        public PetRepository(PawCareDbContext dbContext)
            : base(dbContext)
        {

        }

    }
}
