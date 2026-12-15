namespace IKP.Client.Mail.Models.Requests
{
    /// <summary>
    /// Request of a letter on behalf of an employee.
    /// </summary>
    public sealed class SendAsEmployeeRequest
    {
        /// <summary>
        /// Gets or sets the address of the recipient of the letter.
        /// </summary>
        public string Recipient { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the subject of the letter.
        /// </summary>
        public string Subject { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the body of the letter.
        /// </summary>
        public string Body { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the body of the letter is a markup.
        /// </summary>
        public bool IsHtml { get; set; }
    }
}
