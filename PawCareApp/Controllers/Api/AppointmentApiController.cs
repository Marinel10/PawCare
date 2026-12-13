namespace PawCare.Controllers.Api
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    using System.Security.Claims;

    using PawCare.Services.Core.Contracts;


    [Authorize]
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


        [HttpGet("[action]")]
        [ProducesResponseType<IEnumerable<string>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<string>>>GetAvailableHours(DateTime date, int? appointmentId = null)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (date == default)
            {
                return BadRequest("Invalid appointment date.");
            }



            var hours = await appointmentService
                   .GetAvailableHoursAsync(date, userId, appointmentId);

            return Ok(hours);
        }


        [Authorize]
        [HttpPost("[action]/{id:int}")]
        [ValidateAntiForgeryToken]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
