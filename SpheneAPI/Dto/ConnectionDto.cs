using Sphene.API.Data;
using MessagePack;

namespace Sphene.API.Dto;

[MessagePackObject(keyAsPropertyName: true)]
public record ConnectionDto(UserData User)
{
    public Version CurrentClientVersion { get; set; } = new(0, 0, 0);
    public int ServerVersion { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsModerator { get; set; }
    public bool IsSupporter { get; set; }

    /// <summary>Server-stamped start of the one-time 24h supporter trial -
    /// non-null once used; the client derives active/expired from it.</summary>
    public DateTime? SupporterTrialStartUtc { get; set; }

    public bool RequiresAliasSetup { get; set; }
    public DateTime? AliasChangeAvailableAt { get; set; }
    public ServerInfo ServerInfo { get; set; } = new();
    public DefaultPermissionsDto DefaultPreferredPermissions { get; set; } = new();
}

[MessagePackObject(keyAsPropertyName: true)]
public record ServerInfo
{
    public string ShardName { get; set; } = string.Empty;
    public int MaxGroupUserCount { get; set; }
    public int MaxGroupsCreatedByUser { get; set; }
    public int MaxGroupsJoinedByUser { get; set; }
    public Uri FileServerAddress { get; set; } = new Uri("http://nonemptyuri");
    public Uri? FileServerFallbackAddress { get; set; } = null;
    public int MaxCharaData { get; set; }
    public int MaxCharaDataVanity { get; set; }
    public bool SupporterFeaturesEnabled { get; set; }

    /// <summary>GIF feature availability: server GIF service on AND (public release on OR gif_beta_enabled). Stamped per connection.</summary>
    public bool GifEnabled { get; set; }

    /// <summary>
    /// Optional operator-published GIF-provider API key (empty = unavailable);
    /// only shipped to <see cref="GifEnabled"/> clients, payload names the provider.
    /// </summary>
    public string GifApiKey { get; set; } = string.Empty;

    /// <summary>Operator-assumed hourly request budget for the GIF key; client diagnostics estimate only (0 = none shown).</summary>
    public int GifTestKeyLimit { get; set; }

    /// <summary>Public profiles/follow capability flag. Additive - older servers report false and clients gate the UI.</summary>
    public bool PublicProfilesEnabled { get; set; }

    /// <summary>Support-report capability flag. Additive - older servers report false and clients must not invoke them.</summary>
    public bool SupportReportsEnabled { get; set; }
}
