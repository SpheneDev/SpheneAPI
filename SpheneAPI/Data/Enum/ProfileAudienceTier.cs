namespace Sphene.API.Data.Enum;

/// <summary>
/// Per-section audience tier derived from the parallel bitmasks at <see cref="ProfileVisibility"/> positions:
/// ProfileVisibility bit = Private, ProfileAudience bit = Everyone, neither = Friends. Private wins.
/// </summary>
public enum ProfileAudienceTier
{
    /// <summary>Any signed-in, non-blocked Sphene user.</summary>
    Everyone = 0,
    /// <summary>Paired, unpaused users only.</summary>
    FriendsOnly = 1,
    /// <summary>The owner only.</summary>
    Private = 2,
}

/// <summary>Shared mask math for the two profile audience masks - the same
/// rules drive server-side filtering and the client-side editor.</summary>
public static class ProfileAudience
{
    /// <summary>Every section open to signed-in strangers - the default for new profiles.</summary>
    public const int AllSections = 0xFF;

    public static ProfileAudienceTier GetTier(int visibility, int audience,
        ProfileVisibility flag)
        => (visibility & (int)flag) != 0 ? ProfileAudienceTier.Private
            : (audience & (int)flag) != 0 ? ProfileAudienceTier.Everyone
            : ProfileAudienceTier.FriendsOnly;

    /// <summary>
    /// Writes a tier into both masks at once - Private sets the hide bit and clears the public bit,
    /// Everyone does the inverse and Friends clears both.
    /// </summary>
    public static void ApplyTier(ref int visibility, ref int audience,
        ProfileVisibility flag, ProfileAudienceTier tier)
    {
        var bit = (int)flag;
        switch (tier)
        {
            case ProfileAudienceTier.Private:
                visibility |= bit;
                audience &= ~bit;
                break;
            case ProfileAudienceTier.Everyone:
                visibility &= ~bit;
                audience |= bit;
                break;
            default:
                visibility &= ~bit;
                audience &= ~bit;
                break;
        }
    }

    /// <summary>How many flags changed tier between two mask pairs - used
    /// for the staged-draft "N privacy settings changed" count.</summary>
    public static int TierChangeCount(int oldVisibility, int oldAudience,
        int newVisibility, int newAudience)
    {
        var count = 0;
        for (var i = 0; i < 8; i++)
        {
            var flag = (ProfileVisibility)(1 << i);
            if (GetTier(oldVisibility, oldAudience, flag)
                != GetTier(newVisibility, newAudience, flag))
            {
                count++;
            }
        }
        return count;
    }
}
