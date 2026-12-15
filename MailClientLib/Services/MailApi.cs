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
}
