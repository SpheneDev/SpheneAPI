namespace Sphene.API.Data.Enum;

/// <summary>
/// Storage/wire state of a chat message body. Plaintext = pre-E2EE history, never protected.
/// SealedMigrated = legacy plaintext re-sealed after the fact - protects stored content,
/// cannot restore historical forward secrecy or sender authenticity.
/// </summary>
public enum ChatMessageKind : byte
{
    Plaintext = 0,
    SealedNative = 1,
    SealedMigrated = 2
}
