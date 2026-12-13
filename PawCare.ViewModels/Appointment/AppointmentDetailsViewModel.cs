namespace PawCare.ViewModels.Appointment
{

    using System.ComponentModel.DataAnnotations;

    using static PawCare.GCommon.Constants.ValidationConstants.Appointment;
    using static PawCare.GCommon.Messages.ErrorMessages.Appointment;
    public class AppointmentDetailsViewModel
    {
        [Required(ErrorMessage = AppointmentNotFoundMessage)]
        public int Id { get; set; }



        [Range(1, int.MaxValue, ErrorMessage = PetRequiredMessage)]
        public int PetId { get; set; }



        public string PetName { get; set; } = null!;



        [Required(ErrorMessage = StartTimeRequiredMessage)]
        [DisplayFormat(DataFormatString = AppointmentDisplayFormat)]
        public DateTime StartTime { get; set; }



        [DisplayFormat(DataFormatString = AppointmentDisplayFormat)]
        public DateTime EndTime { get; set; }



        [Required(ErrorMessage = AppointmentCreateFailedMessage)]
        public DateTime CreatedOn { get; set; }



        [StringLength(ReasonMax)]
        public string? Reason { get; set; }


        public string Status { get; set; } = null!;

        public string ProcedureName { get; set; } = null!;

       // public AppointmentStatus Status { get; set; }
    }
}
