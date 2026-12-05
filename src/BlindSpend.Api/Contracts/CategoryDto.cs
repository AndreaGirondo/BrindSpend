namespace BlindSpend.Api.Contracts;

public record CategoryDto(Guid Id, string Name, Guid? ParentId);
