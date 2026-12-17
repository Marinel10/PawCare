namespace PawCare.Areas.Admin.ViewModels.UserManagment
{

    using System.ComponentModel.DataAnnotations;
    using static PawCare.GCommon.Constants.ValidationConstants.UserRole;


    public class UserRoleInputModel
    {
        [Required]
        [MaxLength(IdentityUserIdMaxLength)]
        public string UserId { get; set; } = null!;

        [Required]
        [MaxLength(IdentityUserRoleNameMaxLength)]
        public string RoleName { get; set; } = null!;

    }
}
