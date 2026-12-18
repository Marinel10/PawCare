using PawCare.ViewModels.Common;

namespace PawCare.Areas.Admin.ViewModels.PetManagement
{
    public class PetManagementIndexViewModel : PaginationViewModel
    {
        public string? SearchTerm { get; set; }

        public bool? IsDeleted { get; set; }

        public IEnumerable<PetManagementEntryViewModel> Pets
        { get; set; } = new List<PetManagementEntryViewModel>();
     
    }
}
