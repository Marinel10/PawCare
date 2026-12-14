namespace PawCare.Services.Core.Contracts
{
    using PawCare.Services.Data.Procedure.Response;

    public interface IProcedureService
    {
        Task<IEnumerable<GetAllProceduresResponseData>> GetAllProceduresAsync();
    }
}
