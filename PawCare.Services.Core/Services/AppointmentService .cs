namespace PawCare.Services.Core.Services
{

    using Contracts;
    using Microsoft.EntityFrameworkCore;
    using PawCare.Data;

    using PawCare.Data.Models;
    using PawCare.Data.Models.Enums;
    using PawCare.Data.Repository.Contracts;

    using PawCare.GCommon.Constants;
    using PawCare.Services.Data.Appointment.Request;
    using PawCare.Services.Data.Appointment.Response;
    using System.Collections.Generic;


    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository appointmentRepository;
        private readonly IPetRepository petRepository;
        private readonly IProcedureRepository procedureRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository, IPetRepository petRepository, IProcedureRepository procedureRepository)
        {
            this.appointmentRepository = appointmentRepository;
            this.petRepository = petRepository; 
            this.procedureRepository = procedureRepository;
        }

        public async Task<IEnumerable<GetAllAppointmentsResponseData>> GetUserAppointmentsAsync(string userId)
        {

            // Automatically complete finished appointments
            await appointmentRepository.All()
                .Where(a =>
                    a.Pet.OwnerId == userId &&
                    a.Status == AppointmentStatus.Confirmed &&
                    a.EndTime <= DateTime.Now)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.Status, AppointmentStatus.Completed));
           


            IEnumerable<GetAllAppointmentsResponseData> appointments =
                await appointmentRepository.AllAsNoTracking()
                    .Where(a => a.Pet.OwnerId == userId)
                    .OrderBy(a => a.Status)
                    .ThenBy(a => a.StartTime)
                    .Select(a => new GetAllAppointmentsResponseData()
                    {
                        Id = a.Id,
                        PetId = a.PetId,
                        PetName = a.Pet.Name,
                        PetImageUrl = a.Pet.PetImageUrl,
                        StartTime = a.StartTime,
                        EndTime = a.EndTime,
                        Reason = a.Reason,
                        Status = a.Status.ToString(),

                        ProcedureName = a.AppointmentProcedure
                        .Select(ap => ap.Procedure.Name)
                        .FirstOrDefault() ?? "Veterinary Examination"
                    })
                    .ToArrayAsync();




            return appointments;
        }

        public async Task<GetAppointmentDetailsResponseData?> GetAppointmentDetailsAsync(int appointmentId, string userId)
        {

            GetAppointmentDetailsResponseData? appointmentData =
                await appointmentRepository.AllAsNoTracking()
                    .Where(a => a.Id == appointmentId &&
                                a.Pet.OwnerId == userId)
                    .Select(a => new GetAppointmentDetailsResponseData()
                    {
                        Id = a.Id,
                        PetId = a.PetId,
                        PetName = a.Pet.Name,
                        StartTime = a.StartTime,
                        EndTime = a.EndTime,
                        CreatedOn = a.CreatedOn,
                        Reason = a.Reason,
                        Status = a.Status.ToString(),

                        ProcedureName = a.AppointmentProcedure
                        .Select(appointmentProcedure => appointmentProcedure.Procedure.Name)
                        .FirstOrDefault() ?? "Veterinary Examination"
                    })
                    .FirstOrDefaultAsync();


            return appointmentData;
        }

        public async Task<GetAppointmentForEditResponseData?> GetAppointmentForEditAsync(int appointmentId, string userId)
        {
            GetAppointmentForEditResponseData? appointmentData =
                await appointmentRepository.AllAsNoTracking()
                    .Where(a => a.Id == appointmentId &&
                                a.Pet.OwnerId == userId &&
                                !a.Pet.IsDeleted &&
                                a.Status != AppointmentStatus.Cancelled &&
                                a.Status != AppointmentStatus.Completed)
                    .Select(a => new GetAppointmentForEditResponseData()
                    {
                        Id = a.Id,
                        PetId = a.PetId,
                        StartTime = a.StartTime,
                        EndTime = a.EndTime,
                        Reason = a.Reason,
                        ProcedureId = a.AppointmentProcedure
                            .Select(ap => ap.ProcedureId)
                            .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

            return appointmentData;
        }

        public async Task<bool> CreateAsync(AddAppointmentRequestData request)
        {

            bool petExists = await petRepository.AllAsNoTracking()
                .AnyAsync(p => p.Id == request.PetId &&
                               p.OwnerId == request.OwnerId && !p.IsDeleted);


            if (!petExists)
            {
                return false;
            }

            bool procedureExists = await procedureRepository.AllAsNoTracking()
                .AnyAsync(p => p.Id == request.ProcedureId);

            if (!procedureExists)
            {
                return false;
            }


            bool hourTaken = await appointmentRepository.AllAsNoTracking()
               .AnyAsync(a =>
                            a.StartTime == request.StartTime &&
                            (a.Status == AppointmentStatus.Pending ||
                             a.Status == AppointmentStatus.Confirmed));

            if (hourTaken)
            {
                return false;
            }

            if (!IsWorkingDay(request.StartTime))
            {
                return false;
            }


            if (request.StartTime <= DateTime.Now || request.EndTime <= DateTime.Now)
            {
                return false;
            }

            Appointment newAppointment = new Appointment()
            {
                PetId = request.PetId,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                CreatedOn = request.CreatedOn,
                Reason = request.Reason?.Trim(),
                Status = AppointmentStatus.Confirmed
            };

            if (request.ProcedureId > 0)
            {
                newAppointment.AppointmentProcedure.Add(
                    new AppointmentProcedure()
                    {
                        ProcedureId = request.ProcedureId
                    });
            }

            try
            {
                await appointmentRepository.AddAsync(newAppointment);
                await appointmentRepository.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e);
                return false;
            }
        }
       
        public async Task<bool> EditAsync(EditAppointmentRequestData request)
        {
            bool petExists = await petRepository.AllAsNoTracking()
                .AnyAsync(p => p.Id == request.PetId &&
                               p.OwnerId == request.OwnerId &&
                               !p.IsDeleted);



            if (!petExists)
            {
                return false;
            }

            bool hourTaken = await appointmentRepository.AllAsNoTracking()
                .AnyAsync(a =>
                           a.Id != request.Id &&
                           a.StartTime == request.StartTime &&
                            (a.Status == AppointmentStatus.Pending ||
                                a.Status == AppointmentStatus.Confirmed));

            if (hourTaken)
            {
                return false;
            }

            if (!IsWorkingDay(request.StartTime))
            {
                return false;
            }


            Appointment? appointment = await appointmentRepository.All()
                .FirstOrDefaultAsync(a =>
                    a.Id == request.Id &&
                    a.Pet.OwnerId == request.OwnerId && !a.Pet.IsDeleted &&
                    a.Status != AppointmentStatus.Cancelled &&
                    a.Status != AppointmentStatus.Completed);



            if (appointment == null)
            {
                return false;
            }

            
            if (request.StartTime <= DateTime.Now || request.EndTime <= request.StartTime)
            {
                return false;
            }

            appointment.PetId = request.PetId;

            appointment.StartTime = request.StartTime;
            appointment.EndTime = request.EndTime;

            appointment.Reason = request.Reason?.Trim();

            try
            {
                await appointmentRepository.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public async Task<bool> CancelAsync(int appointmentId, string userId)
        {
            Appointment? appointment = await appointmentRepository.All()
                .FirstOrDefaultAsync(a =>
                    a.Id == appointmentId &&
                    a.Pet.OwnerId == userId &&
                    !a.Pet.IsDeleted &&
                    a.Status != AppointmentStatus.Cancelled &&
                    a.Status != AppointmentStatus.Completed);

            if (appointment == null)
            {
                return false;
            }

            appointment.Status = AppointmentStatus.Cancelled;

            try
            {
                await appointmentRepository.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e);
                return false;
            }
        }




        public async Task<IEnumerable<string>> GetAvailableHoursAsync(DateTime date, string userId , int? appointmentId = null)
        {

            if (!IsWorkingDay(date))
            {
                return [];
            }

            DateTime start = date.Date.AddHours(8);
            DateTime end = date.Date.AddHours(18);
            DateTime now = DateTime.Now;

            // Exclude the current appointment only if the user owns it.
            if (appointmentId.HasValue)
            {
                bool canEdit = await appointmentRepository.AllAsNoTracking()
                    .AnyAsync(a =>
                        a.Id == appointmentId.Value &&
                        a.Pet.OwnerId == userId &&
                        !a.Pet.IsDeleted &&
                        a.StartTime > now &&
                        (a.Status == AppointmentStatus.Pending ||
                         a.Status == AppointmentStatus.Confirmed));

                if (!canEdit)
                {
                    return [];
                }
            }


            var bookedAppointments = await appointmentRepository.AllAsNoTracking()
                .AsNoTracking()
                .Where(a =>
                    a.Id != appointmentId &&
                    a.StartTime < end &&
                    a.EndTime > start &&
                    (a.Status == AppointmentStatus.Pending ||
                     a.Status == AppointmentStatus.Confirmed))
                .Select(a => new
                {
                    a.StartTime,
                    a.EndTime
                })
                .ToListAsync();

            List<string> availableHours = new();

            for (DateTime slot = start; slot.AddMinutes(30) < end; slot = slot.AddMinutes(30))
            {
                DateTime slotEnd = slot.AddMinutes(30);

                bool isBooked = bookedAppointments.Any(a =>
                    a.StartTime < slotEnd &&
                    a.EndTime > slot);


                // Not booked and is now or next comming hours and not breake hour
                if (!isBooked && slot > now 
                    && ValidationConstants.Appointment.BreakeStartHour  != slot.Hour
                    && ValidationConstants.Appointment.BreakeEndHour != slot.Hour )
                {
                    availableHours.Add(slot.ToString("HH:mm"));
                }
            }


            return availableHours;
        }

        public bool IsWorkingDay(DateTime date)
        {
            return date.DayOfWeek != DayOfWeek.Saturday &&
                   date.DayOfWeek != DayOfWeek.Sunday;
        }


    }
}
