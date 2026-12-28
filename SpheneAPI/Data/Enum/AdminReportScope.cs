namespace Sphene.API.Data.Enum;

/// <summary>Admin content-report queue filter - which scope a query slices.</summary>
public enum AdminReportScope
{
    All = 0,
    /// <summary>Reports tied to a syncshell (GroupGID set).</summary>
    Community = 1,
    /// <summary>Reports with no group - blogs, profiles, chat messages.</summary>
    Platform = 2,
}
