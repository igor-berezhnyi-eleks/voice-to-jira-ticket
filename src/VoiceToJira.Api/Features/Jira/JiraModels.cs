namespace VoiceToJira.Api.Features.Jira;

// Either username + password (Basic), or an API key / personal access token (Bearer) kept in Password with an empty Username.
public sealed record JiraCredentials(string Username, string Password, bool IsApiKey = false);

public sealed record JiraBoard(int Id, string Name, string? ProjectKey);

public sealed record JiraIssueRef(string Key, string Summary);

public sealed record CreatedIssue(string Key, string Url, string? Warning);

public sealed record LoginRequest(string? Username, string? Password, string? ApiKey = null);

// IssueType is optional: when set (the user picked one), it replaces the configured Bug/Feature mapping.
public sealed record CreateIssueRequest(string? Type, string? Title, string? Description, string? ProjectKey, string? ParentKey, string? IssueType = null, string? Priority = null);

// Suggested is the project's issue type matching the configured mapping, or null when the user has to pick one.
public sealed record IssueTypeChoices(IReadOnlyList<string> Available, string? Suggested);

// A failed Jira call. Errors maps Jira field ids (summary, description, parent, ...) to messages.
public sealed class JiraException(int statusCode, string message, IReadOnlyDictionary<string, string>? errors = null) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public IReadOnlyDictionary<string, string> Errors { get; } = errors ?? new Dictionary<string, string>();
}
