namespace IKP.Client.Mail.Models.Requests;

/// <summary>
/// Contains the one-time password-recovery code.
/// </summary>
public sealed class PasswordRecoveryConfirmRequest
{
    /// <summary>
    /// Gets or sets the code received by email.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the language selected on the password-recovery page.
    /// </summary>
    public string LanguageCode { get; set; } = "ru";
}