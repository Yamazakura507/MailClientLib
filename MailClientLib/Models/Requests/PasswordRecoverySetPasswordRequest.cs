namespace IKP.Client.Mail.Models.Requests;

/// <summary>
/// Contains the new password chosen after an authenticated recovery-code verification.
/// </summary>
public sealed class PasswordRecoverySetPasswordRequest
{
    /// <summary>
    /// Gets or sets the new password.
    /// </summary>
    public string NewPassword { get; set; } = string.Empty;
}
