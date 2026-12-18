namespace PawCare.Services.Core.Services
{
    using Microsoft.EntityFrameworkCore;

    using System.Collections.Generic;


    using PawCare.Data.Models;
    using PawCare.Data.Models.Enums;
    using PawCare.Data.Repository.Contracts;


    using Contracts;
    using PawCare.Services.Data.Common;

    using Data.Appointment.Request;
    using Data.Appointment.Response;



    using PawCare.GCommon.Constants;
    using static PawCare.GCommon.Constants.ApplicationConstatns;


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

        public async Task<IEnumerable<GetAllAppointmentsResponseData>> GetAppointmentsAsync(DateTime? date = null)
        {

            // Automatically complete finished appointments
            await appointmentRepository.All()
                .Where(a =>
                    a.Status == AppointmentStatus.Confirmed &&
                    a.EndTime <= DateTime.Now)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.Status, AppointmentStatus.Completed));



            var appointmentsQuery = appointmentRepository
                .AllAsNoTracking();


            if (date.HasValue)
            {
                DateTime startOfDay = date.Value.Date;
                DateTime endOfDay = startOfDay.AddDays(1);

                appointmentsQuery = appointmentsQuery
                    .Where(a =>
                        a.StartTime >= startOfDay &&
                        a.StartTime < endOfDay);
            }



            IEnumerable<GetAllAppointmentsResponseData> appointments =
                await appointmentsQuery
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

        public async Task<PagedResult<GetAllAppointmentsResponseData>>
        GetUserAppointmentsAsync(string userId,
                    string? searchTerm = null,
                    AppointmentStatus? status = null,
                    DateTime? date = null,
                    int page = DefaultPageNumber,
                    int pageSize = DefaultPageSize)
        {

            page = Math.Max(DefaultPageNumber, page);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);




            // Automatically complete finished appointments
            await appointmentRepository.All()
                .Where(a =>
                    a.Pet.OwnerId == userId &&
                    a.Status == AppointmentStatus.Confirmed &&
                    a.EndTime <= DateTime.Now)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(a => a.Status, AppointmentStatus.Completed));

            var query = appointmentRepository
                .AllAsNoTracking()
                .Where(a => a.Pet.OwnerId == userId);

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();

                query = query.Where(a =>
                    a.Pet.Name.ToLower().Contains(searchTerm) ||

                    (a.Reason != null &&
                     a.Reason.ToLower().Contains(searchTerm)) ||

                    a.AppointmentProcedure.Any(ap =>
                        ap.Procedure.Name.ToLower().Contains(searchTerm)));
            }

            // Status filter
            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            // Date filter
            if (date.HasValue)
            {
                DateTime startDate = date.Value.Date;
                DateTime endDate = startDate.AddDays(1);

                query = query.Where(a =>
                    a.StartTime >= startDate &&
                    a.StartTime < endDate);
            }


            // Pagination
            int totalCount = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalCount / pageSize);


            page = Math.Min(page, Math.Max(1, totalPages));


            IEnumerable<GetAllAppointmentsResponseData> appointments =
                await query
                      .OrderBy(a => a.StartTime < DateTime.Now)
                      .ThenBy(a => a.StartTime >= DateTime.Now ? a.StartTime : (DateTime?)null)
                      .ThenByDescending(a => a.StartTime)
                      .ThenBy(a => a.Id)
                      .Skip((page - 1) * pageSize)
                       .Take(pageSize)
                    .Select(a => new GetAllAppointmentsResponseData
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

            return new PagedResult<GetAllAppointmentsResponseData>
            {
                Items = appointments,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<GetAppointmentDetailsResponseData?> GetAppointmentDetailsAsync(int appointmentId, string userId, bool isAdmin = false)
        {

            GetAppointmentDetailsResponseData? appointmentData =
            await appointmentRepository.AllAsNoTracking()
               .Where(a =>
                   a.Id == appointmentId &&
                   (isAdmin || a.Pet.OwnerId == userId))
                       .Select(a => new GetAppointmentDetailsResponseData()
                        {
                            Id = a.Id,
                            PetId = a.PetId,
                            PetName = a.Pet.Name,
                            StartTime = a.StartTime,
                            EndTime = a.EndTime,
                            CreatedOn = a.CreatedOn,
                            Reason = a.Reason ?? DefaultReason,
                            Status = a.Status.ToString(),

                            OwnerEmail = a.Pet.Owner.Email ?? ":D ",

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
            if (string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            return await CancelInternalAsync(appointmentId, userId);
        }

        public async Task<bool> CancelForManagementAsync(int appointmentId)
        {
            return await CancelInternalAsync(appointmentId, null);
        }
        
        
        private async Task<bool> CancelInternalAsync(int appointmentId, string? userId)
        {
            var appointmentQuery = appointmentRepository.All()
                .Where(a =>
                    a.Id == appointmentId &&
                    !a.Pet.IsDeleted &&
                    a.StartTime > DateTime.Now &&
                    a.Status != AppointmentStatus.Cancelled &&
                    a.Status != AppointmentStatus.Completed);

            if (userId != null)
            {
                appointmentQuery = appointmentQuery
                    .Where(a => a.Pet.OwnerId == userId);
            }

            Appointment? appointment = await appointmentQuery
                .FirstOrDefaultAsync();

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
