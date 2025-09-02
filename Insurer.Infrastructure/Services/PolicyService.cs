using Insurer.Application.Common;
using Insurer.Application.DTOs;
using Insurer.Application.Interfaces;
using Insurer.Domain.Entities;

namespace Insurer.Infrastructure.Services;

public class PolicyService : IPolicyService
{
    private readonly IPolicyRepository _policies;
    private readonly IUnitOfWork _uow;

    public PolicyService(IPolicyRepository policies, IUnitOfWork uow)
    {
        _policies = policies;
        _uow = uow;
    }

    public async Task<int> CreatePolicyAsync(PolicyCreateDto dto, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var entity = new Policy
        {
            Name = dto.Name,
            Description = dto.Description,
            CreationDate = now,
            EffectiveDate = dto.EffectiveDate,
            ExpiryDate = dto.ExpiryDate,
            PolicyType = dto.PolicyType
        };

        await _uow.BeginTransactionAsync(ct);
        try
        {
            await _policies.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return entity.Id;
        }
        catch
        {
            await _uow.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<bool> DeletePolicyAsync(int id, CancellationToken ct = default)
    {
        var entity = await _policies.GetByIdAsync(id, ct);
        if (entity is null) return false;

        await _uow.BeginTransactionAsync(ct);
        try
        {
            _policies.Remove(entity);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return true;
        }
        catch
        {
            await _uow.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<PagedResult<PolicyListItemDto>> GetPoliciesAsync(int pageNumber, int pageSize, CancellationToken ct = default)
    {
        pageNumber = pageNumber <= 0 ? 1 : pageNumber;
        pageSize = pageSize <= 0 ? 10 : pageSize;

        var (items, total) = await _policies.GetPagedAsync(pageNumber, pageSize, ct);

        var mapped = items.Select(p => new PolicyListItemDto(
            p.Id,
            p.Name,
            p.EffectiveDate,
            p.ExpiryDate,
            p.PolicyType
        )).ToList();

        return new PagedResult<PolicyListItemDto>
        {
            Items = mapped,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<PolicyDetailDto?> GetPolicyAsync(int id, CancellationToken ct = default)
    {
        var entity = await _policies.GetByIdAsync(id, ct);
        if (entity is null) return null;

        return new PolicyDetailDto(
            entity.Id,
            entity.Name,
            entity.Description,
            entity.CreationDate,
            entity.EffectiveDate,
            entity.ExpiryDate,
            entity.PolicyType
        );
    }

    public async Task<bool> UpdatePolicyAsync(int id, PolicyUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _policies.GetByIdAsync(id, ct);
        if (entity is null) return false;

        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.EffectiveDate = dto.EffectiveDate;
        entity.ExpiryDate = dto.ExpiryDate;
        entity.PolicyType = dto.PolicyType;

        await _uow.BeginTransactionAsync(ct);
        try
        {
            _policies.Update(entity);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);
            return true;
        }
        catch
        {
            await _uow.RollbackTransactionAsync(ct);
            throw;
        }
    }
}

