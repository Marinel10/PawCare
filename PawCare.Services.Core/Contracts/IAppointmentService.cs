namespace PawCare.Services.Core.Contracts
{
    using PawCare.Data.Models.Enums;

    using PawCare.Services.Data.Appointment.Request;
    using PawCare.Services.Data.Appointment.Response;

    public interface IAppointmentService
    {
        Task<IEnumerable<GetAllAppointmentsResponseData>>GetAppointmentsAsync(DateTime? date = null);

        Task<IEnumerable<GetAllAppointmentsResponseData>>GetUserAppointmentsAsync(string userId, string? searchTerm = null, AppointmentStatus? status = null,DateTime? date = null);

        Task<GetAppointmentDetailsResponseData?> GetAppointmentDetailsAsync(int appointmentId, string userId, bool isAdmin = false);

        Task<GetAppointmentForEditResponseData?> GetAppointmentForEditAsync(int appointmentId, string userId);

        Task<bool> CreateAsync(AddAppointmentRequestData request);

        Task<bool> EditAsync(EditAppointmentRequestData request);

        Task<bool> CancelAsync(int appointmentId, string userId);

        Task<bool> CancelForManagementAsync(int appointmentId);

        Task<IEnumerable<string>> GetAvailableHoursAsync(DateTime date, string userId , int? appointmentId);

        bool IsWorkingDay(DateTime date);

    }
}
