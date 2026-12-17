
namespace PawCare.Services.Data.Appointment.Response
{
    public class GetAppointmentDetailsResponseData
    {
        public int Id { get; set; }

        public int PetId { get; set; }

        public string PetName { get; set; } = null!;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public DateTime CreatedOn { get; set; }

        public string? Reason { get; set; }

        public string Status { get; set; } = null!;

        public string ProcedureName { get; set; } = null!;

        public string OwnerEmail { get; set; } = null!;
    }
}
