namespace Sphene.API.Data.Enum;

/// <summary>
/// Optional structured travel destination on an event (or occurrence exception).
/// On overrides <see cref="None"/> is the explicit "no destination for this date";
/// a missing override inherits the series.
/// </summary>
public enum EventDestinationKind
{
    /// <summary>No structured destination (the free-text Location may still exist).</summary>
    None = 0,
    /// <summary>A residential housing address: world + district + ward + plot or apartment.</summary>
    HousingAddress = 1,
    /// <summary>A public, non-housing location - display-first; travel support is limited.</summary>
    PublicLocation = 2,
}
