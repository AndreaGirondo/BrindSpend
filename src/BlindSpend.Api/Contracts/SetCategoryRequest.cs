namespace BlindSpend.Api.Contracts;

// Body of PUT /api/transactions/{id}/category.
public record SetCategoryRequest(Guid CategoryId);
