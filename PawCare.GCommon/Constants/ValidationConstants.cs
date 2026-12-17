namespace PawCare.GCommon.Constants
{
    public static class ValidationConstants
    {

        public static class Pet
        {
            public const int NameMin = 2;
            public const int NameMax= 100;
            public const int PetImageUrlMax = 2047;
            public const string BirthDateColumnType = "smalldatetime";
            public const int MinBirthYear = 1900;


        }
        public static class Species
        {
            public const int NameMin = 2;
            public const int NameMax = 100;
        }
        public static class Breed
        {
            public const int NameMin = 2;
            public const int NameMax = 100;
        }
        public static class Appointment
        {
            public const int ReasonMax = 500;
            public const int BreakeStartHour = 13;
            public const int BreakeEndHour = 14;
            public const string AppointmentDateColumnType = "smalldatetime";

            public const string AppointmentDisplayFormat = "{0:dd.MM.yyyy HH:mm}";
        }

        
        public static class Procedure
        {
            public const int NameMin = 2;
            public const int NameMax = 100;

            public const int DescriptionMin = 10;
            public const int DescriptionMax = 2000;

            public const double PriceMinValue = 0.01;
            public const double PriceMaxValue = 100000.00;


            public const string ProcedureNameRequiredMessage = "The procedure name is required.";

            public const string ProcedureNameLengthMessage =  "The procedure name must be between {2} and {1} characters.";

            public const string ProcedureDescriptionRequiredMessage = "The procedure description is required.";

            public const string ProcedureDescriptionLengthMessage = "The description must be between {2} and {1} characters.";

            public const string ProcedurePriceRangeMessage = "The price must be between {1} and {2}.";

            public const string ProcedureIdInvalidMessage = "Invalid procedure identifier.";
        }

        public static class MedicalRecord
        {
            public const int DiagnosisMin = 10;
            public const int DiagnosisMax = 1000;
            public const int TreatmentMax = 2000;
            public const int NotesMax = 3000;

            public const string MedicalRecordDateColumnType = "smalldatetime";
        }

        public static class UserRole
        {
            public const int IdentityUserIdMaxLength = 450;
            public const int IdentityUserRoleNameMaxLength = 255;

        }
    }
}
