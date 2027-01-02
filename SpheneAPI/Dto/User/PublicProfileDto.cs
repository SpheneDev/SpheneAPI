using MessagePack;

namespace Sphene.API.Dto.User;

/// <summary>
/// The public Community-Hub profile view - narrower than <see cref="UserProfileDto"/>: identity, avatar, banner, bio,
/// tags, public Chronicles; status/links/gallery only at Everyone tier. Audience masks, NSFW and moderation pre-applied;
/// null = unavailable.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record PublicProfileDto(
    Data.UserData User,
    bool IsNsfw,
    string? ProfilePictureBase64,
    string? BannerImageBase64,
    string? Description,
    string? Tags,
    bool Following,
    List<UserProfileBlogPostDto> Chronicles,
    string? StatusMessage = null,
    List<UserProfileLinkDto>? Links = null,
    List<UserProfileGalleryImageDto>? Gallery = null,
    List<UserProfileGalleryAlbumDto>? Albums = null,
    /// <summary>Public-profile follow edges pointing at this user; null on old servers.</summary>
    int? FollowerCount = null,
    /// <summary>Public profiles this user follows; null on old servers.</summary>
    int? FollowingCount = null);

/// <summary>Immediate, unilateral follow/unfollow of a public profile.
/// <paramref name="Follow"/> = desired edge state; the call is idempotent.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record UserProfileFollowDto(Data.UserData User, bool Follow);
