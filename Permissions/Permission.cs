using OpenBot.API.Extensions;
using OpenBot.API.Modules;

namespace Permissions;

public readonly union PermissionOwner(Extension, Module);

/// <summary>
/// Represents a permission.
/// </summary>
public class Permission
{
    /// <summary>
    /// The permission text.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// The permission owner.
    /// </summary>
    public PermissionOwner Owner { get; }

    /// <summary>
    /// Constructs a new Permission with the given permission text and given owner.
    /// </summary>
    /// <param name="permission">The text of the permission (e.g. extension.Permissions.*)</param>
    /// <param name="owner">The permission owner as Module or Extension (e.g. Permissions)</param>
    public Permission(string permission, PermissionOwner owner)
    {
        PermissionsExtension.ValidatePermission(permission, null);
        Text = permission;
        Owner = owner;
    }
}
