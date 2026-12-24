using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.EvidenceFiles;

namespace DodoPayments.Client.Services.Disputes;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IEvidenceFileService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IEvidenceFileServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEvidenceFileService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create an upload URL for one evidence file of the dispute. Upload the file to
    /// this URL. Then send its `file_id` in the challenge request.
    /// </summary>
    Task<EvidenceFileUpload> Create(
        EvidenceFileCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(EvidenceFileCreateParams, CancellationToken)"/>
    Task<EvidenceFileUpload> Create(
        string disputeID,
        EvidenceFileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IEvidenceFileService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IEvidenceFileServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEvidenceFileServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /disputes/{dispute_id}/evidence-files</c>, but is otherwise the
    /// same as <see cref="IEvidenceFileService.Create(EvidenceFileCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<EvidenceFileUpload>> Create(
        EvidenceFileCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(EvidenceFileCreateParams, CancellationToken)"/>
    Task<HttpResponse<EvidenceFileUpload>> Create(
        string disputeID,
        EvidenceFileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
