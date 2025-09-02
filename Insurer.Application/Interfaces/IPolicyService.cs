using Insurer.Application.Common;
using Insurer.Application.DTOs;

namespace Insurer.Application.Interfaces;

public interface IPolicyService
{
    Task<PagedResult<PolicyListItemDto>> GetPoliciesAsync(int pageNumber, int pageSize, CancellationToken ct = default);
    Task<PolicyDetailDto?> GetPolicyAsync(int id, CancellationToken ct = default);
    Task<int> CreatePolicyAsync(PolicyCreateDto dto, CancellationToken ct = default);
    Task<bool> UpdatePolicyAsync(int id, PolicyUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeletePolicyAsync(int id, CancellationToken ct = default);
}

