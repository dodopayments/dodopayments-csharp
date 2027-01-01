using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using DodoPayments.Client.Exceptions;
using Threading = System.Threading;

namespace DodoPayments.Client.Core;

public class HttpResponse : IDisposable
{
    public required HttpResponseMessage RawMessage { get; init; }

    public IEnumerable<KeyValuePair<string, IEnumerable<string>>> Headers
    {
        get { return RawMessage.Headers; }
    }

    public bool IsSuccessStatusCode
    {
        get { return RawMessage.IsSuccessStatusCode; }
    }

    public HttpStatusCode StatusCode
    {
        get { return RawMessage.StatusCode; }
    }

    public Threading::CancellationToken CancellationToken { get; init; } = default;

    /// <summary>
    /// Cancels the call at the end of its timeout. The timeout includes the body,
    /// so it lives as long as the response.
    /// </summary>
    internal Threading::CancellationTokenSource? TimeoutSource { get; init; }

    /// <summary>
    /// The token that the caller gave to the call.
    /// </summary>
    internal Threading::CancellationToken CallerToken { get; init; }

    public IEnumerable<string> GetHeaderValues(string name) => RawMessage.Headers.GetValues(name);

    public bool TryGetHeaderValues(
        string name,
        [NotNullWhen(true)] out IEnumerable<string>? values
    ) => RawMessage.Headers.TryGetValues(name, out values);

    public sealed override string ToString() => this.RawMessage.ToString();

    public override bool Equals(object? obj)
    {
        if (obj is not HttpResponse other)
        {
            return false;
        }

        return this.RawMessage.Equals(other.RawMessage);
    }

    public override int GetHashCode() => this.RawMessage.GetHashCode();

    public async Task<T> Deserialize<T>(Threading::CancellationToken cancellationToken = default)
    {
        try
        {
            return await JsonSerializer
                .DeserializeAsync<T>(
                    await this.ReadAsStream(cancellationToken).ConfigureAwait(false),
                    ModelBase.SerializerOptions,
                    cancellationToken
                )
                .ConfigureAwait(false)
                ?? throw new DodoPaymentsInvalidDataException("Response cannot be null");
        }
        catch (JsonException e)
        {
            throw new DodoPaymentsInvalidDataException("Response is not valid JSON", e);
        }
    }

    public async Task<Stream> ReadAsStream(Threading::CancellationToken cancellationToken = default)
    {
        var stream = await this.ReadBody(
                (token) =>
                    RawMessage.Content.ReadAsStreamAsync(
#if NET
                        token
#endif
                    ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return new ResponseStream(this, stream);
    }

    public async Task<string> ReadAsString(Threading::CancellationToken cancellationToken = default)
    {
        return await this.ReadBody(
                (token) =>
                    RawMessage.Content.ReadAsStringAsync(
#if NET
                        token
#endif
                    ),
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Runs one read of the body. It stops at the end of the timeout or when the
    /// caller cancels, and an error of the connection becomes an SDK exception.
    /// </summary>
    internal async Task<TResult> ReadBody<TResult>(
        Func<Threading::CancellationToken, Task<TResult>> read,
        Threading::CancellationToken cancellationToken
    )
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );

#if !NET
        // A read on .NET Framework can ignore its token, so the response is closed instead.
        using var registration = cts.Token.Register(this.RawMessage.Dispose);
#endif

        try
        {
            return await read(cts.Token).ConfigureAwait(false);
        }
        catch (Exception e) when (cts.IsCancellationRequested)
        {
            var canceled =
                e as OperationCanceledException
                ?? new OperationCanceledException(e.Message, e, cts.Token);
            if (
                this.TimeoutSource?.IsCancellationRequested == true
                && !this.CallerToken.IsCancellationRequested
                && !cancellationToken.IsCancellationRequested
            )
            {
                throw DodoPaymentsIOException.From(canceled);
            }
            if (canceled == e)
            {
                throw;
            }
            throw canceled;
        }
        catch (Exception e) when (e is HttpRequestException or IOException)
        {
            throw DodoPaymentsIOException.From(e);
        }
    }

    public void Dispose()
    {
        this.RawMessage.Dispose();
        this.TimeoutSource?.Dispose();
        GC.SuppressFinalize(this);
    }
}

public sealed class HttpResponse<T> : HttpResponse
{
    readonly Func<Threading::CancellationToken, Task<T>> _deserialize;

    internal HttpResponse(Func<Threading::CancellationToken, Task<T>> deserialize)
    {
        this._deserialize = deserialize;
    }

    [SetsRequiredMembers]
    internal HttpResponse(
        HttpResponse response,
        Func<Threading::CancellationToken, Task<T>> deserialize
    )
        : this(deserialize)
    {
        this.RawMessage = response.RawMessage;
        this.CancellationToken = response.CancellationToken;
        this.TimeoutSource = response.TimeoutSource;
        this.CallerToken = response.CallerToken;
    }

    public Task<T> Deserialize(Threading::CancellationToken cancellationToken = default)
    {
        return this._deserialize(cancellationToken);
    }
}

public sealed class StreamingHttpResponse<T> : HttpResponse
{
    readonly Func<Threading::CancellationToken, IAsyncEnumerable<T>> _enumerate;

    internal StreamingHttpResponse(
        Func<Threading::CancellationToken, IAsyncEnumerable<T>> enumerate
    )
    {
        this._enumerate = enumerate;
    }

    [SetsRequiredMembers]
    internal StreamingHttpResponse(
        HttpResponse response,
        Func<Threading::CancellationToken, IAsyncEnumerable<T>> enumerate
    )
        : this(enumerate)
    {
        this.RawMessage = response.RawMessage;
        this.CancellationToken = response.CancellationToken;
        this.TimeoutSource = response.TimeoutSource;
        this.CallerToken = response.CallerToken;
        // A stream of events has no end that is known, so its timeout is over when it starts.
        this.TimeoutSource?.CancelAfter(global::System.Threading.Timeout.InfiniteTimeSpan);
    }

    public async IAsyncEnumerable<T> Enumerate(
        [EnumeratorCancellationAttribute] Threading::CancellationToken cancellationToken = default
    )
    {
        using var cts = Threading::CancellationTokenSource.CreateLinkedTokenSource(
            this.CancellationToken,
            cancellationToken
        );
        await foreach (var item in this._enumerate(cts.Token))
        {
            yield return item;
        }
    }
}
