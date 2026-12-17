namespace IKP.Client.Mail.Models.Responses;

/// <summary>
/// Describes the result of a successful password-recovery operation.
/// </summary>
public sealed class PasswordRecoveryConfirmResponse
{
    /// <summary>
    /// Gets a value indicating whether the new password was emailed.
    /// </summary>
    public bool PasswordSent { get; set; }
}