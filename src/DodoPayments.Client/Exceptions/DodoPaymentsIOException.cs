using System;
using System.Net.Http;

namespace DodoPayments.Client.Exceptions;

public class DodoPaymentsIOException : DodoPaymentsException
{
    public new HttpRequestException? InnerException
    {
        get { return (HttpRequestException?)base.InnerException; }
    }

    public DodoPaymentsIOException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }

    /// <summary>
    /// Wraps an error of the connection. A call that was canceled, but not by the caller, timed out.
    /// </summary>
    internal static DodoPaymentsIOException From(Exception e)
    {
        var message = e is OperationCanceledException ? "The request timed out" : "I/O exception";
        return new(message, e as HttpRequestException ?? new HttpRequestException(message, e));
    }
}
