using System.ComponentModel.DataAnnotations;

namespace PawCare.ViewModels.Appointment
{
    public class AppointmentDetailsViewModel
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string PetName { get; set; } = null!;


        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime StartTime { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime EndTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? Reason { get; set; }
        public string Status { get; set; } = null!;

        public string Procedure { get; set; } = "Veterinary Examination";

       // public AppointmentStatus Status { get; set; }
    }
}
