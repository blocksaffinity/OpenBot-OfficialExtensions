using System.Collections.Immutable;
using Discord;

namespace Permissions.Utils;

/// <summary>
/// Provides role (IUser) related utils.
/// </summary>
public static class RoleUtils
{
    /// <summary>
    /// Retrieves the role IDs the given guild user has.
    /// </summary>
    public static IReadOnlyCollection<ulong> GetRoleIds(IGuildUser user)
    {
        return user.RoleIds;
    }

    /// <summary>
    /// Retrieves the roles the given guild user has.
    /// </summary>
    public static IReadOnlyCollection<IRole> GetRoles(IGuildUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return GetRoleIds(user)
            .Select(user.Guild.GetRole)
            .Where(role => role is not null)
            .Cast<IRole>()
            .ToImmutableArray();
    }

    public static async Task<IReadOnlyCollection<IRole>> GetRolesAsync(IGuildUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var roles = new List<IRole>();
        foreach (ulong id in GetRoleIds(user))
        {
            var role = await user.Guild.GetRoleAsync(id).ConfigureAwait(false);
            if (role is not null) roles.Add(role);
        }
        return roles.ToImmutableArray();
    }
}
