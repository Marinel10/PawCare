
namespace PawCare.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;
    
    using PawCare.Web.Controllers;

    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Core.Services;
    using PawCare.Services.Data.Procedure.Response;

    using PawCare.GCommon.Messages;

    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Messages.ErrorMessages;
    using static PawCare.GCommon.Messages.ErrorMessages.ProcedureManagemet;
    using static PawCare.GCommon.Messages.SuccessMessages.ProcedureManagemet;

    public class ProcedureController : BaseController
    {

        private readonly IProcedureService procedureService;

        public ProcedureController(IProcedureService procedureService)
        {
            this.procedureService = procedureService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm = null)
        {
            IEnumerable<GetAllProceduresResponseData> procedures = await procedureService
                .GetAllProceduresForManagementAsync(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            if (!procedures.Any())
            {
                TempData["ErrorMessage"] = "Not found";
                return RedirectToAction(nameof(Index));
            }

            return View(procedures);
        }

        [AllowAnonymous]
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

    }
}
