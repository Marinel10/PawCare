namespace PawCare.Areas.Admin.ViewModels.PetManagement
{
    public class PetManagementIndexViewModel
    {
        public string? SearchTerm { get; set; }

        public bool? IsDeleted { get; set; }

        public IEnumerable<PetManagementEntryViewModel> Pets
        { get; set; } = new List<PetManagementEntryViewModel>();

        public int TotalPets { get; set; }

        public int ActivePets { get; set; }

        public int DeletedPets { get; set; }
    }
}
