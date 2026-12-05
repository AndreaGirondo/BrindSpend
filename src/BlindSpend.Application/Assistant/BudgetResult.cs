namespace BlindSpend.Application.Assistant;

// Exact result of a budget function. Never reaches the AI as it is:
// PrivacyFilter rounds it and turns it into the payload the model sees.
public abstract record BudgetResult;
