namespace IKP.Client.Mail.Models.Requests;

/// <summary>
/// Requests a password-recovery code for an employee.
/// </summary>
public sealed class PasswordRecoveryCodeRequest
{
    /// <summary>
    /// Gets or sets the language selected on the password-recovery page.
    /// </summary>
    public string LanguageCode { get; set; } = "ru";
}