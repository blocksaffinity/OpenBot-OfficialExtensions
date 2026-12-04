using Discord;

namespace Permissions.Utils;

/// <summary>
/// Provides member (IGuildUser) related utils.
/// </summary>
public static class MemberUtils
{
    public static bool HasPermission(IGuildUser user, string permission, PermissionsExtension permissions)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        ArgumentNullException.ThrowIfNull(permissions);
        return permissions.HasPermission(user, permission);
    }
}
