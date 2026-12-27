using MessagePack;

namespace Sphene.API.Dto.Announcement;

/// <summary>
/// Announcement write contract: <see cref="Id"/> = 0 creates, otherwise updates.
/// Drafts surface nowhere and push nothing until first published.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record AnnouncementUpsertDto(long Id, string Title, string Summary, string Body,
    string Category, string? BannerImageUrl, string? LinkUrl,
    bool IsPinned, bool IsDraft);
