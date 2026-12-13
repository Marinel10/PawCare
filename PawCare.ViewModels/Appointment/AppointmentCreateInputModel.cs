namespace PawCare.ViewModels.Appointment
{
    using System.ComponentModel.DataAnnotations;

    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Procedure;


    using static PawCare.GCommon.Constants.ValidationConstants.Appointment;
    using static PawCare.GCommon.Messages.ErrorMessages.Appointment;

    public class AppointmentCreateInputModel
    {

        [Required(ErrorMessage = PetRequiredMessage)]
        public int PetId { get; set; }



        [Required(ErrorMessage = StartTimeRequiredMessage)]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }


        [StringLength(ReasonMax, ErrorMessage = ReasonMaxLengthMessage)]
        public string? Reason { get; set; }


        [Required(ErrorMessage = ProcedureRequiredMessage)]
        public int ProcedureId { get; set; }

        
        public IEnumerable<ProcedureViewModel> Procedures { get; set; } = new List<ProcedureViewModel>();

        public IEnumerable<PetViewModel> Pets { get; set; } = new List<PetViewModel>();
    }
}
