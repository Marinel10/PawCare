using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PawCare.Services.Core.Services
{
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data;
    using PawCare.Data.Repository.Contracts;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Procedure.Response;

    public class ProcedureService : IProcedureService
    {
        private readonly IProcedureRepository procedureRepository;
        public ProcedureService(IProcedureRepository procedureRepository)
        {
            this.procedureRepository = procedureRepository;
        }

        public async Task<IEnumerable<GetAllProceduresResponseData>> GetAllProceduresAsync()
        {
            return await procedureRepository
                .AllAsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new GetAllProceduresResponseData
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToArrayAsync();
        }
    }
}