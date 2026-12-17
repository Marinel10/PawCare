
namespace PawCare.Areas.Admin.Controllers
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    using PawCareApp.Data.Seeding.Utilities;
    using PawCare.GCommon.Messages;


    using static PawCare.GCommon.Constants.NotificationKeys;
    using static PawCare.GCommon.Messages.ErrorMessages.UserManagement;
    using static PawCare.GCommon.Messages.SuccessMessages.UserManagement;


    using static PawCare.GCommon.Constants.ApplicationConstatns;

    using PawCare.Areas.Admin.ViewModels.UserManagment;

    public class UserManagementController : BaseAdminController
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UserManagementController(UserManager<IdentityUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<UserManagementEntryViewModel> indexViewModel = await userManager
                .Users
                .AsSplitQuery()
                .Select( u => new UserManagementEntryViewModel { 
                    
                    Id = u.Id,
                    Email = u.Email ?? "Email not set. Please check user record!"

                }).ToListAsync();
            foreach (UserManagementEntryViewModel userVm in indexViewModel)
            {
                IdentityUser identityUser =
                    (await userManager.FindByIdAsync(userVm.Id))!;

                userVm.Roles = await userManager.GetRolesAsync(identityUser);
            }

            ViewData["ApplicationRoles"] = IdentitySeeder.DefaultRoles;

            return View(indexViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(UserRoleInputModel inputModel)
        {

            if (!ModelState.IsValid)
            {
                TempData[ErrorMessage] = InvalidInput;
                return BadRequest();
            }

            IdentityUser? dbUser = await userManager.FindByIdAsync(inputModel.UserId);
            if (dbUser == null)
            {
                TempData[ErrorMessage] = UserNotFound;
                return RedirectToAction(nameof(Index));
            }

            if (await userManager.IsInRoleAsync(dbUser, AdminRoleName))
            {
                TempData[ErrorMessage] = AdminAccountProtected;

                return RedirectToAction(nameof(Index));
            }



            IdentityRole? dbRole = await roleManager.FindByNameAsync(inputModel.RoleName);
            if (dbRole == null)
            {
                TempData[ErrorMessage] = RoleNotFound;

                return RedirectToAction(nameof(Index));
            }

            bool userAlreadyInRole = await userManager.IsInRoleAsync(dbUser, inputModel.RoleName);
            if (userAlreadyInRole)
            {
                TempData[WarningMessage] = UserAlreadyInRole;

                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.AddToRoleAsync(dbUser, inputModel.RoleName);
            if (result.Succeeded)
            {
                TempData[SuccessMessage] = RoleAssignedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData[ErrorMessage] = RoleAssignmentFailed;
            }



            return RedirectToAction(nameof(Index));

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(UserRoleInputModel inputModel)
        {

            if (!ModelState.IsValid)
            {
                TempData[ErrorMessage] = InvalidInput;
                return BadRequest();
            }

            IdentityUser? dbUser = await userManager.FindByIdAsync(inputModel.UserId);
            if (dbUser == null)
            {
                TempData[ErrorMessage] = UserNotFound;
                return RedirectToAction(nameof(Index));
            }

            if (await userManager.IsInRoleAsync(dbUser, AdminRoleName))
            {
                TempData[ErrorMessage] = AdminAccountProtected;

                return RedirectToAction(nameof(Index));
            }



            IdentityRole? dbRole = await roleManager.FindByNameAsync(inputModel.RoleName);
            if (dbRole == null)
            {
                TempData[ErrorMessage] = RoleNotFound;

                return RedirectToAction(nameof(Index));
            }

                
            bool userAlreadyInRole = await userManager.IsInRoleAsync(dbUser, inputModel.RoleName);
            
            if (!userAlreadyInRole)
            {
                TempData[WarningMessage] = UserNotInRole;

                return RedirectToAction(nameof(Index));
            }

            IList<string> userRoles = await userManager.GetRolesAsync(dbUser);

            if (dbRole.Name == UserRoleName && userRoles.Count == 1)
            {
                TempData[ErrorMessage] = DefaultRoleCannotBeRemoved;

                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.RemoveFromRoleAsync(dbUser, inputModel.RoleName);
            if (result.Succeeded)
            {
                TempData[SuccessMessage] = RoleRemovedSuccessfully;
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData[ErrorMessage] = RoleRemovalFailed;
            }



            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                TempData[ErrorMessage] = InvalidInput;

                return RedirectToAction(nameof(Index));
            }

            IdentityUser? dbUser = await userManager.FindByIdAsync(userId);

            if (dbUser == null)
            {
                TempData[ErrorMessage] = UserNotFound;

                return RedirectToAction(nameof(Index));
            }

            if (await userManager.IsInRoleAsync(dbUser, AdminRoleName))
            {
                TempData[ErrorMessage] = AdminAccountProtected;

                return RedirectToAction(nameof(Index));
            }

            IdentityResult result = await userManager.DeleteAsync(dbUser);

            if (result.Succeeded)
            {
                TempData[SuccessMessage] = UserDeletedSuccessfully;
            }
            else
            {
                TempData[ErrorMessage] = UserDeletionFailed;
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
