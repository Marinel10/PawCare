namespace PawCare.ViewModels.Appointment
{
    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Procedure;
    using System.ComponentModel.DataAnnotations;

    public class AppointmentCreateInputModel
    {

        [Required(ErrorMessage = "Please select a pet.")]
        public int PetId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }


        public string? Reason { get; set; }

        [Required(ErrorMessage = "Please select a procedure.")]
        public int ProcedureId { get; set; }

        
        public IEnumerable<ProcedureViewModel> Procedures { get; set; } = new List<ProcedureViewModel>();

        public IEnumerable<PetViewModel> Pets { get; set; } = new List<PetViewModel>();
    }
}
