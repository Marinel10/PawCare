namespace PawCare.Controllers.Api
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Authorization;

    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Option;

    using PawCare.ViewModels.Breed;
    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Species;


    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PetsApiController : ControllerBase
    {
        private readonly IPetService petService;
        private readonly ISpeciesService speciesService;
        private readonly IBreedService breedService;

        public PetsApiController(IPetService petService, ISpeciesService speciesService, IBreedService breedService)
        {
            this.petService = petService;
            this.speciesService = speciesService;
            this.breedService = breedService;
        }

        [HttpGet("[action]")]
        [ProducesResponseType<IEnumerable<BreedViewModel>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPetBreeds(int speciesId)
        {
            bool isSpecieExist = speciesId > 0 && await speciesService.SpeciesExistsByIdAsync(speciesId);

            if (!isSpecieExist)
            {
                return BadRequest();
            }

            IEnumerable<BreedViewModel> breeds =  await PetBreedsDropdownsAsync(speciesId);

            return Ok(breeds);
        }



        private async Task<IEnumerable<BreedViewModel>> PetBreedsDropdownsAsync(int speciesId)
        {


            IEnumerable<BreedOptionData> breedsOptionDatas = await breedService.BreedsGetBySpeciesIdAsync(speciesId);

            IEnumerable<BreedViewModel>  allBreeds = breedsOptionDatas
                .Select(s => new BreedViewModel()
                {
                    Id = s.Id,
                    Name = s.Name,
                })
                .ToArray();


            return allBreeds;
        }

    }
}
