namespace PawCare.Services.Core.Contracts
{
    using PawCare.Data.Models.Enums;
    using PawCare.Services.Data.Common;
    using PawCare.Services.Data.Pet.Request;
    using PawCare.Services.Data.Pet.Response;

    using static PawCare.GCommon.Constants.ApplicationConstatns;

    public interface IPetService
    {
        Task<PagedResult<GetAllPetsResponseData>>
         GetAllPetsForManagementAsync(string? searchTerm = null, bool? isDeleted = null, int page = DefaultPageNumber, int pageSize = DefaultPageSize);


        Task<IEnumerable<GetAllPetsResponseData>> GetUserPetsAsync(string userId,string? searchTerm = null);

        Task<bool> CreateAsync(AddPetRequestData request);


        Task<GetPetDetailsResponseData?> GetPetDetailsAsync(int petId, string userId, bool isAdmin);

        Task<GetPetForEditResponseData?> GetPetForEditAsync(int petId, string userId,bool isAdmin);

        Task<bool> EditAsync(EditPetRequestData request, bool isAdmin);


        Task<bool> SoftDeleteAsync(int petId, string userId, bool isAdmin);

        Task<bool> RestoreAsync(int petId, bool isAdmin);

        Task<bool> HardDeleteAsync(int petId, bool isAdmin);

    }
}
