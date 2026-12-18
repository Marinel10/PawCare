namespace PawCare.Services.Core.Services
{
    using Azure.Core;
    using Contracts;
    using Data.Pet.Request;
    using Data.Pet.Response;
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data.Models;
    using PawCare.Data.Models.Enums;
    using PawCare.Data.Repository.Contracts;
    using PawCare.Services.Data.Appointment.Response;
    using PawCare.Services.Data.Common;
    using System.Collections.Generic;
    using static GCommon.Constants.ApplicationConstatns;
    using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

    public class PetService : IPetService
    {

        private readonly IPetRepository petRepository;
        public PetService(IPetRepository petRepository)
        {   

            this.petRepository = petRepository;
        }



        public async Task<PagedResult<GetAllPetsResponseData>>
         GetAllPetsForManagementAsync(string? searchTerm = null,
                     bool? isDeleted = null,
                     int page = DefaultPageNumber,
                     int pageSize = DefaultPageSize)
        {

            page = Math.Max(DefaultPageNumber, page);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);


            IQueryable<Pet> petsQuery = petRepository
                .AllAsNoTracking()
                .IgnoreQueryFilters();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                petsQuery = petsQuery.Where(p =>
                    p.Name.Contains(searchTerm) ||
                    p.Owner.Email!.Contains(searchTerm));
            }

            // Is deleted filter
            if (isDeleted.HasValue)
            {
                petsQuery = petsQuery.Where(p =>
                    p.IsDeleted == isDeleted.Value);
            }

            // Pagination
            int totalCount = await petsQuery.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize);

            page = Math.Min(Math.Max(1, page), Math.Max(1, totalPages));

            IEnumerable<GetAllPetsResponseData> pets =
                await petsQuery
                    .OrderBy(p => p.IsDeleted)
                    .ThenBy(p => p.Name)
                     .Skip((page - 1) * pageSize)
                     .Take(pageSize)
                    .Select(p => new GetAllPetsResponseData()
                    {
                        Id = p.Id,
                        Name = p.Name,
                        PetImageUrl = p.PetImageUrl,
                        OwnerId = p.OwnerId ?? "Unknown",
                        OwnerEmail = p.Owner.Email ?? "Unknown",
                        IsDeleted = p.IsDeleted
                        
                    })
                    .ToArrayAsync();

            return new PagedResult<GetAllPetsResponseData>
            {
                Items = pets,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }



        public async Task<IEnumerable<GetAllPetsResponseData>> GetUserPetsAsync(string userId, string? searchTerm = null)
        {

            var query = petRepository
                .AllAsNoTracking()
                .Where(p => p.OwnerId == userId && !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchTerm));

            }

            IEnumerable<GetAllPetsResponseData> pets = await query
                .OrderBy(p => p.Name)
                .Select(p => new GetAllPetsResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    GenderName = p.Gender.ToString() ?? "Gender ?",
                    PetImageUrl = p.PetImageUrl ?? DefaultGenderImage(p.Gender.ToString()),
                    BirthDate = p.BirthDate,
                    OwnerId = p.OwnerId,

                    SpeciesName = p.Species.Name,

                    BreedName = p.Breed != null ? p.Breed.Name : string.Empty,
                    IsDeleted = p.IsDeleted
                })
                .ToArrayAsync();


            return pets;
        }



        public async Task<bool> CreateAsync(AddPetRequestData request)
        {
            Pet newPet = new Pet()
            {
                Name = request.Name.Trim(),
                Gender = (PetGender)request.Gender,
                BirthDate = request.BirthDate,
                PetImageUrl = request.PetImageUrl,
                SpeciesId = request.SpeciesId,
                BreedId = request.BreedId,
                OwnerId = request.OwnerId,
                IsDeleted = false
            };

            try
            {
                await petRepository.AddAsync(newPet);
                await petRepository.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

            }
           
            return false;
        }



        public async Task<GetPetDetailsResponseData?> GetPetDetailsAsync(int petId, string userId, bool isAdmin)
        {

            GetPetDetailsResponseData? petDetailsAsync = await petRepository.AllAsNoTracking()
                .Where(p => p.Id == petId &&
                            (isAdmin || p.OwnerId == userId) &&
                            !p.IsDeleted)
                .Select(p => new GetPetDetailsResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    Gender = p.Gender.ToString(),
                    BirthDate = p.BirthDate,
                    PetImageUrl = p.PetImageUrl ?? DefaultGenderImage(p.Gender.ToString()),
                    SpeciesName = p.Species.Name,
                    BreedName = p.Breed != null ? p.Breed.Name  : null!,

                    Appointments = p.Appointments
                        .OrderBy(a => a.StartTime < DateTime.Now)
                        .ThenBy(a => a.StartTime >= DateTime.Now ? a.StartTime : (DateTime?)null)
                        .ThenByDescending(a => a.StartTime)
                    .Select(a => new PetAppointmentResponseData()
                    {
                        Id = a.Id,
                        StartTime = a.StartTime,
                        EndTime = a.EndTime,
                        Status = a.Status.ToString()
                    })
                    .ToArray()
                })
                .FirstOrDefaultAsync();



            return petDetailsAsync;
        }



        public async Task<GetPetForEditResponseData?> GetPetForEditAsync(int petId, string userId, bool isAdmin)
        {

            GetPetForEditResponseData? petForEditResponseData = await petRepository.AllAsNoTracking()
                .Where(p =>
                         p.Id == petId &&
                        (isAdmin || p.OwnerId == userId) &&
                        !p.IsDeleted)
                .Select(p => new GetPetForEditResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    Gender = (int)p.Gender,
                    BirthDate = p.BirthDate,
                    PetImageUrl = p.PetImageUrl,
                    SpeciesId = p.SpeciesId,
                    BreedId = p.BreedId
                })
                .FirstOrDefaultAsync();

            return petForEditResponseData;
        }



        public async Task<bool> EditAsync(EditPetRequestData request, bool isAdmin)
        {
            var pet = await petRepository.All()
                .FirstOrDefaultAsync(p =>
                     p.Id == request.Id &&
                    (isAdmin || p.OwnerId == request.OwnerId) &&
                    !p.IsDeleted);

            if (pet == null)
            {
                return false;
            }

            pet.Name = request.Name;
            pet.Gender = (PetGender)request.Gender;
            pet.BirthDate = request.BirthDate;
            pet.PetImageUrl = request.PetImageUrl;
            pet.SpeciesId = request.SpeciesId;
            pet.BreedId = request.BreedId;

            await petRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SoftDeleteAsync(int petId, string userId, bool isAdmin)
        {
            Pet? pet = await petRepository.All()
                .FirstOrDefaultAsync(p =>
                     p.Id == petId &&
                    (isAdmin || p.OwnerId == userId) &&
                    !p.IsDeleted);

            if (pet == null)
            {
                return false;
            }

            petRepository.SoftDelete(pet);

            await petRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RestoreAsync(int petId, bool isAdmin)
        {
            Pet? pet = await petRepository.All()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p =>
                    p.Id == petId &&
                    p.IsDeleted);

            if (pet == null || !isAdmin)
            {
                return false;
            }


            petRepository.Recover(pet);


            try
            {
                await petRepository.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e);

                return false;
            }
        }


        public async Task<bool> HardDeleteAsync(int petId, bool isAdmin)
        {
            if (!isAdmin)
            {
                return false;
            }

            Pet? pet = await petRepository.All()
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p =>
                    p.Id == petId &&
                    p.IsDeleted);

            if (pet == null)
            {
                return false;
            }

            petRepository.Remove(pet);

            await petRepository.SaveChangesAsync();

            return true;
        }

    }
}
