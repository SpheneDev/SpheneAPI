namespace Sphene.API.Data.Enum;

/// <summary>Content kind a report targets.</summary>
public enum ReportTargetKind
{
    Comment = 0,
    News = 1,
    Event = 2,
    Blog = 3,
    /// <summary>A user's public profile / identity. The reported uid travels in TargetUid.</summary>
    Profile = 4,
    /// <summary>One private chat message. TargetMessageId carries the row id; the only
    /// evidence is the reporter-attached capture - servers never see plaintext.</summary>
    ChatMessage = 5,
}
