using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace DodoPayments.Client.Exceptions;

public class DodoPaymentsApiException : DodoPaymentsException
{
    public new HttpRequestException? InnerException
    {
        get { return (HttpRequestException?)base.InnerException; }
    }

    public DodoPaymentsApiException(string message, HttpRequestException? innerException = null)
        : base(message, innerException) { }

    protected DodoPaymentsApiException(HttpRequestException? innerException)
        : base(innerException) { }

    public required HttpStatusCode StatusCode { get; init; }

    public required string ResponseBody { get; init; }

    /// <summary>
    /// The headers of the response, for example with the ID of the request.
    /// </summary>
    public HttpResponseHeaders? Headers { get; internal set; }

    /// <summary>
    /// The code of the API error, for example "NOT_FOUND". Null if the response has none.
    /// </summary>
    public string? Code
    {
        get
        {
            try
            {
                using var document = JsonDocument.Parse(ResponseBody);
                return
                    document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("code", out var code)
                    && code.ValueKind == JsonValueKind.String
                    ? code.GetString()
                    : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }

    public override string Message
    {
        get { return string.Format("Status Code: {0}\n{1}", StatusCode, ResponseBody); }
    }
}
