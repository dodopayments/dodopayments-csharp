using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DodoPayments.Client.Core;

/// <summary>
/// The body of a response. Each read goes through <see cref="HttpResponse.ReadBody"/>.
/// </summary>
sealed class ResponseStream(HttpResponse response, Stream stream) : Stream
{
    public override bool CanRead => stream.CanRead;

    public override bool CanSeek => stream.CanSeek;

    public override bool CanWrite => false;

    public override long Length => stream.Length;

    public override long Position
    {
        get => stream.Position;
        set => stream.Position = value;
    }

    public override int Read(byte[] buffer, int offset, int count) =>
        this.ReadAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();

    public override Task<int> ReadAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken
    ) =>
        response.ReadBody(
            (token) => stream.ReadAsync(buffer, offset, count, token),
            cancellationToken
        );

#if NET
    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default
    ) =>
        await response
            .ReadBody((token) => stream.ReadAsync(buffer, token).AsTask(), cancellationToken)
            .ConfigureAwait(false);
#endif

    public override long Seek(long offset, SeekOrigin origin) => stream.Seek(offset, origin);

    public override void Flush() { }

    public override void SetLength(long value) => throw new NotSupportedException();

    public override void Write(byte[] buffer, int offset, int count) =>
        throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            stream.Dispose();
            // Ends the link to the token of the caller, which can live as long as the app. The
            // response stays open, because its body can be read again.
            response.TimeoutSource?.Dispose();
        }
        base.Dispose(disposing);
    }
}
