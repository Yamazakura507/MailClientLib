namespace IKP.Client.Mail.Models.Responses;

/// <summary>
/// Contains the employee identifier associated with an authentication account.
/// </summary>
public sealed class PasswordRecoveryLookupResponse
{
    /// <summary>
    /// Gets the employee identifier.
    /// </summary>
    public Guid EmployeeId { get; set; }
}