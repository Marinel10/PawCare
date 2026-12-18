namespace PawCare.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;

    using PawCare.Areas.Admin.ViewModels.PetManagement;
    using PawCare.GCommon.Messages;

    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Procedure.Response;
    using PawCare.Services.Data.Procedure.Request;


    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Messages.ErrorMessages;
    using static PawCare.GCommon.Messages.ErrorMessages.ProcedureManagemet;
    using static PawCare.GCommon.Messages.SuccessMessages.ProcedureManagemet;

    public class ProcedureManagementController : BaseAdminController
    {
        private readonly IProcedureService procedureService;

        public ProcedureManagementController(IProcedureService procedureService)
        {
            this.procedureService = procedureService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            IEnumerable<GetAllProceduresResponseData> procedures = await procedureService
                .GetAllProceduresForManagementAsync(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            if (!procedures.Any())
            {
                TempData[ErrorMessage] = GeneralErrorNotFoundMessage;
                return RedirectToAction(nameof(Index));
            }

            return View(procedures);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AddProcedureRequestData());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddProcedureRequestData request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            bool result = await procedureService
                .CreateAsync(request);

            if (!result)
            {
                TempData[ErrorMessage] = ProcedureCreateErrorMessage;

                return View(request);
            }


            TempData[SuccessMessage] = ProcedureCreateSuccessMessage;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var procedure = await procedureService
                .GetProcedureDetailsAsync(id);

            if (procedure == null)
            {

                TempData[ErrorMessage] = ProcedureNotFoundMessage;
                return RedirectToAction(nameof(Index));
            }

            return View(procedure);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var procedure = await this.procedureService
                .GetProcedureForEditAsync(id);

            if (procedure == null)
            {
                TempData[ErrorMessage] = ProcedureNotFoundMessage;

                return RedirectToAction(nameof(Index));
            }

            var request = new EditProcedureRequestData
            {
                Id = procedure.Id,
                Name = procedure.Name,
                Description = procedure.Description,
                Price = procedure.Price
            };

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProcedureRequestData request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            bool result = await procedureService.EditAsync(request);

            if (!result)
            {
                TempData[ErrorMessage] = ProcedureEditErrorMessage;

                return View(request);
            }

            TempData[SuccessMessage] = ProcedureEditSuccessMessage;

            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool result = await procedureService.DeleteAsync(id);

            if (!result)
            {
                TempData[ErrorMessage] = ProcedureDeleteErrorMessage;
            }
            else
            {
                TempData[SuccessMessage] = ProcedureDeleteSuccessMessage;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}