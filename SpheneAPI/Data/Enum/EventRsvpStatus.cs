namespace Sphene.API.Data.Enum;

/// <summary>
/// RSVP state of a participant row. <see cref="Waitlist"/> is server-assigned only -
/// the hub coerces <see cref="Attending"/> into it at capacity.
/// </summary>
public enum EventRsvpStatus
{
    Attending = 0,
    Interested = 1,
    NotAttending = 2,
    Waitlist = 3,
}
