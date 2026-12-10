using System.Text.RegularExpressions;

namespace Sphene.API.Data;

/// <summary>
/// Shared display-name normalization for client-side optimistic state and
/// server-side authoritative storage.
/// </summary>
public static class DisplayNameNormalizer
{
    private static readonly Regex _controlCharsRegex = new(@"\p{C}+",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>Trims, strips Unicode control characters and applies the shared length cap.</summary>
    public static string? Normalize(string? displayName)
    {
        var trimmed = _controlCharsRegex.Replace(displayName?.Trim() ?? string.Empty, string.Empty);
        if (trimmed.Length > Constants.DisplayNameMaxLength)
        {
            trimmed = trimmed[..Constants.DisplayNameMaxLength];
        }
        return trimmed.Length == 0 ? null : trimmed;
    }
}
