namespace Sphene.API.Data.Enum;

/// <summary>
/// Maps legacy <see cref="ReactionKind"/> writes onto emoji-glyph reaction rows post-migration;
/// the glyphs are chat-emoji catalog keys (1f44d, 2764, 1f602, 1f62e, 1f622).
/// </summary>
public static class ReactionEmojiMap
{
    /// <summary>The Like glyph - the quick-action reaction in feed rows.</summary>
    public const string ThumbsUp = "👍";

    public static string ForKind(ReactionKind kind) => kind switch
    {
        ReactionKind.Like => "👍",
        ReactionKind.Love => "❤",
        ReactionKind.Laugh => "😂",
        ReactionKind.Wow => "😮",
        ReactionKind.Sad => "😢",
        _ => "👍",
    };

    /// <summary>
    /// Reverse lookup for back-compat aggregation:
    /// a glyph matching a legacy canonical glyph counts toward that kind in the int-keyed summary.
    /// </summary>
    public static ReactionKind? KindFor(string emoji) => emoji switch
    {
        "👍" => ReactionKind.Like,
        "❤" => ReactionKind.Love,
        "😂" => ReactionKind.Laugh,
        "😮" => ReactionKind.Wow,
        "😢" => ReactionKind.Sad,
        _ => null,
    };
}
