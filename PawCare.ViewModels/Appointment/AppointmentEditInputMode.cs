namespace PawCare.ViewModels.Appointment
{
    using System.ComponentModel.DataAnnotations;

    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Procedure;



    using static PawCare.GCommon.Constants.ValidationConstants.Appointment;
    using static PawCare.GCommon.Messages.ErrorMessages.Appointment;

    public class AppointmentEditInputModel
    {

        [Required(ErrorMessage = AppointmentNotFoundMessage)]
        public int Id { get; set; }



        [Range(1, int.MaxValue, ErrorMessage = PetRequiredMessage)]
        public int PetId { get; set; }



        [Range(1, int.MaxValue, ErrorMessage = ProcedureRequiredMessage)]
        public int ProcedureId { get; set; }

        [Required(ErrorMessage = StartTimeRequiredMessage)]
        [DataType(DataType.DateTime)]
        public DateTime? StartTime { get; set; }


        [StringLength(ReasonMax, ErrorMessage = ReasonMaxLengthMessage)]
        public string? Reason { get; set; }

        public IEnumerable<PetViewModel> Pets { get; set; } = new List<PetViewModel>();
        public IEnumerable<ProcedureViewModel> Procedures { get; set; } = new List<ProcedureViewModel>();
    }
}
