namespace Sphene.API.Data.Enum;

/// <summary>
/// Who may read an event. <see cref="Members"/> restricts to shell members;
/// <see cref="Public"/> also lists it on the public community page. RSVP stays member-only.
/// </summary>
public enum EventVisibility
{
    Members = 0,
    Public = 1,
}
