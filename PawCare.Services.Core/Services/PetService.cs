
namespace PawCare.Services.Core.Services
{
    using Contracts;
    using Data.Pet.Response;
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data;
    using PawCare.Data.Models;
    using PawCare.Data.Models.Enums;
    using PawCare.Data.Repository.Contracts;
    using PawCare.Services.Data.Pet.Request;
    using System.Collections.Generic;
    using static GCommon.Constants.ApplicationConstatns;

    public class PetService : IPetService
    {

        private readonly IPetRepository petRepository;
        public PetService(IPetRepository petRepository)
        {   

            this.petRepository = petRepository;
        }
        public async Task<IEnumerable<GetAllPetsResponseData>> GetAllPetsAsync()
        {
            IEnumerable<GetAllPetsResponseData> allPetsResponse = await petRepository.AllWithDeletedAsNoTracking()
                .Select(p => new GetAllPetsResponseData ()
                {
                    Id = p.Id,
                    Name = p.Name,
                    GenderName = p.Gender.ToString(),
                    PetImageUrl = p.PetImageUrl ?? DefaultGenderImage(p.Gender.ToString()),
                    BirthDate = p.BirthDate,
                    OwnerId = p.OwnerId,
                    SpeciesName = p.Species.Name,
                    BreedName = p.Breed.Name,
                    IsDeleted = p.IsDeleted
                })
                .ToArrayAsync();

            return allPetsResponse;
        }


        public async Task<IEnumerable<GetAllPetsResponseData>> GetUserPetsAsync(string userId)
        {
            IEnumerable<GetAllPetsResponseData> pets = await petRepository.AllAsNoTracking()
                .Where(p => p.OwnerId == userId && !p.IsDeleted)
                .Select(p => new GetAllPetsResponseData
                {
                    Id = p.Id,
                    Name = p.Name,
                    GenderName = p.Gender.ToString(),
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


        public async Task<GetPetDetailsResponseData?> GetPetDetailsAsync(int petId, string userId)
        {

            GetPetDetailsResponseData? petDetailsAsync = await petRepository.AllAsNoTracking()
                .Where(p => p.Id == petId
                            && p.OwnerId == userId
                            && !p.IsDeleted)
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

        public async Task<GetPetForEditResponseData?> GetPetForEditAsync(int petId, string userId)
        {

            GetPetForEditResponseData? petForEditResponseData = await petRepository.AllAsNoTracking()
                .Where(p => p.Id == petId
                            && p.OwnerId == userId
                            && !p.IsDeleted)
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

        public async Task<bool> EditAsync(EditPetRequestData request)
        {
            var pet = await petRepository.All()
                .FirstOrDefaultAsync(p =>
                    p.Id == request.Id &&
                    p.OwnerId == request.OwnerId &&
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

        public async Task<bool> DeleteAsync(int petId, string userId)
        {
            Pet? pet = await petRepository.All()
                .FirstOrDefaultAsync(p =>
                    p.Id == petId &&
                    p.OwnerId == userId && !p.IsDeleted);

            if (pet == null)
            {
                return false;
            }

            petRepository.SoftDelete(pet);

            await petRepository.SaveChangesAsync();

            return true;
        }

    }
}
