using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PawCare.Services.Core.Contracts
{
    using PawCare.Services.Data.Procedure.Response;

    public interface IProcedureService
    {
        Task<IEnumerable<GetAllProceduresResponseData>> GetAllProceduresAsync();
    }
}
