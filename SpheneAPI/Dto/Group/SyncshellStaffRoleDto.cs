using Sphene.API.Data;
using Sphene.API.Data.Enum;
using MessagePack;

namespace Sphene.API.Dto.Group;

/// <summary>
/// A custom staff job on a community (Barkeeper, Photographer,
/// ...) with capability flags in <see cref="SyncshellStaffRoleDto.Permissions"/>.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellStaffRoleDto(
    long Id,
    string GroupGID,
    string Name,
    uint ColorArgb,
    string? Icon,
    SyncshellStaffPermission Permissions,
    int SortOrder
);

/// <summary>Writes a staff role; Id 0 creates a new role.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellStaffRoleUpdateDto(
    long Id,
    GroupData Group,
    string Name,
    uint ColorArgb,
    string? Icon,
    SyncshellStaffPermission Permissions,
    int SortOrder
) : GroupDto(Group);

/// <summary>One member-role link; <paramref name="Id"/> ascends in grant order - doubles as seniority tie-break.</summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellStaffAssignmentDto(
    string UserUID,
    long RoleId,
    long Id
);

/// <summary>
/// Sets a member's staff roles. Non-null <paramref name="RoleIds"/> replaces the whole set (empty clears);
/// otherwise legacy single-role via <paramref name="RoleId"/>.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public record SyncshellStaffAssignmentUpdateDto(
    GroupData Group,
    string UserUID,
    long? RoleId,
    List<long>? RoleIds = null
) : GroupDto(Group);
