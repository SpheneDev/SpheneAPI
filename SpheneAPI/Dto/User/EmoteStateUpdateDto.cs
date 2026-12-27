using MessagePack;
using Sphene.API.Data;

namespace Sphene.API.Dto.User;

/// <summary>Live emote/pose snapshot relayed to visible paired users without persistence; receivers reconcile native state against it.</summary>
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
