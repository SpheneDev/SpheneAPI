using MessagePack;
using Sphene.API.Data;

namespace Sphene.API.Dto.User;

/// <summary>
/// Live emote/pose state snapshot of a user's own character, read directly from the
/// game client (EmoteController + Character.Mode). Pure relay payload - the server
/// forwards it to visible paired users without persistence. Receivers reconcile
/// their natively replicated state against this ground truth, which makes emote
/// synchronization independent of how the state was produced (vanilla or bypassed).
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record EmoteStateUpdateDto(
    ushort EmoteId,
    byte PoseType,
    byte CPoseState,
    byte Mode,
    byte ModeParam,
    long SenderTicksUtc,
    List<UserData>? Recipients = null,
    UserData? Sender = null);
