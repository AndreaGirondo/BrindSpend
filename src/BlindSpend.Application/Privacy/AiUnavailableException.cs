namespace BlindSpend.Application.Privacy;

// The AI model cannot be reached or is not configured. The message never contains user data.
public class AiUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException);
