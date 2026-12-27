namespace Sphene.API.Data.Enum;

/// <summary>
/// Who may see a gallery image or album. Staff and uploaders always see everything/their own;
/// <see cref="SelectedMembers"/> adds the DTO's AllowedUids.
/// </summary>
public enum SyncshellGalleryAudience
{
    Everyone = 0,
    StaffOnly = 1,
    SelectedMembers = 2,
}
