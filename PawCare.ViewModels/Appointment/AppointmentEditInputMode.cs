namespace PawCare.ViewModels.Appointment
{
    using PawCare.ViewModels.Pet;
    using PawCare.ViewModels.Procedure;
    using System.ComponentModel.DataAnnotations;

    public class AppointmentEditInputModel
    {
        public int Id { get; set; }
        public int PetId { get; set; }

        public int ProcedureId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime? StartTime { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime? EndTime { get; set; }

        public string? Reason { get; set; }

        public IEnumerable<PetViewModel> Pets { get; set; } = new List<PetViewModel>();
        public IEnumerable<ProcedureViewModel> Procedures { get; set; } = new List<ProcedureViewModel>();
    }
}
