namespace Sphene.API.Data.Enum;

/// <summary>Content action an administrator applies from a report's detail view.</summary>
public enum AdminReportAction
{
    /// <summary>Hide a comment (ModeratorHidden, restorable).</summary>
    HideComment = 0,
    /// <summary>Remove a comment (terminal - body is never served again).</summary>
    RemoveComment = 1,
    /// <summary>Restore a hidden comment to Visible.</summary>
    RestoreComment = 2,
    /// <summary>Pull a news/event/blog post down - ContentPublishStatus.Archived.</summary>
    ArchiveContent = 3,
    /// <summary>Flag a profile - hidden from everyone but moderators/admins.</summary>
    FlagProfile = 4,
    /// <summary>Clear a profile flag.</summary>
    UnflagProfile = 5,
}
