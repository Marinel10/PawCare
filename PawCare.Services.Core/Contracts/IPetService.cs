namespace PawCare.Services.Core.Contracts
{
    using PawCare.Services.Data.Pet.Response;
    using PawCare.Services.Data.Pet.Request;

    public interface IPetService
    {
        Task<IEnumerable<GetAllPetsResponseData>> GetAllPetsForManagementAsync(string? searchTerm = null, bool? isDeleted = null);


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
