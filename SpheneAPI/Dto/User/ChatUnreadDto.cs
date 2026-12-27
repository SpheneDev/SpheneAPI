using MessagePack;
using Sphene.API.Data;

namespace Sphene.API.Dto.User;

/// <summary>Unread counts per conversation keyed by the other participant; server read state (<c>ReadAt</c>) is authoritative.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record ChatUnreadDto(UserData User, int Count);
