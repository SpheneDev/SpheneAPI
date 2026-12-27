namespace Sphene.API.Data.Enum;

/// <summary>
/// Publication state of a gallery image. Staff uploads publish directly;
/// member submissions wait in <see cref="PendingApproval"/> for a moderator.
/// </summary>
public enum SyncshellGalleryImageStatus
{
    Published = 0,
    PendingApproval = 1,
}
