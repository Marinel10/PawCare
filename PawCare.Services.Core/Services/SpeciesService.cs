namespace PawCare.Services.Core.Services
{
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data;
    using PawCare.Data.Repository;
    using PawCare.Data.Repository.Contracts;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Option;

    public class SpeciesService : ISpeciesService
    {
        private readonly ISpecieRepository specieRepository;
        public SpeciesService(ISpecieRepository specieRepository)
        {
            this.specieRepository = specieRepository;
        } 

        public async Task<IEnumerable<SpeciesOptionData>> GetAllForDropdownAsync() 
        {
            IEnumerable<SpeciesOptionData> speciesOptionDatas = await specieRepository.AllAsNoTracking()
                   .OrderBy(s => s.Name)
                   .Select(s => new SpeciesOptionData { Id = s.Id, Name = s.Name })
                   .ToArrayAsync();

            return speciesOptionDatas;
        }

        public async Task<bool> SpeciesExistsByIdAsync(int speciesId) 
        {
            bool speciesIsExists = await specieRepository.AllAsNoTracking()
                .AnyAsync(s => s.Id == speciesId);

            return speciesIsExists;

        }
           
    }
}
