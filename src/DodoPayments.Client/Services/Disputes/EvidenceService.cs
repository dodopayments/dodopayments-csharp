using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Services.Disputes;

/// <inheritdoc/>
public sealed class EvidenceService : IEvidenceService
{
    readonly Lazy<IEvidenceServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEvidenceServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IEvidenceService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EvidenceService(this._client.WithOptions(modifier));
    }

    public EvidenceService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() => new EvidenceServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<DisputeEvidence> Retrieve(
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<DisputeEvidence> Retrieve(
        string evidenceID,
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { EvidenceID = evidenceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<EvidenceListPage> List(
        EvidenceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<EvidenceListPage> List(
        string disputeID,
        EvidenceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { DisputeID = disputeID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class EvidenceServiceWithRawResponse : IEvidenceServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEvidenceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EvidenceServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EvidenceServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DisputeEvidence>> Retrieve(
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.EvidenceID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.EvidenceID' cannot be null");
        }

        HttpRequest<EvidenceRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var disputeEvidence = await response
                    .Deserialize<DisputeEvidence>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    disputeEvidence.Validate();
                }
                return disputeEvidence;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<DisputeEvidence>> Retrieve(
        string evidenceID,
        EvidenceRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Retrieve(parameters with { EvidenceID = evidenceID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EvidenceListPage>> List(
        EvidenceListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DisputeID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DisputeID' cannot be null");
        }

        HttpRequest<EvidenceListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var page = await response
                    .Deserialize<EvidenceListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new EvidenceListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<EvidenceListPage>> List(
        string disputeID,
        EvidenceListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { DisputeID = disputeID }, cancellationToken);
    }
}
