using Insurer.Domain.Entities;

namespace Insurer.Application.Interfaces;

public interface IPolicyRepository : IRepository<Policy>
{
    Task<(IReadOnlyList<Policy> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default);
}

