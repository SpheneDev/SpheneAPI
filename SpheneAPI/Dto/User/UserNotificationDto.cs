using Sphene.API.Data;
using Sphene.API.Data.Enum;
using MessagePack;

namespace Sphene.API.Dto.User;

/// <summary>One durable inbox row; ContentKind/ContentId is the generic link target the client resolves on open.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record UserNotificationDto(
    long Id,
    UserNotificationKind Kind,
    UserData? Actor,
    string? GroupGID,
    string? ContentKind,
    string? ContentId,
    string Title,
    string? Snippet,
    bool IsRead,
    DateTime CreatedAt,
    /// <summary>Inner target inside <see cref="ContentId"/> - e.g. the comment
    /// id when <see cref="ContentId"/> holds the post it was left on.</summary>
    string? SubContentId = null,
    /// <summary>Uid of the content owner the discussion lives on - for blog
    /// targets the profile whose Chronicles tab hosts the thread.</summary>
    string? TargetUid = null
);
