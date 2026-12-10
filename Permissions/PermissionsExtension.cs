using System.Text.RegularExpressions;
using Discord;
using OpenBot.API;
using OpenBot.API.Extensions;
using Permissions.ConfigurationClasses;

namespace Permissions;

public sealed class PermissionsExtension : Extension
{
    private static readonly Regex PermissionPattern = new(
        @"^extension\.[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*){1,}$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private readonly HashSet<string> _registeredPermissions = new(StringComparer.OrdinalIgnoreCase);
    private PermissionManager? _permissionManager;

    public PermissionsExtension(ExtensionContext ctx) : base(ctx)
    {
        
    }

    protected override Task OnStartAsync()
    {
        var config = GetConfig<PermissionsConfig>();
        config.Permissions ??= new Dictionary<ulong, List<string>>();
        foreach (var configuredPermissions in config.Permissions.Values)
        {
            if (configuredPermissions is null) continue;
            foreach (string permission in configuredPermissions)
                ValidatePermission(permission, null);
        }
        _permissionManager = new PermissionManager(config);
        return Task.CompletedTask;
    }
    

    /// <summary>
    /// Registers a permission owned by the calling extension. Call this during
    /// OnStartAsync, after all extensions have been registered.
    /// </summary>
    public void RegisterPermission(Extension owner, string permission)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ValidatePermission(permission, owner.Name);
        _registeredPermissions.Add(permission);
    }

    /// <summary>
    /// Returns all registered permission names in case-insensitive alphabetical order.
    /// </summary>
    public IReadOnlyCollection<string> GetPermissions() => _registeredPermissions
        .Concat(_permissionManager?.GetPermissionNames() ?? Enumerable.Empty<string>())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
        .ToArray();

    /// <summary>
    /// Checks whether a guild member has the permission through any of their roles.
    /// </summary>
    public bool HasPermission(IGuildUser user, string permission)
    {
        ArgumentNullException.ThrowIfNull(user);
        ValidatePermission(permission, null);
        return _permissionManager?.HasPermission(user.RoleIds, permission) ?? false;
    }

    internal static void ValidatePermission(string permission, string? owner)
    {
        if (string.IsNullOrWhiteSpace(permission) || !PermissionPattern.IsMatch(permission))
            throw new ArgumentException("Permission names must use extension.Name.Permission format, with each segment in PascalCase.", nameof(permission));

        string[] segments = permission.Split('.');
        if (owner is not null && !segments[1].Equals(owner, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Extension '{owner}' may only register permissions under 'extension.{owner}.'", nameof(permission));
    }
}
