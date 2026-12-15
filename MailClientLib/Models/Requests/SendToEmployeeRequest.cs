namespace IKP.Client.Mail.Models.Requests
{
    /// <summary>
    /// Request of a system letter to an employee.
    /// </summary>
    public sealed class SendToEmployeeRequest
    {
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
