namespace PawCare.Areas.Admin.ViewModels.PetManagement
{
    public class PetManagementEntryViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? PetImageUrl { get; set; }

        public string OwnerEmail { get; set; } = null!;

        public bool IsDeleted { get; set; }

        public int AppointmentsCount { get; set; }

    }
}
