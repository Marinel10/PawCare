namespace PawCare.GCommon.Messages
{
    public static class ErrorMessages
    {
        public static class Pet
        {
            public const string NameRequiredMessage = "Pet name is required.";

            public const string NameLengthMessage = "Pet name must be between {2} and {1} characters.";

            public const string GenderRequiredMessage = "Please select a gender.";

            public const string BirthDateRequiredMessage = "Please enter a birth date.";

            public const string ImageUrlMaxLengthMessage = "Image URL cannot exceed {1} characters.";

            public const string InvalidImageUrlMessage = "Please enter a valid image URL.";

            public const string SpeciesRequiredMessage = "Please select a species.";

            public const string SpeciesNameMessage = "Species name is required.";

            public const string BreedRequiredMessage = "This breed does not belong to the selected species.";

            public const string PetNotFoundMessage = "Pet was not found.";

            public const string PetCreateFailedMessage = "Pet could not be created.";

            public const string PetEditFailedMessage = "Pet could not be updated.";

            public const string PetDeleteFailedMessage = "Pet could not be deleted.";
        }

        public static class Appointment
        {
            public const string AppointmentNotFoundMessage = "Appointment was not found.";

            public const string AppointmentCreateFailedMessage = "Appointment could not be created.";

            public const string AppointmentCancelFailedMessage = "Appointment could not be cancelled.";

            public const string ReasonMaxLengthMessage = "Reason cannot exceed {1} characters.";

            public const string PetRequiredMessage = "Please select a pet.";

            public const string ProcedureRequiredMessage = "Please select a procedure.";

            public const string StartTimeRequiredMessage = "Please select an appointment date and time.";

            public const string StartTimeInPastMessage = "Selected date and time must be in the future.";

            public const string TimeUnavailableMessage = "The selected time is unavailable.";


            public const string InvalidStatusMessage = "Invalid appointment status.";

            public const string StatusUpdateFailedMessage = "Appointment status could not be updated.";

            public const string InvalidStatusTransitionMessage = "This appointment status change is not allowed.";


            public const string AlreadyCancelledMessage = "This appointment has already been cancelled.";

            public const string AlreadyCompletedMessage = "This appointment has already been completed.";

            public const string PastAppointmentMessage =  "Past appointments cannot be modified.";
        }

        public static class UserManagement
        {
            public const string InvalidInput = "Invalid user or role data.";

            public const string UserNotFound = "The selected user was not found.";

            public const string RoleNotFound =  "The selected role does not exist.";

            public const string UserAlreadyInRole =  "The user is already assigned to this role.";

            public const string RoleAssignmentFailed = "An error occurred while assigning the role.";

            public const string AdminAccountProtected = "Administrator accounts cannot be modified.";

            public const string UserNotInRole = "The user is not assigned to this role.";

            public const string RoleRemovalFailed =  "An error occurred while removing the role.";

            public const string DefaultRoleCannotBeRemoved = "The User role cannot be removed when it is the user's only role.";

            public const string UserDeletionFailed = "An error occurred while deleting the user.";
        }

        public static class AppointmentManagement
        {
            public const string AppointmentCancellationFailed = "The appointment could not be cancelled.";
        }

        public static class PetManagement
        {

            public const string PetRestoreFailed =  "The pet could not be restored.";

            public const string PetSoftDeleteErrorMessage = "The pet could not be deleted.";

            public const string PetHardDeleteErrorMessage = "The pet could not be permanently deleted.";

        }

        public static class ProcedureManagemet
        {
            public const string ProcedureCreateErrorMessage = "The procedure could not be created.";

            public const string ProcedureEditErrorMessage = "The procedure could not be updated.";

            public const string ProcedureDeleteErrorMessage = "The procedure could not be deleted.";

            public const string ProcedureNotFoundMessage =  "The procedure was not found.";

            public const string ProcedureAlreadyExistsMessage = "A procedure with this name already exists.";

            public const string ProcedureHasAppointmentsMessage = "The procedure cannot be deleted because it is associated with existing appointments.";
        }

        public const string GeneralErrorMessage = "An unexpected error occurred. Please try again later.";


        public const string GeneralErrorNotFoundMessage = "Not found";
    }
}