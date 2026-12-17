namespace PawCare.Areas.Admin.ViewModels.AppointmentManagement
{
    public class AppointmentManagementEntryViewModel
    {
        public int Id { get; set; }

        public string PetName { get; set; } = null!;

        public string OwnerEmail { get; set; } = null!;

        public string ProcedureName { get; set; } = null!;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public string Status { get; set; } = null!;

    }
}
