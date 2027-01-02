using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Tests;

public class TransportTest
{
#if NET
    [Fact]
    public void InitProperties_WorkInLibrariesForNetStandard()
    {
        Assert.Contains(
            typeof(System.Runtime.CompilerServices.IsExternalInit),
            typeof(ClientOptions).Assembly.GetForwardedTypes()
        );
    }
#endif

    record class BlankParams : ParamsBase
    {
        internal override void AddHeadersToRequest(
            HttpRequestMessage _request,
            ClientOptions _options
        )
        {
            // do nothing
        }

        public override Uri Url(ClientOptions _options)
        {
            return new Uri("http://localhost/something");
        }
    }

    sealed class FakeHandler : HttpMessageHandler
    {
        public Func<int, CancellationToken, Task<HttpResponseMessage>> Respond { get; init; } =
            (_, _) => Task.FromResult(new HttpResponseMessage());

        public int Calls { get; private set; }

        public bool IsDisposed { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            return this.Respond(++this.Calls, cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            this.IsDisposed = true;
            base.Dispose(disposing);
        }
    }

    sealed class FakeBody(Func<CancellationToken, Task<int>> read) : Stream
    {
        readonly CancellationTokenSource _disposed = new();

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            this.ReadOnce(CancellationToken.None).GetAwaiter().GetResult();

        public override Task<int> ReadAsync(
            byte[] buffer,
            int offset,
            int count,
            CancellationToken cancellationToken
        ) => this.ReadOnce(cancellationToken);

#if NET
        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        ) => await this.ReadOnce(cancellationToken);
#endif

        async Task<int> ReadOnce(CancellationToken cancellationToken)
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(
                this._disposed.Token,
                cancellationToken
            );
            return await read(cts.Token);
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            this._disposed.Cancel();
            base.Dispose(disposing);
        }
    }

    static async Task<int> Stall(CancellationToken cancellationToken)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        return 0;
    }

    static Task<HttpResponse> Call(
        FakeHandler handler,
        int maxRetries = 0,
        TimeSpan? timeout = null,
        CancellationToken? cancellationToken = null
    )
    {
        DodoPaymentsClient client = new()
        {
            HttpClient = new(handler),
            MaxRetries = maxRetries,
            Timeout = timeout,
        };
        return client.WithRawResponse.Execute(
            new HttpRequest<BlankParams> { Method = HttpMethod.Get, Params = new() },
            cancellationToken ?? TestContext.Current.CancellationToken
        );
    }

    internal static async Task DisposesTheResponse(
        IDodoPaymentsClient client,
        Func<IDodoPaymentsClient, Task> call
    )
    {
        MemoryStream body = new();
        FakeHandler handler = new()
        {
            Respond = (_, _) =>
                Task.FromResult(new HttpResponseMessage { Content = new StreamContent(body) }),
        };

        await call(client.WithOptions(options => options with { HttpClient = new(handler) }));

        Assert.False(body.CanRead);
    }

    static FakeHandler BodyHandler(Func<CancellationToken, Task<int>> read) =>
        new()
        {
            Respond = (_, _) =>
                Task.FromResult(
                    new HttpResponseMessage { Content = new StreamContent(new FakeBody(read)) }
                ),
        };

    public static TheoryData<string> BodyReaders { get; } =
    ["Deserialize", "typed Deserialize", "ReadAsString", "ReadAsStream", "sync ReadAsStream"];

    static async Task ReadBody(
        HttpResponse response,
        string reader,
        CancellationToken cancellationToken
    )
    {
        switch (reader)
        {
            case "Deserialize":
                await response.Deserialize<JsonElement>(cancellationToken);
                break;
            case "typed Deserialize":
                HttpResponse<JsonElement> typed = new(response, response.Deserialize<JsonElement>);
                await typed.Deserialize(cancellationToken);
                break;
            case "ReadAsString":
                await response.ReadAsString(cancellationToken);
                break;
            case "ReadAsStream":
                using (var stream = await response.ReadAsStream(cancellationToken))
                {
                    await stream.CopyToAsync(new MemoryStream(), 1024, cancellationToken);
                }
                break;
            default:
                using (var stream = await response.ReadAsStream(cancellationToken))
                {
                    await Task.Run(() => stream.CopyTo(new MemoryStream()), cancellationToken);
                }
                break;
        }
    }

    [Fact(Timeout = 30_000)]
    public async Task Timeout_ThrowsIOException()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        FakeHandler handler = new()
        {
            Respond = async (_, token) =>
            {
                await Stall(token);
                return new();
            },
        };

        var exception = await Assert.ThrowsAsync<DodoPaymentsIOException>(() =>
            Call(
                handler,
                timeout: TimeSpan.FromMilliseconds(50),
                cancellationToken: cancellationToken
            )
        );

        Assert.Equal("The request timed out", exception.Message);
        Assert.IsType<OperationCanceledException>(
            exception.InnerException?.InnerException,
            exactMatch: false
        );
    }

    [Theory(Timeout = 30_000)]
    [MemberData(nameof(BodyReaders))]
    public async Task Timeout_IncludesTheBody(string reader)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var response = await Call(
            BodyHandler(Stall),
            timeout: TimeSpan.FromMilliseconds(500),
            cancellationToken: cancellationToken
        );

        var exception = await Assert.ThrowsAsync<DodoPaymentsIOException>(() =>
            ReadBody(response, reader, cancellationToken)
        );

        Assert.Equal("The request timed out", exception.Message);
    }

    [Theory(Timeout = 30_000)]
    [MemberData(nameof(BodyReaders))]
    public async Task CancellationOfTheCall_StopsReadingTheBody(string reader)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var handler = BodyHandler(token =>
        {
            cts.Cancel();
            return Stall(token);
        });
        using var response = await Call(handler, cancellationToken: cts.Token);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            ReadBody(response, reader, cancellationToken)
        );
    }

    // A synchronous read takes no token.
    [Theory(Timeout = 30_000)]
    [InlineData("Deserialize")]
    [InlineData("typed Deserialize")]
    [InlineData("ReadAsString")]
    [InlineData("ReadAsStream")]
    public async Task CancellationOfTheReader_StopsReadingTheBody(string reader)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            TestContext.Current.CancellationToken
        );
        var handler = BodyHandler(token =>
        {
            cts.Cancel();
            return Stall(token);
        });
        using var response = await Call(handler);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            ReadBody(response, reader, cts.Token)
        );
    }

    [Fact]
    public async Task Timeout_IsRetried()
    {
        FakeHandler handler = new()
        {
            Respond = (call, _) =>
                call == 1
                    ? throw new TaskCanceledException()
                    : Task.FromResult(new HttpResponseMessage()),
        };

        using var response = await Call(handler, maxRetries: 1);

        Assert.Equal(2, handler.Calls);
    }

    [Fact]
    public async Task Cancellation_IsNotRetried()
    {
        using CancellationTokenSource cts = new();
        FakeHandler handler = new()
        {
            Respond = async (_, token) =>
            {
                cts.Cancel();
                await Stall(token);
                return new();
            },
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Call(handler, maxRetries: 1, cancellationToken: cts.Token)
        );

        Assert.Equal(1, handler.Calls);
    }

    [Theory]
    [MemberData(nameof(BodyReaders))]
    public async Task ConnectionErrorInTheBody_ThrowsIOException(string reader)
    {
        var handler = BodyHandler(_ => throw new IOException("Connection reset"));
        using var response = await Call(handler);

        var exception = await Assert.ThrowsAsync<DodoPaymentsIOException>(() =>
            ReadBody(response, reader, TestContext.Current.CancellationToken)
        );

        Assert.NotNull(exception.InnerException);
    }

    [Fact]
    public async Task BodyThatIsNotJson_ThrowsInvalidDataException()
    {
        FakeHandler handler = new()
        {
            Respond = (_, _) =>
                Task.FromResult(
                    new HttpResponseMessage { Content = new StringContent("<html></html>") }
                ),
        };
        using var response = await Call(handler);

        var exception = await Assert.ThrowsAsync<DodoPaymentsInvalidDataException>(() =>
            response.Deserialize<JsonElement>(TestContext.Current.CancellationToken)
        );

        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    [Fact]
    public async Task ApiException_HasTheResponseHeaders()
    {
        HttpResponseMessage message = new(HttpStatusCode.NotFound)
        {
            Content = new StringContent("{}"),
        };
        message.Headers.Add("x-request-id", "req_1");

        var exception = await Assert.ThrowsAnyAsync<DodoPaymentsApiException>(() =>
            Call(new() { Respond = (_, _) => Task.FromResult(message) })
        );

        Assert.Equal(["req_1"], exception.Headers?.GetValues("x-request-id"));
        Assert.Null(exception.InnerException);
    }

    [Theory]
    [InlineData("""{"code":"NOT_FOUND","message":"message"}""", "NOT_FOUND")]
    [InlineData("""{"error":"Unauthorized"}""", null)]
    [InlineData("""{"code":null}""", null)]
    [InlineData("""{"code":404}""", null)]
    [InlineData("""["NOT_FOUND"]""", null)]
    [InlineData("NOT_FOUND", null)]
    [InlineData("", null)]
    public async Task ApiException_HasTheCodeOfTheError(string body, string? code)
    {
        HttpResponseMessage message = new(HttpStatusCode.NotFound)
        {
            Content = new StringContent(body),
        };

        var exception = await Assert.ThrowsAnyAsync<DodoPaymentsApiException>(() =>
            Call(new() { Respond = (_, _) => Task.FromResult(message) })
        );

        Assert.Equal(code, exception.Code);
    }

    [Theory]
    [InlineData("stream")]
    [InlineData("stream,stream")]
    [InlineData("stream,response")]
    [InlineData("response,stream")]
    [InlineData("response,response")]
    public async Task Dispose_ReleasesTheTokenOfTheCaller(string order)
    {
        using CancellationTokenSource cts = new();
        FakeHandler handler = new()
        {
            Respond = (_, _) =>
                Task.FromResult(new HttpResponseMessage { Content = new StringContent("{}") }),
        };
        using var response = await Call(handler, cancellationToken: cts.Token);
        using var stream = await response.ReadAsStream(TestContext.Current.CancellationToken);

        foreach (var name in order.Split(','))
        {
            (name == "stream" ? (IDisposable)stream : response).Dispose();
        }
        cts.Cancel();

        Assert.False(response.CancellationToken.IsCancellationRequested);
    }

    [Fact]
    public async Task Dispose_OfTheStream_LeavesTheResponseOpen()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        FakeHandler handler = new()
        {
            Respond = (_, _) =>
                Task.FromResult(new HttpResponseMessage { Content = new StringContent("{}") }),
        };
        using var response = await Call(handler, cancellationToken: cancellationToken);
        await response.ReadAsString(cancellationToken);

        (await response.ReadAsStream(cancellationToken)).Dispose();

        Assert.Equal("{}", await response.ReadAsString(cancellationToken));
    }

    [Fact]
    public void Dispose_LeavesTheHttpClientOfTheCallerOpen()
    {
        FakeHandler handler = new();
        DodoPaymentsClient client = new() { HttpClient = new(handler) };

        client.WithOptions(options => options with { MaxRetries = 0 }).Dispose();
        client.WithRawResponse.Dispose();
        client.Dispose();

        Assert.False(handler.IsDisposed);
    }

    [Fact]
    public async Task Dispose_ClosesTheHttpClientOfTheSdkOnce()
    {
        DodoPaymentsClient client = new();
        var httpClient = client.HttpClient;

        client.WithOptions(options => options with { MaxRetries = 0 }).Dispose();
        client.WithRawResponse.Dispose();
        httpClient.CancelPendingRequests();
        client.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            httpClient.GetAsync(new Uri("http://localhost/"), TestContext.Current.CancellationToken)
        );
    }

    [Theory]
    [InlineData("Retry-After", "0", 0)]
    [InlineData("Retry-After", "1.5", 1.5)]
    [InlineData("Retry-After", "60", 60)]
    [InlineData("Retry-After-Ms", "1500", 1.5)]
    public void RetryAfter_IsUsed(string name, string value, double expectedSeconds)
    {
        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), Backoff(name, value));
    }

    [Fact]
    public void RetryAfterDate_IsUsed()
    {
        var date = DateTimeOffset.UtcNow.AddSeconds(50).ToString("R");

        Assert.InRange(Backoff("Retry-After", date).TotalSeconds, 10, 50);
    }

    [Theory]
    [InlineData("Retry-After", "-1")]
    [InlineData("Retry-After", "61")]
    [InlineData("Retry-After", "NaN")]
    [InlineData("Retry-After", "1e400")]
    [InlineData("Retry-After", "soon")]
    [InlineData("Retry-After", "Wed, 21 Oct 2015 07:28:00 GMT")]
    [InlineData("Retry-After", "Fri, 31 Dec 2999 23:59:59 GMT")]
    [InlineData("Retry-After-Ms", "-1")]
    [InlineData("Retry-After-Ms", "60001")]
    [InlineData("Retry-After-Ms", "NaN")]
    public void RetryAfterOutOfRange_UsesNormalBackoff(string name, string value)
    {
        Assert.InRange(Backoff(name, value).TotalSeconds, 0.375, 0.5);
    }

    static TimeSpan Backoff(string name, string value)
    {
        using HttpResponse response = new() { RawMessage = new() };
        response.RawMessage.Headers.TryAddWithoutValidation(name, value);
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new("de-DE");
            return DodoPaymentsClientWithRawResponse.ComputeRetryBackoff(1, response);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }
}
