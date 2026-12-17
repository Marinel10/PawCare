using System;   

namespace PawCare.GCommon.Constants
{
    public static class ApplicationConstatns
    {

        public const string UserRoleName = "User";
        public const string AdminRoleName = "Admin";

        public const string ApplicationHomePagePath = "/";

        public const string DefaultReason = "Not added";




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
