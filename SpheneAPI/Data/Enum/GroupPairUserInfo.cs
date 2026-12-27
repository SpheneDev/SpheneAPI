namespace Sphene.API.Data.Enum;

[Flags]
public enum GroupPairUserInfo
{
    None = 0x0,
    IsModerator = 0x2,
    IsPinned = 0x4,
    /// <summary>Holds at least one staff-role assignment in this shell - independent of moderator/pinned flags and area presence.</summary>
    IsStaff = 0x8
}
