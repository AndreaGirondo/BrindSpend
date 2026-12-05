namespace BlindSpend.Application.Assistant;

// The call could not be answered (unknown category, bad period...). The message holds no user data.
public sealed record FunctionError(string Message) : BudgetResult;
