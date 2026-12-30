using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Services.Disputes;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IEvidenceService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IEvidenceServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEvidenceService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get one evidence of a dispute.
    /// </summary>
    Task<DisputeEvidence> Retrieve(
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(EvidenceRetrieveParams, CancellationToken)"/>
    Task<DisputeEvidence> Retrieve(
        string evidenceID,
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List the evidences of a dispute, newest first.
    /// </summary>
    Task<EvidenceListPage> List(
        EvidenceListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(EvidenceListParams, CancellationToken)"/>
    Task<EvidenceListPage> List(
        string disputeID,
        EvidenceListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IEvidenceService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IEvidenceServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IEvidenceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /disputes/{dispute_id}/evidences/{evidence_id}</c>, but is otherwise the
    /// same as <see cref="IEvidenceService.Retrieve(EvidenceRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DisputeEvidence>> Retrieve(
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(EvidenceRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<DisputeEvidence>> Retrieve(
        string evidenceID,
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /disputes/{dispute_id}/evidences</c>, but is otherwise the
    /// same as <see cref="IEvidenceService.List(EvidenceListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<EvidenceListPage>> List(
        EvidenceListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(EvidenceListParams, CancellationToken)"/>
    Task<HttpResponse<EvidenceListPage>> List(
        string disputeID,
        EvidenceListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
