
namespace PawCare.Areas.Admin.Controllers
{

    using Microsoft.AspNetCore.Mvc;
    using PawCare.Services.Core.Contracts;

    using PawCare.Services.Data.Appointment.Response;
    using System.Security.Claims;

    using PawCare.Areas.Admin.ViewModels.AppointmentManagement;

    using static PawCare.GCommon.Constants.ApplicationConstatns;

    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Messages.ErrorMessages.AppointmentManagement;
    using static PawCare.GCommon.Messages.SuccessMessages.AppointmentManagement;
   using static System.Runtime.InteropServices.JavaScript.JSType;

    public class AppointmentManagementController : BaseAdminController
    {
        private readonly IAppointmentService appointmentService;
        private readonly IPetService petService;
        private readonly IProcedureService procedureService;

        public AppointmentManagementController(IAppointmentService appointmentService, IPetService petService, IProcedureService procedureService)
        {
            this.appointmentService = appointmentService;
            this.petService = petService;
            this.procedureService = procedureService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(DateTime? date)
        {
            DateTime selectedDate = date?.Date ?? DateTime.Today;

            IEnumerable<GetAllAppointmentsResponseData> appointmentsData =
                await appointmentService.GetAppointmentsAsync(selectedDate);

            IEnumerable<AppointmentManagementEntryViewModel> appointments =
                appointmentsData
                    .Select(a => new AppointmentManagementEntryViewModel()
                    {
                        Id = a.Id,
                        PetName = a.PetName,
                        StartTime = a.StartTime,
                        EndTime = a.EndTime,
                        Status = a.Status,
                        ProcedureName = a.ProcedureName
                    })
                    .ToArray();

            ViewData["SelectedDate"] = selectedDate;

            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, DateTime? date)
        {
            bool isCancelled = await appointmentService
                .CancelForManagementAsync(id);

            if (isCancelled)
            {
                TempData[SuccessMessage] = AppointmentCancelledSuccessfully;
            }
            else
            {
                TempData[ErrorMessage] = AppointmentCancellationFailed;
            }

            return RedirectToAction(nameof(Index), new { date });
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            bool isAdmin = User.IsInRole(AdminRoleName);

            GetAppointmentDetailsResponseData? appointmentData =
                await appointmentService
                    .GetAppointmentDetailsAsync(id, userId, isAdmin);

            if (appointmentData == null)
            {
                return NotFound();
            }

            AppointmentManagementDetailsViewModel viewModel =
                new AppointmentManagementDetailsViewModel()
                {
                    Id = appointmentData.Id,
                    PetName = appointmentData.PetName,
                    StartTime = appointmentData.StartTime,
                    CreatedOn = appointmentData.CreatedOn,
                    EndTime = appointmentData.EndTime,
                    Reason = appointmentData.Reason ?? DefaultReason,
                    Status = appointmentData.Status,

                    OwnerEmail = appointmentData.OwnerEmail,

                    ProcedureName = appointmentData.ProcedureName
                };

            return View("Details",viewModel);
        }



    }
}
