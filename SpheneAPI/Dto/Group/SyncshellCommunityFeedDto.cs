using MessagePack;

namespace Sphene.API.Dto.Group;

/// <summary>Kind of activity a feed entry represents.</summary>
public enum SyncshellFeedItemKind
{
    News = 0,
    Event = 1,
    Photo = 2,
    /// <summary>Published blog post by a mutual pair or shell co-member (v39).</summary>
    Blog = 3,
    /// <summary>Comment on content the caller authored (v39).</summary>
    Comment = 4,
    /// <summary>Reaction on content the caller authored (v39).</summary>
    Reaction = 5,
    /// <summary>First RSVP or waitlist promotion on an event the caller authored (v39).</summary>
    Rsvp = 6,
}

/// <summary>
/// One aggregated feed entry: newest news, upcoming events and recent photos across the caller's shells -
/// enough to render a row and deep-link.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityFeedItemDto(
    string GroupGID,
    string? GroupAlias,
    string? AccentColor,
    SyncshellFeedItemKind Kind,
    long Id,
    string Title,
    string? Snippet,
    DateTime TimestampUtc,
    string? ThumbnailBase64 = null,
    /// <summary>Community tab the item deep-links into; null for non-shell items (blog).</summary>
    SyncshellCommunitySection? Section = null,
    /// <summary>Drill-in target inside <see cref="Section"/> (event/news/photo id).</summary>
    long? ItemId = null,
    /// <summary>Actor that produced the activity - commenter, reactor, RSVP holder,
    /// blog author. Null for self-authored content rows.</summary>
    string? ActorUid = null,
    /// <summary>Resolved display name of <see cref="ActorUid"/> (alias-or-UID) -
    /// saves the client a lookup per row.</summary>
    string? ActorDisplayName = null,
    /// <summary>
    /// Hash-addressed thumbnail (events: PreviewMediaHash to ImageMediaHash); resolved via the community media cache,
    /// <see cref="ThumbnailBase64"/> is the inline fallback.
    /// </summary>
    string? ThumbnailMediaHash = null,
    /// <summary>Inner target inside <see cref="ItemId"/> - the comment id for comment-level activity, for deep-linking into the thread.</summary>
    long? SubItemId = null,
    /// <summary>Host-thread owner for chronicle activity (differs from <see cref="ActorUid"/>) - clients route clicks to the discussion's home.</summary>
    string? TargetOwnerUid = null,
    /// <summary>
    /// Server-internal ordering discriminator, unique per row -
    /// keeps identical sort tuples deterministic across page boundaries. Clients may ignore it.
    /// </summary>
    string? FeedRowKey = null,
    /// <summary>Content owner's NSFW flag - lets viewers honoring <c>ProfilesAllowNsfw</c> redact without a profile lookup.</summary>
    bool OwnerIsNsfw = false,
    /// <summary>When the item entered the feed (vs <see cref="TimestampUtc"/> = event start for event rows); null on other kinds and old servers.</summary>
    DateTime? ActivityUtc = null,
    /// <summary>Visible comment count on the row's own content; null on activity/photo rows and old servers.</summary>
    int? CommentCount = null,
    /// <summary>Reactions on the row's own content (News/Event/Blog grouped
    /// count). Null on activity rows, photo rows and older servers.</summary>
    int? ReactionCount = null,
    /// <summary>
    /// Unique non-owner viewers - blogs only (<see cref="ViewCount"/> is the denormalized post column).
    /// Null on every other kind and on rows from older servers.
    /// </summary>
    int? ViewCount = null,
    /// <summary>Full-resolution media hash when it differs from <see cref="ThumbnailMediaHash"/>; null otherwise and on old servers.</summary>
    string? FullMediaHash = null,
    /// <summary>Caller holds a Like on this row - drives the engagement-strip heart and toggle direction.</summary>
    bool LikedByMe = false,
    /// <summary>Thumbs-up count only - the strip's like count. Null on old servers; fall back to <see cref="ReactionCount"/>.</summary>
    int? LikeCount = null,
    /// <summary>
    /// Per-emoji reaction counts EXCLUDING thumbs-up variants, ordered by count descending.
    /// Drives the emoji chips in feed rows; null on rows from older servers.
    /// </summary>
    List<FeedReactionEmojiDto>? ReactionEmojis = null);

/// <summary>One emoji's reaction count on a feed row's own content.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record FeedReactionEmojiDto(
    string Emoji,
    int Count,
    /// <summary>The caller holds this reaction - feed chips render active
    /// and toggle off on click. False on rows from older servers.</summary>
    bool ByMe = false);

/// <summary>Aggregated activity feed for the caller's syncshells.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityFeedDto(
    List<SyncshellCommunityFeedItemDto> Items);

/// <summary>Keyset page request: <see cref="Cursor"/> = previous page's token (null = first), <see cref="Take"/> clamps server-side.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record FeedPageRequestDto(
    string? Cursor = null,
    int Take = 30);

/// <summary>
/// One feed page plus continuation cursor (null at end);
/// the cursor encodes the exact sort tuple so boundaries never drop or duplicate rows.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellCommunityFeedPageDto(
    List<SyncshellCommunityFeedItemDto> Items,
    string? NextCursor);
