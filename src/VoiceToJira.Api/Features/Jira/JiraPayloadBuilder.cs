using System.Text.Json.Nodes;

namespace VoiceToJira.Api.Features.Jira;

// ParentKey: the Epic (Jira Server "Epic Link" custom field) a Story is created under. LinkToKey: the Story a Bug is linked to after creation.
public sealed record NewIssue(string ProjectKey, string IssueType, string Summary, string Description, string? ParentKey, string? LinkToKey, string? Priority = null);

public static class JiraPayloadBuilder
{
    // The description is Jira wiki markup; the v2 API accepts it as a plain string.
    public static JsonObject BuildIssue(NewIssue issue, string? epicLinkField = null)
    {
        var fields = new JsonObject
        {
            ["project"] = new JsonObject { ["key"] = issue.ProjectKey },
            ["issuetype"] = new JsonObject { ["name"] = issue.IssueType },
            ["summary"] = issue.Summary,
            ["description"] = issue.Description,
        };

        if (issue.Priority is not null)
        {
            fields["priority"] = new JsonObject { ["name"] = issue.Priority };
        }

        if (issue.ParentKey is not null && epicLinkField is not null)
        {
            fields[epicLinkField] = issue.ParentKey;
        }

        return new JsonObject { ["fields"] = fields };
    }

    public static JsonObject BuildLink(string linkType, string newIssueKey, string targetKey) => new()
    {
        ["type"] = new JsonObject { ["name"] = linkType },
        ["outwardIssue"] = new JsonObject { ["key"] = newIssueKey },
        ["inwardIssue"] = new JsonObject { ["key"] = targetKey },
    };
}
