using System;

namespace DodoPayments.Client.Exceptions;

public class DodoPaymentsWebhookException : DodoPaymentsException
{
    public DodoPaymentsWebhookException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
