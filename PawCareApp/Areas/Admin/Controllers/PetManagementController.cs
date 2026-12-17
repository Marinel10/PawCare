namespace PawCare.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    
    using PawCare.Areas.Admin.ViewModels.PetManagement;
    using PawCare.GCommon.Messages;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Pet.Response;
    using System.Security.Claims;
    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Messages.ErrorMessages.PetManagement;
    using static PawCare.GCommon.Messages.SuccessMessages.PetManagement;

    public class PetManagementController : BaseAdminController
    {
        private readonly IPetService petService;

        public PetManagementController(IPetService petService)
        {
            this.petService = petService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm,bool? isDeleted)
        {
            IEnumerable<GetAllPetsResponseData> allPets =
                await petService.GetAllPetsForManagementAsync();

            IEnumerable<GetAllPetsResponseData> petsData =
                await petService.GetAllPetsForManagementAsync(
                    searchTerm, isDeleted);

            PetManagementIndexViewModel viewModel =
                new PetManagementIndexViewModel()
                {
                    SearchTerm = searchTerm,
                    IsDeleted = isDeleted,

                    TotalPets = allPets.Count(),
                    ActivePets = allPets.Count(p => !p.IsDeleted),
                    DeletedPets = allPets.Count(p => p.IsDeleted),

                    Pets = petsData.Select(p =>
                        new PetManagementEntryViewModel()
                        {
                            Id = p.Id,
                            Name = p.Name,
                            PetImageUrl = p.PetImageUrl,
                            OwnerEmail = p.OwnerEmail,
                            IsDeleted = p.IsDeleted
                        })
                        .ToArray()
                };

            return View(viewModel);
        }


        [HttpGet]
        public IActionResult Details(int id)
        {
            return RedirectToAction("Details", "Pets", new
            {
                area = "",
                id
            });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            return RedirectToAction("Edit", "Pets", new
            {
                area = "",
                id
            });
        }


        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool isAdmin = User.IsInRole("Admin");

            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            bool result = await petService.SoftDeleteAsync(id, userId , isAdmin);

            if (!result)
            {
                TempData[ErrorMessage] = PetSoftDeleteErrorMessage;

                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessMessage] = PetSoftDeleteSuccessMessage;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            bool isAdmin = User.IsInRole("Admin");

            bool isRestored = await petService.RestoreAsync(id,isAdmin);

            if (!isRestored)
            {
                TempData[ErrorMessage] = PetRestoreFailed;

                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessMessage] = PetRestoredSuccessfully;

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(int id)
        {

            bool isAdmin = User.IsInRole("Admin");

            bool result = await petService
                .HardDeleteAsync(id, isAdmin);

            if (!result)
            {
                TempData[ErrorMessage] = PetHardDeleteErrorMessage;

                return RedirectToAction(nameof(Index));
            }

            TempData[SuccessMessage] = PetHardDeleteSuccessMessage;

            return RedirectToAction(nameof(Index));
        }

    }
}
