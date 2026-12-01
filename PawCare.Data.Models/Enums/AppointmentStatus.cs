namespace PawCare.Data.Models.Enums
{
    public enum AppointmentStatus
    {
        /// <summary>
        /// The appointment has been confirmed.
        /// </summary>
        Confirmed = 0,

        /// <summary>
        /// The appointment has been completed.
        /// </summary>
        Completed = 1,

        /// <summary>
        /// The appointment has been cancelled.
        /// </summary>
        Cancelled = 2,


        /// <summary>
        /// The appointment is awaiting confirmation.
        /// </summary>
        Pandding = 3

    }
}
