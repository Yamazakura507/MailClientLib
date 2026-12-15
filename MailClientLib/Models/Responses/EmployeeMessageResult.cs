namespace IKP.Client.Mail.Models.Responses;

/// <summary>
/// Describes a sent letter.
/// </summary>
public sealed class EmployeeMessageResult
{
    /// <summary>
    /// Gets or sets the address of the sender.
    /// </summary>
    public string FromAddress { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name of the sender.
    /// </summary>
    public string FromDisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the address of the recipient.
    /// </summary>
    public string Recipient { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the subject of the letter.
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the moment when the letter was sent.
    /// </summary>
    public DateTime SentAt { get; set; }
}
