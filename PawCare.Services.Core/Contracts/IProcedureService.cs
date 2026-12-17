namespace PawCare.Services.Core.Contracts
{
    using PawCare.Services.Data.Procedure.Request;

    using PawCare.Services.Data.Procedure.Response;


    public interface IProcedureService
    {
        Task<IEnumerable<GetAllProceduresResponseData>>GetAllProceduresForManagementAsync(string? searchTerm = null);

        Task<bool> CreateAsync(AddProcedureRequestData request);

        Task<GetProcedureDetailsResponseData?>GetProcedureDetailsAsync(int procedureId);

        Task<GetProcedureForEditResponseData?>GetProcedureForEditAsync(int procedureId);

        Task<bool> EditAsync(EditProcedureRequestData request);

        Task<bool> DeleteAsync(int procedureId);
    }
}
