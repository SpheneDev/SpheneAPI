using Sphene.API.Data;
using MessagePack;

namespace Sphene.API.Dto.Group;

/// <summary>Pushed when community content changed. Section null = whole page; ContentId carries the affected row.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record CommunityChangedDto(
    GroupData Group,
    SyncshellCommunitySection? Section,
    long? ContentId,
    /// <summary>Reaction-toggle-only change: counts move, no content. Feeds patch locally, threads reload lazily - no wholesale invalidation.</summary>
    bool ReactionsOnly = false,
    /// <summary>Reaction target kind/id for <see cref="ReactionsOnly"/> pushes; null on comment-level reactions and old servers.</summary>
    int? ReactionTargetKind = null,
    long? ReactionTargetId = null,
    /// <summary>Authoritative staff-role projection, populated for Section=Staff pushes; null otherwise.</summary>
    SyncshellStaffStateDto? StaffState = null
);
