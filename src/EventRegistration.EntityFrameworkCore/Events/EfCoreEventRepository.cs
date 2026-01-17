using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using EventRegistration.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace EventRegistration.Events;

public class EfCoreEventRepository : EfCoreRepository<EventRegistrationDbContext, Event, Guid>, IEventRepository
{
    public EfCoreEventRepository(IDbContextProvider<EventRegistrationDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<Event>> GetListAsync(
        Guid? currentUserId,
        string? filter = null,
        bool? isActive = null,
        bool? isOnline = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        string? sorting = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetFilteredQueryAsync(currentUserId, filter, isActive, isOnline);

        return await query
            .OrderBy(sorting.IsNullOrWhiteSpace() ? "StartDate desc" : sorting)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountAsync(
        Guid? currentUserId,
        string? filter = null,
        bool? isActive = null,
        bool? isOnline = null,
        CancellationToken cancellationToken = default)
    {
        var query = await GetFilteredQueryAsync(currentUserId, filter, isActive, isOnline);
        return await query.LongCountAsync(GetCancellationToken(cancellationToken));
    }

    private async Task<IQueryable<Event>> GetFilteredQueryAsync(
        Guid? currentUserId,
        string? filter,
        bool? isActive,
        bool? isOnline)
    {
        var dbSet = await GetDbSetAsync();

        return dbSet
            .WhereIf(!filter.IsNullOrWhiteSpace(),
                e => e.NameEn.Contains(filter!) || e.NameAr.Contains(filter!))
            .WhereIf(isActive.HasValue, e => e.IsActive == isActive!.Value)
            .WhereIf(isOnline.HasValue, e => e.IsOnline == isOnline!.Value)
            .Where(e => e.IsActive || (currentUserId.HasValue && e.OrganizerId == currentUserId.Value));
    }
}
