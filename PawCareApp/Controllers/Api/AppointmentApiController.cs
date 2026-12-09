using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PawCare.Services.Core.Contracts;
using System.Security.Claims;

namespace PawCare.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentApiController : ControllerBase
    {
        private readonly IAppointmentService appointmentService;
        private readonly IPetService petService;
        private readonly IProcedureService procedureService;
        public AppointmentApiController(IAppointmentService appointmentService, IPetService petService, IProcedureService procedureService)
        {
            this.appointmentService = appointmentService;
            this.petService = petService;
            this.procedureService = procedureService;
        }

        // този метод повече е за Create

        //  api/AppointmentApi/GetAvailableHours?date=2026-12-10

        //Затова за Edit бих разширил метода с optional параметър:  int? appointmentId

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<string>>>GetAvailableHours(DateTime date)
        {
            if (date == default)
            {
                return BadRequest("Invalid appointment date.");
            }

            var hours = await appointmentService
                .GetAvailableHoursAsync(date);

            return Ok(hours);
        }


        [Authorize]
        [HttpPost("[action]/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            bool isCancelled =
                await appointmentService.CancelAsync(id, userId);

            if (!isCancelled)
            {
                return NotFound();
            }

            return Ok(new
            {
                message = "Appointment successfully cancelled!"
            });
        }



    }
}
