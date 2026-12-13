namespace PawCare.ViewModels.Pet
{
    using System.ComponentModel.DataAnnotations;

    using PawCare.ViewModels.Breed;
    using PawCare.ViewModels.Species;

    using static PawCare.GCommon.Constants.ValidationConstants.Pet;
    using static PawCare.GCommon.Messages.ErrorMessages.Pet;

    public class EditPetInputModel
    {

        [Required(ErrorMessage = PetNotFoundMessage)]
        public int Id { get; set; }

        [Required(ErrorMessage = NameRequiredMessage)]
        [StringLength(NameMax, MinimumLength = NameMin)]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = GenderRequiredMessage)]
        public int Gender { get; set; }

        [Required(ErrorMessage = BirthDateRequiredMessage)]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [StringLength(PetImageUrlMax,ErrorMessage = ImageUrlMaxLengthMessage)]
        [Url(ErrorMessage = InvalidImageUrlMessage)]
        public string? PetImageUrl { get; set; }


        [Required(ErrorMessage = SpeciesRequiredMessage)]
        public int SpeciesId { get; set; }


        public int? BreedId { get; set; }


        public IEnumerable<SpeciesViewModel> Species { get; set; }
            = new List<SpeciesViewModel>();
        public IEnumerable<BreedViewModel> Breeds { get; set; }
         = new List<BreedViewModel>();
    }
}
