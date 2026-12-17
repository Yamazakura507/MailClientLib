namespace IKP.Client.Mail.Models.Requests;

/// <summary>
/// Identifies an authentication account for password recovery.
/// </summary>
public sealed class PasswordRecoveryLookupRequest
{
    /// <summary>
    /// Gets or sets the username or email supplied at sign-in.
    /// </summary>
    public string UserNameOrEmail { get; set; } = string.Empty;
}