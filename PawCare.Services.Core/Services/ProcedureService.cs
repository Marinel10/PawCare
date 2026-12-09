using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PawCare.Services.Core.Services
{
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data;
    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Procedure.Response;

    public class ProcedureService : IProcedureService
    {
        private readonly PawCareDbContext dbContext;

        public ProcedureService(PawCareDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<GetAllProceduresResponseData>> GetAllProceduresAsync()
        {
            return await dbContext.Procedures
                .AsNoTracking()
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