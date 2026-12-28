namespace Sphene.API.Data.Enum;

/// <summary>Which report family a conversation thread belongs to.</summary>
public enum ReportThreadKind
{
    /// <summary>community_reports row (comment/post/profile/chat reports).</summary>
    Content = 0,
    /// <summary>support_reports row (crash/bug diagnostics packages).</summary>
    Support = 1,
}
