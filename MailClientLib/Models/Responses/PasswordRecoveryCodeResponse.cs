namespace IKP.Client.Mail.Models.Responses;

/// <summary>
/// Describes a newly sent password-recovery code.
/// </summary>
public sealed class PasswordRecoveryCodeResponse
{
    /// <summary>
    /// Gets the UTC expiration time of the code.
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Gets the number of seconds before another code can be requested.
    /// </summary>
    public int ResendCooldownSeconds { get; set; }

    /// <summary>
    /// Gets the number of characters in the code.
    /// </summary>
    public int CodeLength { get; set; }
}