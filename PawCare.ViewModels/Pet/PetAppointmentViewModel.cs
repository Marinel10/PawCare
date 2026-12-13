namespace PawCare.ViewModels.Pet
{

    using System.ComponentModel.DataAnnotations;

    using static PawCare.GCommon.Constants.ValidationConstants.Pet;
    using static PawCare.GCommon.Messages.ErrorMessages.Pet;


    public class PetAppointmentViewModel
    {

        public int Id { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Status { get; set; } = null!;
    }
}
