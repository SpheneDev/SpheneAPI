using MessagePack;

namespace Sphene.API.Dto.Announcement;

/// <summary>
/// One published announcement. <see cref="Body"/> is CommonMark-subset markdown;
/// the hero image travels via <see cref="BannerImageUrl"/>, never inline.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record AnnouncementDto(long Id, string Title, string Summary, string Body,
    string Category, string? BannerImageUrl, string? LinkUrl,
    string AuthorDisplay, DateTime PublishedAt, bool IsPinned, bool IsDraft);
