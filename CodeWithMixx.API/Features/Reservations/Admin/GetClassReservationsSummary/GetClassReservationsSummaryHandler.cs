using CodeWithMixx.API.Common.Interfaces;
using CodeWithMixx.API.Common.Results;
using CodeWithMixx.API.Domain.Entities.Reservations;
using CodeWithMixx.API.Features.Reservations.Common;
using CodeWithMixx.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeWithMixx.API.Features.Reservations.Admin.GetClassReservationsSummary;

public class GetClassReservationsSummaryHandler(AppDbContext context, IUserClock userClock)
    : IHandler<GetClassReservationsSummaryRequest, Result<GetClassReservationsSummaryResponse>>
{

    public async Task<Result<GetClassReservationsSummaryResponse>> HandleAsync(
        GetClassReservationsSummaryRequest request,
        CancellationToken ct = default)
    {
        var subjectIds = request.SubjectIds;

        var reservationsQuery = context.Reservations
            .Where(r => r.ReservationType == ReservationType.Class);

        if (request.ShowOnlyDeletedReservations)
            reservationsQuery = reservationsQuery
                .IgnoreQueryFilters()
                .Where(r => r.IsDeleted);

        if (request.ShowOnlyDeletedStudents)
            reservationsQuery = reservationsQuery
                .IgnoreQueryFilters()
                .Where(r => r.Student.IsDeleted);

        if (subjectIds.Length > 0)
            reservationsQuery = reservationsQuery.Where(r => r.Classes.Any(c => subjectIds.AsEnumerable().Contains(c.SubjectId)));

        var invalidStatusFilters = ReservationStatusFilterResolver.GetInvalidFilters(request.ReservationStatuses);

        var reservationStatuses = request.ReservationStatuses
            .Except(invalidStatusFilters)
            .Select(f => f switch
            {
                ReservationStatusFilter.Confirmed => ReservationStatus.Confirmed,
                ReservationStatusFilter.Completed => ReservationStatus.Completed,
                ReservationStatusFilter.Cancelled => ReservationStatus.Cancelled,
                _ => (ReservationStatus?)null
            })
            .Where(s => s.HasValue)
            .Select(s => s!.Value)
            .ToList();

        if (reservationStatuses.Count > 0)
            reservationsQuery = reservationsQuery.Where(r => reservationStatuses.Contains(r.ReservationStatus));

        if (request.PaymentStatuses.Length > 0)
            reservationsQuery = reservationsQuery.Where(r => Enumerable.Contains(request.PaymentStatuses, r.PaymentStatus));

        reservationsQuery = request.SortBy switch
        {
            ClassReservationSortBy.CreatedAtDescending => reservationsQuery.OrderByDescending(r => r.CreatedAt),
            ClassReservationSortBy.CreatedAtAscending => reservationsQuery.OrderBy(r => r.CreatedAt),
            ClassReservationSortBy.StartDateDescending => reservationsQuery.OrderByDescending(r => r.Classes.Min(c => c.StartsAt)),
            ClassReservationSortBy.StartDateAscending => reservationsQuery.OrderBy(r => r.Classes.Min(c => c.StartsAt)),
            _ => reservationsQuery.OrderBy(r => r.Classes.Min(c => c.StartsAt))
        };

        var projectedQuery = reservationsQuery.Select(r => new GetClassReservationsSummaryResponse.ClassReservation
        {
            Id = r.Id,
            StudentId = r.StudentId,
            StudentFullName = r.Student.User.FirstName + " " + r.Student.User.LastName,
            ReservationStatus = r.ReservationStatus,
            PaymentStatus = r.PaymentStatus,
            TotalPrice = r.TotalPrice,
            PaidAmount = r.PaidAmount,
            ReservedAt = r.ReservedAt,
            CreatedAt = r.CreatedAt,
            DeletedAt = r.DeletedAt,
            DiscountRate = r.DiscountRate,
            Description = r.Description,
            IsHardDeletable = !r.RequiresHistoryRetention(userClock.Today),
            Bonus = r.Bonus,
            StartsAt = r.Classes.Min(c => c.StartsAt),
            EndsAt = r.Classes.Max(c => c.EndsAt),
            Classes = r.Classes
                .OrderBy(c => c.StartsAt)
                .Select(c => new ClassItem
                {
                    Id = c.Id,
                    Name = c.Name,
                    SubjectId = c.SubjectId,
                    SubjectName = c.Subject.Name,
                    Price = c.Price,
                    StartsAt = c.StartsAt,
                    EndsAt = c.EndsAt,
                    ReservedAt = c.ReservedAt
                })
                .ToList()
        });

        var pagedResult = await PagedResult<GetClassReservationsSummaryResponse.ClassReservation>.CreateAsync(
            projectedQuery, request.PageNumber, request.PageSize, ct);
        
        var statusCounts = await context.Classes
            .GroupBy(c => c.Reservation.ReservationStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var heldClassesCount = statusCounts.FirstOrDefault(s => s.Status == ReservationStatus.Completed)?.Count ?? 0;
        var scheduledClassesCount = statusCounts.FirstOrDefault(s => s.Status == ReservationStatus.Confirmed)?.Count ?? 0;
        var cancelledClassesCount = statusCounts.FirstOrDefault(s => s.Status == ReservationStatus.Cancelled)?.Count ?? 0;
        var totalClassesCount = statusCounts.Sum(s => s.Count);

        var nextClassQuery = context.Classes
            .Where(c => c.Reservation.ReservationStatus == ReservationStatus.Confirmed && c.StartsAt >= DateTime.UtcNow);

        var nextClass = await nextClassQuery
            .OrderBy(c => c.StartsAt)
            .Select(c => new GetClassReservationsSummaryResponse.NextClass
            {
                ReservationId = c.ReservationId,
                ClassName = c.Name,
                StudentFullName = c.Reservation.Student.User.FirstName + " " + c.Reservation.Student.User.LastName,
                StartsAt = c.StartsAt,
                University = c.Reservation.Student.University,
                SubjectName = c.Subject.Name
            })
            .FirstOrDefaultAsync(ct);

        var response = new GetClassReservationsSummaryResponse
        {
            Reservations = pagedResult,
            TotalClassesCount = totalClassesCount,
            HeldClassesCount = heldClassesCount,
            ScheduledClassesCount = scheduledClassesCount,
            CancelledClassesCount = cancelledClassesCount,
            NextClassItem = nextClass
        };

        return Result<GetClassReservationsSummaryResponse>.Success(response);
    }
}
