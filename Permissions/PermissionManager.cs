using Permissions.ConfigurationClasses;

namespace Permissions;

internal sealed class PermissionManager
{
    private readonly Dictionary<ulong, HashSet<string>> _permissionsByRole = new();

    internal PermissionManager(PermissionsConfig config)
    {
        foreach (var (roleId, permissions) in config.Permissions)
        {
            if (permissions is null) continue;
            _permissionsByRole[roleId] = new HashSet<string>(permissions, StringComparer.OrdinalIgnoreCase);
        }
    }

    internal bool HasPermission(IEnumerable<ulong> roleIds, string permission)
    {
        foreach (ulong roleId in roleIds)
            if (_permissionsByRole.TryGetValue(roleId, out var permissions) &&
                (permissions.Contains(permission) || permissions.Contains("*")))
                return true;
        return false;
    }

    internal IEnumerable<string> GetPermissionNames() =>
        _permissionsByRole.Values.SelectMany(permissions => permissions);
}
