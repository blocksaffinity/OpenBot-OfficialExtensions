namespace Permissions.ConfigurationClasses;

/// <summary>
/// Role-to-permission configuration for the Permissions extension.
/// </summary>
public sealed class PermissionsConfig
{
    public Dictionary<ulong, List<string>> Permissions { get; set; } = new();
}