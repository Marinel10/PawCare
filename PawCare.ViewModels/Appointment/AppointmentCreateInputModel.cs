namespace PawCare.ViewModels.Appointment
{
    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Procedure;
    using System.ComponentModel.DataAnnotations;

    public class AppointmentCreateInputModel
    {
        public int PetId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }


        public string? Reason { get; set; }

        public int ProcedureId { get; set; }

        
        public IEnumerable<ProcedureViewModel> Procedures { get; set; } = new List<ProcedureViewModel>();

        public IEnumerable<PetViewModel> Pets { get; set; } = new List<PetViewModel>();
    }
}
