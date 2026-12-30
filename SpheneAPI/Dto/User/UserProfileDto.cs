using Sphene.API.Data;
using MessagePack;

namespace Sphene.API.Dto.User;

/// <summary>One profile link chip (same shape as the community-page link); <paramref name="Icon"/> = brand preset key, null = custom.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record UserProfileLinkDto(
    string Label,
    string Url,
    string? Icon
);

[MessagePackObject(keyAsPropertyName: true)]
public record UserProfileDto(UserData User, bool Disabled, bool? IsNSFW, string? ProfilePictureBase64, string? Description, string? StatusMessage = null, string? Tags = null, string? BannerImageBase64 = null, string? Theme = null, int? Visibility = null, string? RowImageBase64 = null, List<UserProfileLinkDto>? Links = null, bool? PublicProfile = null, int? Audience = null, int? FollowerCount = null, int? FollowingCount = null) : UserDto(User);
