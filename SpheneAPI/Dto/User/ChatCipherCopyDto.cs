using MessagePack;

namespace Sphene.API.Dto.User;

/// <summary>
/// One device-addressed copy of a sealed message (HPKE v1: version || enc || ct||tag). Opaque to the server;
/// metadata stays visible for routing. SealerPublicKey is pinned to the key published at accept time.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ChatCipherCopyDto
{
    /// <summary>Conversation participant this copy decrypts for (sender or recipient).</summary>
    public string ForUid { get; set; } = string.Empty;

    /// <summary>Device of ForUid this copy is addressed to.</summary>
    public string ForDeviceId { get; set; } = string.Empty;

    /// <summary>Installation that produced the seal (author or migrator).</summary>
    public string SealerUid { get; set; } = string.Empty;
    public string SealerDeviceId { get; set; } = string.Empty;

    /// <summary>Uncompressed P-256 public key the recipient authenticates against.</summary>
    public byte[] SealerPublicKey { get; set; } = [];
    public byte[] Blob { get; set; } = [];
}
