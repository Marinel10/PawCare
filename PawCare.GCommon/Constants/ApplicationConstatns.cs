 namespace PawCare.GCommon.Constants
{
    public static class ApplicationConstatns
    {

        public const string UserRoleName = "User";
        public const string AdminRoleName = "Admin";

        public const string ApplicationHomePagePath = "/";


        //Error 
        public const string DefaultReason = "Not added";



        // PaginationConstants
        public const int DefaultPageNumber = 1;

        public const int DefaultPageSize = 6;

        public const int MaxPageSize = 50;




        public const string DefaultMalePetImageUrl = "/img/default-pet-male-image.png";

        public const string DefaultFemalePetImageUrl = "/img/default-pet-female-image.png";

        public static string DefaultGenderImage(string gender)
        {
            if (gender == "Male")
            {
                return DefaultMalePetImageUrl;
            }
            
            return DefaultFemalePetImageUrl;
        }

    }
}
