using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace EventRegistration.Events;

public interface IEventRepository : IRepository<Event, Guid>
{
    Task<List<Event>> GetListAsync(
        Guid? currentUserId,
        string? filter = null,
        bool? isActive = null,
        bool? isOnline = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        string? sorting = null,
        CancellationToken cancellationToken = default);

    Task<long> GetCountAsync(
        Guid? currentUserId,
        string? filter = null,
        bool? isActive = null,
        bool? isOnline = null,
        CancellationToken cancellationToken = default);
}
