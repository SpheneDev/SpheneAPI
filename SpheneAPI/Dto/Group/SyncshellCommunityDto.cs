using Sphene.API.Data;
using Sphene.API.Data.Enum;
using MessagePack;

namespace Sphene.API.Dto.Group;

[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityLinkDto(
    string Label,
    string Url,
    string? Icon
);

/// <summary>Aggregate read model for a community page: identity, static blocks and typed content feeds in one call.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityDto(
    SyncshellProfileDto Profile,
    string? RulesText,
    List<SyncshellCommunityLinkDto>? Links,
    List<SyncshellCommunitySection>? VisibleSections,
    bool IsListedPublicly,
    List<SyncshellEventDto>? Events,
    List<SyncshellNewsPostDto>? News,
    List<SyncshellGalleryImageDto>? Gallery,
    List<SyncshellGalleryAlbumDto>? Albums,
    List<SyncshellStaffRoleDto>? StaffRoles,
    List<SyncshellStaffAssignmentDto>? StaffAssignments,
    List<string>? OverviewWidgets = null,
    /// <summary>Shell display alias - fills the name slot for viewers who have
    /// no <c>GroupFullInfoDto</c> (non-members, area-bound previews).</summary>
    string? GroupAlias = null,
    /// <summary>Effective join policy for the preview join CTA (<c>InvitesEnabled=false</c> resolved to <c>Closed</c>). Null on old servers.</summary>
    SyncshellJoinPolicy? EffectiveJoinPolicy = null,
    /// <summary>Published permanent destination - only when the viewer may see it, or for staff (draft included). Null otherwise.</summary>
    EventDestinationDto? CommunityDestination = null,
    /// <summary>Whether a community destination is currently published -
    /// honest for every viewer; only staff see the unpublished draft.</summary>
    bool CommunityDestinationPublished = false,
    /// <summary>Authoritative member count; -1 on old servers where clients fall back to local estimates.</summary>
    int MemberCount = -1,
    /// <summary>Identity rows for every referenced uid (staff, authors, organizers) - names, never raw uids.</summary>
    List<UserData>? MemberIdentities = null,
    /// <summary>Caller bookmarked the shell - the community page renders a
    /// Follow/Unfollow affordance off this flag.</summary>
    bool CallerFavorited = false,
    /// <summary>Area-bound shell: join CTAs must read "in area only" - viewing
    /// stays open to everyone.</summary>
    bool IsAreaBound = false,
    /// <summary>
    /// Members currently inside the bound area as identity rows (name/avatar only). Populated for members/staff/followers;
    /// null on anonymous previews and non-bound shells.
    /// </summary>
    List<UserData>? PresentMembers = null,
    /// <summary>How many users bookmarked this shell - rides with the
    /// shell's public stats (member count is already public).</summary>
    int FollowerCount = 0
);

/// <summary>
/// Writes the static community parts (identity, rules, links, visibility, listing).
/// Feed content is managed through the dedicated event/news/gallery CRUD calls.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityUpdateDto(
    GroupData Group,
    string? Tagline,
    string? Description,
    string? BannerImageBase64,
    string? BannerFileName,
    string? BannerContentType,
    long? BannerSize,
    string? AvatarImageBase64,
    string? AvatarFileName,
    string? AvatarContentType,
    long? AvatarSize,
    string? AccentColor,
    List<SyncshellProfileSectionDto>? Sections,
    string? RulesText,
    List<SyncshellCommunityLinkDto>? Links,
    List<SyncshellCommunitySection>? VisibleSections,
    bool IsListedPublicly,
    bool IsEnabled,
    bool ShowOnJoin,
    bool ShowOnAreaBoundJoin,
    List<string>? OverviewWidgets = null,
    /// <summary>Hash-based media writes - take precedence over the base64 fields.</summary>
    string? BannerMediaHash = null,
    string? AvatarMediaHash = null,
    /// <summary>Explicit "no banner/avatar" intent - a plain null hash cannot be told from a client that does not model the field.</summary>
    bool ClearBanner = false,
    bool ClearAvatar = false
) : GroupDto(Group);

/// <summary>
/// Dedicated write for the permanent community location. <paramref name="Destination"/>: null = keep,
/// <c>Kind.None</c> = clear+unpublish, valid HousingAddress = replace. Public locations rejected.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityDestinationUpdateDto(
    GroupData Group,
    EventDestinationDto? Destination,
    bool Publish
) : GroupDto(Group);

/// <summary>Shared delete contract for community feed items (events, news, gallery).</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityItemDeleteDto(
    GroupData Group,
    long Id
) : GroupDto(Group);
