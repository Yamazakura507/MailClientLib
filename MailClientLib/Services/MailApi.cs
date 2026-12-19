using IKP.Client.Api.Services;
using IKP.Client.Mail.Models.Requests;
using IKP.Client.Mail.Models.Responses;

namespace IKP.Client.Mail.Services;

/// <summary>
/// The sending of the letters of the server.
/// </summary>
/// <remarks>
/// A letter can be sent only when the employee has a confirmed e-mail address. The absence of a
/// confirmed address does not block the work in the system, it blocks the sending only.
/// </remarks>
public sealed class MailApi(ApiClient client)
{
    /// <summary>
    /// Resolves an account identifier to its linked employee for password recovery.
    /// </summary>
    public Task<PasswordRecoveryLookupResponse> LookupEmployeeIdAsync(string userNameOrEmail, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userNameOrEmail);

        return client.PostAsync<PasswordRecoveryLookupRequest, PasswordRecoveryLookupResponse>(
            "api/auth/password-recovery/lookup",
            new PasswordRecoveryLookupRequest { UserNameOrEmail = userNameOrEmail.Trim() },
            cancellationToken);
    }

    /// <summary>
    /// Requests a recovery code. The server verifies the employee email contact.
    /// </summary>
    public Task<PasswordRecoveryCodeResponse> SendPasswordResetCodeAsync(
        Guid employeeId,
        string languageCode = "ru",
        CancellationToken cancellationToken = default)
        => client.PostAsync<PasswordRecoveryCodeRequest, PasswordRecoveryCodeResponse>(
            $"api/auth/password-recovery/{employeeId:D}/code",
            new PasswordRecoveryCodeRequest { LanguageCode = NormalizeLanguage(languageCode) },
            cancellationToken);

    /// <summary>
    /// Confirms the recovery code. The server generates and emails the new password.
    /// </summary>
    public Task<PasswordRecoveryConfirmResponse> ConfirmPasswordResetCodeAsync(Guid employeeId, string code, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        return client.PostAsync<PasswordRecoveryConfirmRequest, PasswordRecoveryConfirmResponse>(
            $"api/auth/password-recovery/{employeeId:D}/confirm",
            new PasswordRecoveryConfirmRequest { Code = code, LanguageCode = "ru" },
            cancellationToken);
    }

    /// <summary>
    /// Confirms a recovery code and sends the new password using the selected language.
    /// </summary>
    public Task<PasswordRecoveryConfirmResponse> ConfirmPasswordResetCodeAsync(
        Guid employeeId,
        string code,
        string languageCode,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        return client.PostAsync<PasswordRecoveryConfirmRequest, PasswordRecoveryConfirmResponse>(
            $"api/auth/password-recovery/{employeeId:D}/confirm",
            new PasswordRecoveryConfirmRequest { Code = code, LanguageCode = NormalizeLanguage(languageCode) },
            cancellationToken);
    }

    /// <summary>
    /// Sends a system letter to the confirmed e-mail address of the employee.
    /// </summary>
    /// <param name="employeeId">The identifier of the employee.</param>
    /// <param name="request">The request of the letter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the sending.</returns>
    public Task<EmployeeMessageResult> SendToEmployeeAsync(Guid employeeId, SendToEmployeeRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<SendToEmployeeRequest, EmployeeMessageResult>($"api/hr/employees/{employeeId:D}/messages", request, cancellationToken);

    /// <summary>
    /// Sends a letter on behalf of the employee from the corporate mailbox.
    /// </summary>
    /// <param name="employeeId">The identifier of the employee.</param>
    /// <param name="request">The request of the letter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result of the sending.</returns>
    public Task<EmployeeMessageResult> SendAsEmployeeAsync(Guid employeeId, SendAsEmployeeRequest request, CancellationToken cancellationToken = default)
        => client.PostAsync<SendAsEmployeeRequest, EmployeeMessageResult>($"api/hr/employees/{employeeId:D}/messages/as-employee", request, cancellationToken);


    /// <summary>
    /// Verifies a recovery code for the signed-in employee without generating or emailing a password.
    /// </summary>
    public Task VerifyAuthenticatedPasswordChangeCodeAsync(
        Guid employeeId,
        string code,
        string languageCode = "ru",
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        return client.PostAsync(
            $"api/auth/password-recovery/{employeeId:D}/verify",
            new PasswordRecoveryConfirmRequest { Code = code.Trim(), LanguageCode = NormalizeLanguage(languageCode) },
            cancellationToken);
    }

    /// <summary>
    /// Sets the password chosen by the signed-in user after a recovery code was verified.
    /// </summary>
    public Task SetPasswordAfterAuthenticatedCodeAsync(
        Guid employeeId,
        string newPassword,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newPassword);
        return client.PostAsync(
            $"api/auth/password-recovery/{employeeId:D}/set-password",
            new PasswordRecoverySetPasswordRequest { NewPassword = newPassword },
            cancellationToken);
    }

    private static string NormalizeLanguage(string? languageCode)
        => languageCode?.Equals("en", StringComparison.OrdinalIgnoreCase) == true ? "en" : "ru";
}

