namespace PawCare.GCommon.Messages
{
    public static class SuccessMessages
    {
        public static class Pet
        {
            public const string PetCreatedMessage = "Pet successfully added.";

            public const string PetUpdatedMessage = "Pet successfully updated.";

            public const string PetDeletedMessage = "Pet successfully deleted.";
        }

        public static class Appointment
        {
            public const string AppointmentCreatedMessage =  "Appointment successfully booked.";

            public const string AppointmentUpdatedMessage = "Appointment successfully updated.";

            public const string AppointmentCancelledMessage = "Appointment successfully cancelled.";

            public const string AppointmentConfirmedMessage = "Appointment successfully confirmed.";

            public const string AppointmentCompletedMessage = "Appointment successfully completed.";

            public const string StatusUpdatedMessage = "Appointment status successfully updated.";
        }

        public static class UserManagement
        {
            public const string RoleAssignedSuccessfully = "The role was successfully assigned to the user.";
            
            public const string RoleRemovedSuccessfully = "The role was successfully removed from the user.";

            public const string UserDeletedSuccessfully = "The user was successfully deleted.";
        }
    }
}