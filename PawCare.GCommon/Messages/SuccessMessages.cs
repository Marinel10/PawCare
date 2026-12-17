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
        
        public static class AppointmentManagement
        {
            public const string AppointmentCancelledSuccessfully = "The appointment was successfully cancelled.";
        }

        public static class PetManagement
        {

            public const string PetRestoredSuccessfully = "The pet was successfully restored.";
            

            public const string PetSoftDeleteSuccessMessage = "The pet was deleted.";
            

            public const string PetHardDeleteSuccessMessage =  "The pet was permanently deleted.";
           

            
        }

        public static class ProcedureManagemet
        {
         
            public const string ProcedureCreateSuccessMessage = "The procedure was successfully created.";

            public const string ProcedureEditSuccessMessage = "The procedure was successfully updated.";

            public const string ProcedureDeleteSuccessMessage = "The procedure was successfully deleted.";
        }

    }
}