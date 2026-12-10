using MessagePack;

namespace Sphene.API.Dto.Group;

/// <summary>
/// Complete custom staff-role projection for one syncshell. It is small enough
/// to ride the privileged group snapshot and staff-change pushes, so compact
/// rosters do not need to fetch the full community aggregate.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellStaffStateDto(
    List<SyncshellStaffRoleDto> StaffRoles,
    List<SyncshellStaffAssignmentDto> StaffAssignments
);

/// <summary>Shared role-resolution semantics for every staff roster surface.</summary>
public static class SyncshellStaffRoleResolver
{
    /// <summary>
    /// Resolves the roles one member holds in rank order. Lower SortOrder is
    /// the higher rank; assignment id order breaks ties by grant seniority.
    /// </summary>
    public static List<SyncshellStaffRoleDto> ResolveMemberRoles(
        IReadOnlyCollection<SyncshellStaffRoleDto>? roles,
        IReadOnlyCollection<SyncshellStaffAssignmentDto>? assignments,
        string userUid)
    {
        var result = new List<SyncshellStaffRoleDto>();
        if (roles == null || assignments == null) return result;

        var rolesById = new Dictionary<long, SyncshellStaffRoleDto>();
        foreach (var role in roles)
        {
            rolesById[role.Id] = role;
        }

        var matches = new List<(SyncshellStaffRoleDto Role, long AssignmentId)>();
        var seenRoleIds = new HashSet<long>();
        foreach (var assignment in assignments)
        {
            if (!string.Equals(assignment.UserUID, userUid, StringComparison.Ordinal)) continue;
            if (!seenRoleIds.Add(assignment.RoleId)) continue;
            if (rolesById.TryGetValue(assignment.RoleId, out var role))
            {
                matches.Add((role, assignment.Id));
            }
        }

        matches.Sort(static (left, right) =>
        {
            var rank = left.Role.SortOrder.CompareTo(right.Role.SortOrder);
            return rank != 0 ? rank : left.AssignmentId.CompareTo(right.AssignmentId);
        });
        foreach (var (role, _) in matches)
        {
            result.Add(role);
        }
        return result;
    }
}
