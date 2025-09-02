using Insurer.Application.Interfaces;
using Insurer.Domain.Entities;
using Insurer.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Insurer.Infrastructure.Repositories;

public class PolicyRepository : EfRepository<Policy>, IPolicyRepository
{
    private readonly InsurerDbContext _ctx;

    public PolicyRepository(InsurerDbContext context) : base(context)
    {
        _ctx = context;
    }

    public async Task<(IReadOnlyList<Policy> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _ctx.Policies.AsNoTracking().OrderBy(p => p.Id);
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }
}

