using Sphene.API.Data;
using Sphene.API.Data.Enum;
using MessagePack;

namespace Sphene.API.Dto.Group;

/// <summary>Reporter-side report creation.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ReportCreateDto(
    ReportTargetKind TargetKind,
    long TargetId,
    ReportReason Reason,
    string? OwnerUid = null,
    string? Details = null,
    GroupData? Group = null,
    /// <summary>Uid-keyed targets (Profile: the reported user; ChatMessage: the sender).</summary>
    string? TargetUid = null,
    /// <summary>ChatMessage reports - the reported chat_messages row id.</summary>
    Guid? TargetMessageId = null,
    /// <summary>Optional reporter-attached evidence (WebP/PNG, base64) - a second,
    /// manually chosen image next to the automatic capture.</summary>
    string? EvidenceImageBase64 = null,
    /// <summary>MIME type of <see cref="EvidenceImageBase64"/> (image/webp, image/png, image/jpeg).</summary>
    string? EvidenceContentType = null,
    /// <summary>Automatic screenshot of the reported region taken at click time -
    /// the visual source of truth. Locked once captured; absent only when the
    /// capture itself failed.</summary>
    string? CaptureImageBase64 = null,
    /// <summary>MIME type of <see cref="CaptureImageBase64"/>.</summary>
    string? CaptureContentType = null,
    /// <summary>Structured snapshot of the reported content (JSON, client-built):
    /// comment body, post title/body, profile bio or the decrypted chat message -
    /// the in-content source of truth alongside the capture.</summary>
    string? ContentSnapshotJson = null
);

/// <summary>One open/resolved report as shown in a resolver queue.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record CommunityReportDto(
    long Id,
    ReportTargetKind TargetKind,
    long TargetId,
    string? GroupGID,
    UserData? Reporter,
    ReportReason Reason,
    string? Details,
    ReportState State,
    UserData? ResolvedBy,
    DateTime? ResolvedAt,
    string? ResolutionNote,
    DateTime CreatedAt,
    /// <summary>Snippet of the reported content - resolver-only.</summary>
    string? TargetSnippet = null,
    /// <summary>Uid-keyed target (Profile/ChatMessage reports).</summary>
    string? TargetUid = null,
    /// <summary>ChatMessage reports - the reported message row id.</summary>
    Guid? TargetMessageId = null,
    /// <summary>Reported party - content owner/author uid when the server could resolve it.</summary>
    string? OwnerUid = null,
    /// <summary>Comment reports - the thread host kind the comment hangs under (News/Event/Blog).</summary>
    ReportTargetKind? ParentKind = null,
    /// <summary>Comment reports - the thread host id; jump targets combine it with FocusCommentId.</summary>
    long? ParentId = null,
    /// <summary>True when the row holds the automatic region capture -
    /// bytes are fetched separately, never embedded in queue payloads.</summary>
    bool HasCapture = false,
    /// <summary>True when the row holds a reporter-attached evidence image -
    /// bytes are fetched separately, never in queue payloads.</summary>
    bool HasEvidence = false,
    /// <summary>Structured snapshot of the reported content (JSON) - shown to
    /// resolvers and the reporter; never re-queried.</summary>
    string? ContentSnapshotJson = null
);

/// <summary>Resolver decision - Resolve=true (action taken) or false (dismiss).</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ReportDecisionDto(
    long ReportId,
    bool Resolve,
    string? Note = null,
    GroupData? Group = null
);

/// <summary>Community-scoped moderation queue (group reports).</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ModerationQueueDto(
    GroupData Group,
    List<CommunityReportDto> Items
) : GroupDto(Group);

/// <summary>Platform-scoped queue - blog reports (User.IsModerator only).</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record PlatformReportQueueDto(
    List<CommunityReportDto> Items
);

/// <summary>Admin queue query - scope/state/kind filters plus paging. State null = open only.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record AdminContentReportsRequestDto(
    AdminReportScope Scope = AdminReportScope.All,
    ReportState? State = null,
    ReportTargetKind? TargetKind = null,
    int Skip = 0,
    int Take = 50
);

/// <summary>Admin queue page - items plus live open-counts for the tab badges.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record AdminContentReportPageDto(
    List<CommunityReportDto> Items,
    int OpenCommunityCount,
    int OpenPlatformCount
);

/// <summary>Evidence payload for one report - fetched on demand, never part of queue rows.
/// Carries the automatic capture, the manual attachment and the content snapshot.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ContentReportEvidenceDto(
    long ReportId,
    string? CaptureContentType,
    string? CaptureBase64,
    string? ContentType,
    string? ImageBase64,
    string? ContentSnapshotJson
);

/// <summary>Unified row in the reporter's own "My Reports" inbox - merges
/// community_reports and support_reports into one sorted ticket list.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record MyReportItemDto(
    ReportThreadKind Kind,
    long Id,
    /// <summary>Support reports only - the public reference code.</summary>
    string? ReferenceCode,
    /// <summary>Content reports only - what was reported.</summary>
    ReportTargetKind? TargetKind,
    /// <summary>Display title ("Chronicle · X", "Support report SR-...").</summary>
    string Title,
    string? Snippet,
    /// <summary>ReportState int for Content, SupportReportStatus int for Support.</summary>
    int State,
    DateTime CreatedAt,
    DateTime? ClosedAt,
    bool HasCapture,
    bool HasEvidence,
    bool HasSnapshot,
    int MessageCount,
    DateTime? LastMessageAt,
    /// <summary>True when the newest thread entry came from staff.</summary>
    bool LastMessageIsStaff
);

[MessagePackObject(keyAsPropertyName: true)]
public record MyReportPageDto(
    List<MyReportItemDto> Items,
    int Total
);

/// <summary>One entry in a report's conversation - authored by the reporter or staff.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ReportThreadMessageDto(
    long Id,
    ReportThreadKind Kind,
    long ReportId,
    string AuthorUid,
    /// <summary>True when the author acted as staff (admin) on this entry.</summary>
    bool IsStaff,
    string Body,
    DateTime CreatedAtUtc
);

/// <summary>Reporter- or admin-side reply to a report thread.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ReportMessagePostDto(
    ReportThreadKind Kind,
    long ReportId,
    string Body
);

/// <summary>Admin content action bound to a report (hide/remove/restore/archive/flag).</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record AdminReportActionDto(
    long ReportId,
    AdminReportAction Action,
    string? Note = null
);
