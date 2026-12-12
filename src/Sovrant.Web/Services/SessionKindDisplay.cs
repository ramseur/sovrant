using Sovrant.Api.Ui;

namespace Sovrant.Web.Services;

/// <summary>Phase 154 — how each kind of conversation looks everywhere it is listed (rail, project Sessions tab, History).</summary>
public static class SessionKindDisplay
{
    /// <summary>The icon for a conversation kind; plain chats get the chat bubble.</summary>
    public static string Icon(string kind) => kind switch
    {
        "agent" => IconNames.Agents,
        "team" or "swarm" => IconNames.Orchestration,
        "workflow" => IconNames.Workflow,
        _ => IconNames.Chat,
    };

    /// <summary>The words for a conversation kind, e.g. "Team run".</summary>
    public static string Label(string kind) => kind switch
    {
        "agent" => "Agent run",
        "team" => "Team run",
        "swarm" => "Swarm run",
        "workflow" => "Workflow run",
        "webhook" => "Webhook",
        _ => "Chat",
    };
}
