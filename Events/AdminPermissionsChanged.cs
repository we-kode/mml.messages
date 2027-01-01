namespace Messages.Events;

/// <summary>
/// Event fired when the effective permissions of one or all admins have changed.
/// </summary>
/// <param name="userId">The id of the admin whose permissions changed, or <c>null</c> if the permissions of all admins may have changed.</param>
public class AdminPermissionsChanged(long? userId)
{
    /// <summary>
    /// Id of the affected admin, or <c>null</c> for all admins.
    /// </summary>
    public long? UserId { get; set; } = userId;
}
