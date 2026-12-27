using MessagePack;

namespace Sphene.API.Dto.User;

/// <summary>The caller's encrypted chat key backup (opaque ciphertext); <see cref="Revision"/> is the server's CAS version counter.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ChatKeyBackupDto(byte[] Blob, long Revision);

/// <summary>CAS backup write result. Success = new <see cref="Revision"/>; conflict = current revision + blob for a merge retry.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ChatKeyBackupResult(bool Success, long Revision, byte[]? Blob);
