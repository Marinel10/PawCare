    namespace PawCare.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Common;
    using PawCare.Services.Data.Option;
    using PawCare.Services.Data.Pet.Request;
    using PawCare.Services.Data.Pet.Response;
    using PawCare.ViewModels.Breed;
    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Species;
    using PawCare.Web.Controllers;
    using System.Security.Claims;
    using static PawCare.GCommon.Constants.ApplicationConstatns;
    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Constants.ValidationConstants;
    using static PawCare.GCommon.Messages.ErrorMessages.Pet;
    using static PawCare.GCommon.Messages.SuccessMessages.Pet;

    [Authorize] 
    public class PetsController : BaseController
    {
        private readonly IPetService petService;
        private readonly ISpeciesService speciesService;
        private readonly IBreedService breedService;

        public PetsController(IPetService petService, ISpeciesService speciesService, IBreedService breedService)
        {
            this.petService = petService;
            this.speciesService = speciesService;
            this.breedService = breedService;
        }

        
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            string? userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            IEnumerable<GetAllPetsResponseData> petsData =
                await petService.GetUserPetsAsync(userId, searchTerm);

            if (!string.IsNullOrWhiteSpace(searchTerm) && !petsData.Any())
            {
                TempData[ErrorMessage] = PetNotFoundMessage;
            }


            IEnumerable<PetViewModel> pets = petsData
                .Select(p => new PetViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    GenderName = p.GenderName,
                    PetImageUrl = p.PetImageUrl,
                    BirthDate = p.BirthDate,
                    OwnerId = p.OwnerId,
                    SpeciesName = p.SpeciesName,
                    BreedName = p.BreedName,
                    IsDeleted = p.IsDeleted
                })
                .ToArray();

            ViewBag.SearchTerm = searchTerm;

            return View(pets);
        }


        
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            PetAddInputModel model = new PetAddInputModel()
            {
                Species = await SpeciesDropdownsAsync()
            };
            return View(model);
        }


        // Load breed with button
        /* [HttpPost]
        public async Task<IActionResult> LoadBreeds(PetAddInputModel inputModel)
        {
            inputModel.BreedId = null;
            ModelState.Remove(nameof(inputModel.BreedId));

            inputModel.Species = await SpeciesDropdownsAsync();


            bool validSpecies = await speciesService.SpeciesExistsByIdAsync(inputModel.SpeciesId);

            if (validSpecies)
            {
                inputModel.Breeds =  await BreedDropdownsAsync(inputModel.SpeciesId);
            }
            else
            {
                inputModel.Breeds = [];
            }

            return View("Create", inputModel);
        }
        */


        
        [HttpPost]
        public async Task<IActionResult> Create(PetAddInputModel inputModel)
        {
            string? userId = GetUserId();

            if (!IsUserAuthenticated() 
                   || (string.IsNullOrEmpty(userId)))
            {
                return Challenge();
            }

            bool isValidBirthDate = inputModel.BirthDate.HasValue && ValidateBirthDate(inputModel.BirthDate);

            if (!isValidBirthDate)
            {
                ModelState.AddModelError( nameof(inputModel.BirthDate), BirthDateRequiredMessage);
            }

            bool validSpecies = await speciesService.SpeciesExistsByIdAsync(inputModel.SpeciesId);

            if (!validSpecies || inputModel.SpeciesId <= 0)
            {
                ModelState.AddModelError(nameof(inputModel.SpeciesId), SpeciesRequiredMessage);
            }


            if (validSpecies && (inputModel.BreedId > 0))
            {
                bool validBreed = await breedService.BelongsToSpeciesAsync(
                    inputModel.BreedId.Value,
                    inputModel.SpeciesId);

                if (!validBreed)
                {
                    ModelState.AddModelError(nameof(inputModel.BreedId), BreedRequiredMessage);
                }
            }


            if (!ModelState.IsValid)
            {
                inputModel.Species = await SpeciesDropdownsAsync();

                inputModel.Breeds = validSpecies
                    ? await BreedDropdownsAsync(inputModel.SpeciesId)
                    : [];

                return View(inputModel);
            }

        

            AddPetRequestData request = new AddPetRequestData
            {
                Name = inputModel.Name,
                Gender = inputModel.Gender!,
                BirthDate = inputModel.BirthDate!.Value,
                PetImageUrl = inputModel.PetImageUrl,
                SpeciesId = inputModel.SpeciesId,
                BreedId = inputModel.BreedId,
                OwnerId = userId
            };

            bool isCreated = await petService.CreateAsync(request);

            if (!isCreated)
            {
                ModelState.AddModelError(string.Empty, "Unable to create pet. Please try again.");

                inputModel.Species = await SpeciesDropdownsAsync();
                inputModel.Breeds = await BreedDropdownsAsync(inputModel.SpeciesId);

                return View(inputModel);
            }

            TempData[SuccessMessage] = PetCreatedMessage;

            return RedirectToAction(nameof(Index));
        }



        
        public async Task<IActionResult> Details(int id)
        {
            string? userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(AdminRoleName);


            GetPetDetailsResponseData? petData =
                await petService.GetPetDetailsAsync(id, userId, isAdmin);


            if (petData == null)
            {
                return NotFound();
            }


            IEnumerable<PetAppointmentViewModel>? petAppointments =
                petData.Appointments
                 .Select(p => new PetAppointmentViewModel
                 {
                     Id = p.Id,
                     StartTime = p.StartTime,
                     EndTime  = p.EndTime,
                     Status = p.Status
                 })
                .ToArray();


           

            PetDetailsViewModel model = new PetDetailsViewModel
            {
                Id = petData.Id,
                Name = petData.Name,
                Gender = petData.Gender,
                BirthDate = petData.BirthDate,
                PetImageUrl = petData.PetImageUrl,
                SpeciesName = petData.SpeciesName,
                BreedName = petData.BreedName,

               Appointments = petAppointments
            };

            return View(model);
        }

        
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string? userId = GetUserId();

            if (!IsUserAuthenticated() || userId == null)
            {
                return Challenge();
            }


            

            bool isAdmin = User.IsInRole(AdminRoleName);

            GetPetForEditResponseData? pet =
                await petService.GetPetForEditAsync(id, userId, isAdmin);

            if (pet == null)
            {
                return NotFound();
            }

            EditPetInputModel model = new EditPetInputModel
            {
                Id = pet.Id,
                Name = pet.Name,
                Gender = pet.Gender,
                BirthDate = pet.BirthDate,
                PetImageUrl = pet.PetImageUrl,
                SpeciesId = pet.SpeciesId,
                BreedId = pet.BreedId,
                Species = await SpeciesDropdownsAsync(),
                Breeds = await BreedDropdownsAsync(pet.SpeciesId)
            };

            return View(model);
        }


       
        [HttpPost]
        public async Task<IActionResult> Edit(EditPetInputModel inputModel)
        {
            string? userId = GetUserId();


            if (!IsUserAuthenticated() || userId == null)
            {
                return Challenge();
            }


           bool isAdmin = User.IsInRole(AdminRoleName);


            if (inputModel.BirthDate.HasValue && !ValidateBirthDate(inputModel.BirthDate))
            {
                ModelState.AddModelError(nameof(inputModel.BirthDate), BirthDateRequiredMessage);
            }

            bool validSpecies = inputModel.SpeciesId > 0 &&
                await speciesService.SpeciesExistsByIdAsync(inputModel.SpeciesId);

            if (!validSpecies)
            {
                ModelState.AddModelError(nameof(inputModel.SpeciesId), SpeciesRequiredMessage);
            }

            if (validSpecies && inputModel.BreedId.HasValue &&
                !await breedService.BelongsToSpeciesAsync(
                    inputModel.BreedId.Value,
                    inputModel.SpeciesId))
            {
                ModelState.AddModelError(nameof(inputModel.BreedId),BreedRequiredMessage);
            }

            if (!ModelState.IsValid)
            {
                inputModel.Species = await SpeciesDropdownsAsync();

                inputModel.Breeds = validSpecies
                    ? await BreedDropdownsAsync(inputModel.SpeciesId)
                    : [];

                return View(inputModel);
            }

            EditPetRequestData request = new EditPetRequestData
            {
                Id = inputModel.Id,
                OwnerId = userId,
                Name = inputModel.Name,
                Gender = inputModel.Gender!,
                BirthDate = inputModel.BirthDate!.Value,
                PetImageUrl = inputModel.PetImageUrl,
                SpeciesId = inputModel.SpeciesId,
                BreedId = inputModel.BreedId
            };

            bool isEdited = await petService.EditAsync(request,isAdmin);

            if (!isEdited)
            {
                return NotFound();
            }

            TempData[SuccessMessage] = PetUpdatedMessage;

            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            string? userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(AdminRoleName);


            GetPetDetailsResponseData? petData =
                await petService.GetPetDetailsAsync(id, userId,isAdmin);

            if (petData == null)
            {
                return NotFound();
            }

            PetDetailsViewModel model = new PetDetailsViewModel
            {
                Id = petData.Id,
                Name = petData.Name,
                Gender = petData.Gender,
                BirthDate = petData.BirthDate,
                PetImageUrl = petData.PetImageUrl,
                SpeciesName = petData.SpeciesName,
                BreedName = petData.BreedName
            };

            return View(model);
        }


       
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string? userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(AdminRoleName);

            bool isDeleted = await petService.SoftDeleteAsync(id, userId, isAdmin);

            if (!isDeleted)
            {
                return NotFound();
            }

            TempData[SuccessMessage] = PetDeletedMessage;

            return RedirectToAction(nameof(Index));
        }

        private async Task<IEnumerable<SpeciesViewModel>> SpeciesDropdownsAsync()
        {

            IEnumerable<SpeciesOptionData> speciesOptionDatas = await speciesService.GetAllForDropdownAsync();

            IEnumerable<SpeciesViewModel> allSpecies = speciesOptionDatas
                .Select(s => new SpeciesViewModel()
                {
                    Id = s.Id,
                    Name = s.Name,
                })
                .ToArray();


            return allSpecies;
        }
      
        private async Task<IEnumerable<BreedViewModel>> BreedDropdownsAsync(int speciesId)
        {


            IEnumerable<BreedOptionData> breedsOptionDatas = await breedService.BreedsGetBySpeciesIdAsync(speciesId);

            IEnumerable<BreedViewModel> allBreeds = breedsOptionDatas
                .Select(s => new BreedViewModel()
                {
                    Id = s.Id,
                    Name = s.Name,
                })
                .ToArray();


            return allBreeds;
        }


        private bool ValidateBirthDate(DateTime? birthDate)
        {
            if (!birthDate.HasValue)
            {
                return false;
            }

            return birthDate.Value.Date <= DateTime.Today &&
                   birthDate.Value.Year >= Pet.MinBirthYear;
        }





    }
}
