namespace Insurer.Application.DTOs;

public record PolicyCreateDto(
    string Name,
    string? Description,
    DateTime EffectiveDate,
    DateTime ExpiryDate,
    Guid PolicyType
);

public record PolicyUpdateDto(
    string Name,
    string? Description,
    DateTime EffectiveDate,
    DateTime ExpiryDate,
    Guid PolicyType
);

public record PolicyListItemDto(
    int Id,
    string Name,
    DateTime EffectiveDate,
    DateTime ExpiryDate,
    Guid PolicyType
);

public record PolicyDetailDto(
    int Id,
    string Name,
    string? Description,
    DateTime CreationDate,
    DateTime EffectiveDate,
    DateTime ExpiryDate,
    Guid PolicyType
);

