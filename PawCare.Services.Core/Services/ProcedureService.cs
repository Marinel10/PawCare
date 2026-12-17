namespace PawCare.Services.Core.Services
{
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data.Models;

    using PawCare.Data.Repository.Contracts;


    using PawCare.Services.Core.Contracts;
    using PawCare.Services.Data.Procedure.Request;
    using PawCare.Services.Data.Procedure.Response;

    public class ProcedureService : IProcedureService
    {
        private readonly IProcedureRepository procedureRepository;
        public ProcedureService(IProcedureRepository procedureRepository)
        {
            this.procedureRepository = procedureRepository;
        }

        public async Task<IEnumerable<GetAllProceduresResponseData>> GetAllProceduresForManagementAsync(string? searchTerm = null)
        {
            IQueryable<Procedure> query = procedureRepository
                .AllAsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Description.ToLower().Contains(searchTerm));
            }

            return await query
                .OrderBy(p => p.Name)
                .Select(p => new GetAllProceduresResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                })
                .ToListAsync();
        }


        public async Task<bool> CreateAsync(AddProcedureRequestData request)
        {
            bool exists = await procedureRepository
                .AllAsNoTracking()
                .AnyAsync(p => p.Name == request.Name.Trim());

            if (exists)
            {
                return false;
            }

            Procedure procedure = new Procedure
            {
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Price = request.Price
            };

            await procedureRepository.AddAsync(procedure);
            await procedureRepository.SaveChangesAsync();

            return true;
        }

        public async Task<GetProcedureDetailsResponseData?>GetProcedureDetailsAsync(int procedureId)
        {
            return await procedureRepository
                .AllAsNoTracking()
                .Where(p => p.Id == procedureId)
                .Select(p => new GetProcedureDetailsResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price
                })
                .FirstOrDefaultAsync();
        }

        public async Task<GetProcedureForEditResponseData?>GetProcedureForEditAsync(int procedureId)
        {
            return await procedureRepository
                .AllAsNoTracking()
                .Where(p => p.Id == procedureId)
                .Select(p => new GetProcedureForEditResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> EditAsync(EditProcedureRequestData request)
        {
            Procedure? procedure = await procedureRepository
                .All()
                .FirstOrDefaultAsync(p => p.Id == request.Id);

            if (procedure == null)
            {
                return false;
            }

            bool exists = await procedureRepository
                .AllAsNoTracking()
                .AnyAsync(p => p.Name == request.Name.Trim() &&
                               p.Id != request.Id);

            if (exists)
            {
                return false;
            }

            procedure.Name = request.Name.Trim();
            procedure.Description = request.Description.Trim();
            procedure.Price = request.Price;

            await procedureRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int procedureId)
        {
            Procedure? procedure = await procedureRepository
                .All()
                .FirstOrDefaultAsync(p => p.Id == procedureId);

            if (procedure == null)
            {
                return false;
            }

            procedureRepository.Remove(procedure);

            await procedureRepository.SaveChangesAsync();

            return true;
        }






    }
}