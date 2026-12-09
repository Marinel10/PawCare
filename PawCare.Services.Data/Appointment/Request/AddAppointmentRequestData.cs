

namespace PawCare.Services.Data.Appointment.Request
{
    public class AddAppointmentRequestData
    {
        public int PetId { get; set; }

        public int ProcedureId {  get; set; }
        public string OwnerId { get; set; } = null!;

        public DateTime StartTime { get; set; }

        public DateTime EndTime => StartTime.AddMinutes(30);

        public DateTime CreatedOn => DateTime.Now;

        public string? Reason { get; set; }
    }
}
