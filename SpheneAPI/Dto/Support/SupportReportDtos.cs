using MessagePack;

namespace Sphene.API.Dto.Support;

public enum SupportReportStatus
{
    New = 0,
    Reviewed = 1,
    Archived = 2,
}

/// <summary>Client-side support report upload. The payload is a gzip-compressed,
/// already privacy-redacted JSON diagnostics package; the server stores it
/// opaque and only validates size, format and integrity metadata.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SupportReportSubmitDto(
    int FormatVersion,
    string Compression,
    byte[] CompressedPayload,
    string PayloadHashSha256,
    int UncompressedSizeBytes,
    DateTime ClientGeneratedAtUtc,
    string ClientVersion,
    string? UserNote);

[MessagePackObject(keyAsPropertyName: true)]
public record SupportReportSubmitResultDto(bool Accepted, string? Error, long? ReportId, string? ReferenceCode);

/// <summary>Admin queue deletion notice · metadata only, never payload or reporter identity.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SupportReportDeletedDto(long Id, string ReferenceCode);

/// <summary>Admin queue row. Reporter identity is deliberately absent - the
/// reference code is the only user-facing correlation handle.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SupportReportSummaryDto(
    long Id,
    string ReferenceCode,
    DateTime SubmittedAtUtc,
    string ClientVersion,
    SupportReportStatus Status,
    int CompressedSizeBytes,
    int UncompressedSizeBytes,
    int FormatVersion,
    bool HasUserNote,
    string? UserNotePreview);

[MessagePackObject(keyAsPropertyName: true)]
public record SupportReportDetailDto(
    long Id,
    string ReferenceCode,
    DateTime SubmittedAtUtc,
    string ClientVersion,
    SupportReportStatus Status,
    int CompressedSizeBytes,
    int UncompressedSizeBytes,
    int FormatVersion,
    string? UserNote,
    string Compression,
    string PayloadHashSha256,
    byte[] CompressedPayload);
