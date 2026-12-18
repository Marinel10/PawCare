namespace PawCare.Controllers
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    using PawCare.Data.Models.Enums;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Common;
    using PawCare.Services.Data.Appointment.Request;
    using PawCare.Services.Data.Appointment.Response;
    using PawCare.Services.Data.Pet.Response;
    using PawCare.Services.Data.Procedure.Response;
    using PawCare.ViewModels.Appointment;
    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Procedure;
    using PawCare.Web.Controllers;
    using System.Security.Claims;

    using static PawCare.GCommon.Constants.ApplicationConstatns;
    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Messages.ErrorMessages.Appointment;
    using static PawCare.GCommon.Messages.SuccessMessages.Appointment;


    [Authorize]
    public class AppointmentsController : BaseController
    {
        private readonly IAppointmentService appointmentService;
        private readonly IPetService petService;
        private readonly IProcedureService procedureService;

        public AppointmentsController(IAppointmentService appointmentService, IPetService petService, IProcedureService procedureService)
        {
            this.appointmentService = appointmentService;
            this.petService = petService;
            this.procedureService = procedureService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
                       string? searchTerm = null,
                        AppointmentStatus? status = null,
                        DateTime? date = null,
                        int page = DefaultPageNumber)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            PagedResult<GetAllAppointmentsResponseData> result =
                await appointmentService.GetUserAppointmentsAsync(
                    userId, searchTerm, status, date, page, DefaultPageSize);


            if (result == null)
            {
                TempData["ErrorMessage"] = "Not found";
                return NotFound();
            }



            IEnumerable<AppointmentViewModel> model = result.Items
                .Select(a => new AppointmentViewModel
                {
                    Id = a.Id,
                    PetId = a.PetId,
                    PetName = a.PetName,
                    PetImageUrl = a.PetImageUrl,
                    StartTime = a.StartTime,
                    EndTime = a.EndTime,
                    Reason = a.Reason,
                    Status = a.Status,

                    ProcedureName = a.ProcedureName
                })
                .ToArray();


            // Filters
            ViewBag.SearchTerm = searchTerm;
            ViewBag.Status = status;
            ViewBag.Date = date?.ToString("yyyy-MM-dd");


            // Pagination
            ViewBag.CurrentPage = result.CurrentPage;
            ViewBag.TotalPages = result.TotalPages;
            ViewBag.TotalCount = result.TotalCount;
            ViewBag.PageSize = result.PageSize;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            GetAppointmentDetailsResponseData? appointmentData =
                await appointmentService.GetAppointmentDetailsAsync(id,userId);

            if (appointmentData == null)
            {
                return NotFound();
            }


            AppointmentDetailsViewModel model = new AppointmentDetailsViewModel()
            {
                Id = appointmentData.Id,
                PetId = appointmentData.PetId,
                PetName = appointmentData.PetName,
                StartTime = appointmentData.StartTime,
                EndTime = appointmentData.EndTime,
                CreatedOn = appointmentData.CreatedOn,
                Reason = appointmentData.Reason,
                Status = appointmentData.Status,
                ProcedureName = appointmentData.ProcedureName
            };

           
            
           

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }


            AppointmentCreateInputModel model = new AppointmentCreateInputModel()
            {
                Pets = await PetDropdownsAsync(userId),
                Procedures = await ProcedureDropdownsAsync()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AppointmentCreateInputModel inputModel)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (inputModel.StartTime <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(AppointmentCreateInputModel.StartTime), StartTimeInPastMessage);
            }


            if (!ModelState.IsValid)
            {                
                inputModel.Pets = await PetDropdownsAsync(userId);
                inputModel.Procedures = await ProcedureDropdownsAsync();

                return View(inputModel);
            }

            if(inputModel.ProcedureId < 0)
            {
                return Challenge();
            }

            if (inputModel.PetId <= 0)
            {
                ModelState.AddModelError(nameof(inputModel.PetId), PetRequiredMessage);
            }


            AddAppointmentRequestData request = new AddAppointmentRequestData()
            {
                OwnerId = userId,
                PetId = inputModel.PetId,
                ProcedureId = inputModel.ProcedureId,
                StartTime = inputModel.StartTime,
                Reason = inputModel.Reason
            };

            bool isCreated = await appointmentService.CreateAsync(request);

            if (!isCreated)
            {
                ModelState.AddModelError(string.Empty, "Unable to book appointment. Check the selected pet and dates.");
                ModelState.AddModelError(nameof(inputModel.StartTime),  "The selected time is already booked. Please choose another available time.");
                inputModel.Pets = await PetDropdownsAsync(userId);
                inputModel.Procedures = await ProcedureDropdownsAsync();
                return View(inputModel);
            }

            TempData[SuccessMessage] = AppointmentCreatedMessage;

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            GetAppointmentForEditResponseData? appointmentData = await appointmentService.GetAppointmentForEditAsync(id, userId);

            if (appointmentData == null)
            {
                return NotFound();
            }

            AppointmentEditInputModel model = new AppointmentEditInputModel()
            {
                Id = appointmentData.Id,
                PetId = appointmentData.PetId,
                ProcedureId = appointmentData.ProcedureId,
                StartTime = appointmentData.StartTime,
                Reason = appointmentData.Reason,

                Pets = await PetDropdownsAsync(userId),
                Procedures = await ProcedureDropdownsAsync()
            };

            return View(model);
        }

    
        [HttpPost]
        public async Task<IActionResult> Edit(int id, AppointmentEditInputModel inputModel)
        {
            string? userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (id != inputModel.Id)
            {
                return BadRequest();
            }

            ValidateTimes(inputModel.StartTime);

           

            if (!ModelState.IsValid)
            {
                inputModel.Pets = await PetDropdownsAsync(userId);
                inputModel.Procedures = await ProcedureDropdownsAsync();

                return View(inputModel);
            }

           

            EditAppointmentRequestData request = new EditAppointmentRequestData()
            {
                Id = id,
                OwnerId = userId,
                PetId = inputModel.PetId,
                StartTime = inputModel.StartTime!.Value,
                Reason = inputModel.Reason
            };

            bool isEdited = await appointmentService.EditAsync(request);

            if (!isEdited)
            {

                ModelState.AddModelError(string.Empty, "Unable to edit appointment. Check ownership, status and dates.");
                
                ModelState.AddModelError(nameof(inputModel.StartTime), TimeUnavailableMessage);


                inputModel.Pets = await PetDropdownsAsync(userId);

                inputModel.Procedures = await ProcedureDropdownsAsync();

                return View(inputModel);
            }


            TempData[SuccessMessage] = AppointmentUpdatedMessage;

            return RedirectToAction(nameof(Details), new { id });
        }





        private async Task<IEnumerable<PetViewModel>> PetDropdownsAsync(string userId)
        {
            IEnumerable<GetAllPetsResponseData> petsData =
                await petService.GetUserPetsAsync(userId);

            IEnumerable<PetViewModel> pets = petsData
                .Select(p => new PetViewModel()
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToArray();

            return pets;
        }

        private async Task<IEnumerable<ProcedureViewModel>> ProcedureDropdownsAsync()
        {
            IEnumerable<GetAllProceduresResponseData> proceduresData =
                await procedureService.GetAllProceduresForManagementAsync();

            IEnumerable<ProcedureViewModel> procedures = proceduresData
                .Select(p => new ProcedureViewModel()
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToArray();

            return procedures;
        }



        private void ValidateTimes(DateTime? startTime)
        {
            if (startTime.HasValue && startTime.Value <= DateTime.Now)
            {
                ModelState.AddModelError(nameof(AppointmentCreateInputModel.StartTime),StartTimeInPastMessage);

                ModelState.AddModelError(nameof(AppointmentEditInputModel.StartTime), StartTimeInPastMessage);
            }
        }
    }
}
