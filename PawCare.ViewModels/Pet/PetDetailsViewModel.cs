namespace PawCare.ViewModels.Pet
{
    using System.ComponentModel.DataAnnotations;



    using static PawCare.GCommon.Constants.ValidationConstants.Pet;
    using static PawCare.GCommon.Messages.ErrorMessages.Pet;

    public class PetDetailsViewModel
    {
        [Required(ErrorMessage = PetNotFoundMessage)]
        public int Id { get; set; }


        [Required(ErrorMessage = NameRequiredMessage)]
        [StringLength(NameMax, MinimumLength = NameMin)]
        public string Name { get; set; } = null!;



        [Required(ErrorMessage = GenderRequiredMessage)]
        public string Gender { get; set; } = null!;


        [Required(ErrorMessage = BirthDateRequiredMessage)]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }



        [StringLength(PetImageUrlMax, ErrorMessage = ImageUrlMaxLengthMessage)]
        [Url(ErrorMessage = InvalidImageUrlMessage)]
        public string? PetImageUrl { get; set; }



        [Required(ErrorMessage = SpeciesNameMessage)]
        [StringLength(NameMax, MinimumLength = NameMin)]
        public string SpeciesName { get; set; } = null!;

        public string? BreedName { get; set; }

        public IEnumerable<PetAppointmentViewModel> Appointments { get; set; }
                    = new List<PetAppointmentViewModel>();


    }
}
