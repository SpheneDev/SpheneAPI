namespace Sphene.API.Data.Enum;

/// <summary>Category of a durable notification; <see cref="System"/> is for service notices. Values are stable - never reorder.</summary>
public enum UserNotificationKind
{
    System = 0,
    MembershipApplicationReceived = 1,
    MembershipApplicationAccepted = 2,
    MembershipApplicationRejected = 3,
    MembershipApplicationWithdrawn = 4,
    CommentAdded = 5,
    CommentReply = 6,
    Mention = 7,
    EventInvitation = 8,
    EventReminder = 9,
    EventChanged = 10,
    Reaction = 11,
    CommunityNewsPublished = 12,
    /// <summary>Staff-only: a member submission is waiting in the review queue.</summary>
    ContentPendingReview = 13,
    /// <summary>Author: a queued submission was rejected (see ReviewNote).</summary>
    ContentRejected = 14,
    /// <summary>Attendee/interested user: the event was cancelled.</summary>
    EventCancelled = 15,
    /// <summary>Waitlisted user: a seat opened and they were promoted to Attending.</summary>
    EventWaitlistPromoted = 16,
    /// <summary>Comment author: a moderator hid/restored/removed their comment.</summary>
    CommentModerated = 17,
    /// <summary>Reporter: their content report was resolved or dismissed.</summary>
    ReportOutcome = 18,
    /// <summary>Author: published content was taken down by an administrator.</summary>
    ContentTakenDown = 19,
    /// <summary>Reporter: staff replied on their report's conversation thread.</summary>
    ReportThreadReply = 20,
}
