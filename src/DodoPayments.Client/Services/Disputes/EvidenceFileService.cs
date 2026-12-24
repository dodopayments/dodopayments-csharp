using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes.EvidenceFiles;

namespace DodoPayments.Client.Services.Disputes;

/// <inheritdoc/>
public sealed class EvidenceFileService : IEvidenceFileService
{
    readonly Lazy<IEvidenceFileServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IEvidenceFileServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IEvidenceFileService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new EvidenceFileService(this._client.WithOptions(modifier));
    }

    public EvidenceFileService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new EvidenceFileServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<EvidenceFileUpload> Create(
        EvidenceFileCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<EvidenceFileUpload> Create(
        string disputeID,
        EvidenceFileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Create(parameters with { DisputeID = disputeID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class EvidenceFileServiceWithRawResponse : IEvidenceFileServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IEvidenceFileServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new EvidenceFileServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public EvidenceFileServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<EvidenceFileUpload>> Create(
        EvidenceFileCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DisputeID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DisputeID' cannot be null");
        }

        HttpRequest<EvidenceFileCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var evidenceFileUpload = await response
                    .Deserialize<EvidenceFileUpload>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    evidenceFileUpload.Validate();
                }
                return evidenceFileUpload;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<EvidenceFileUpload>> Create(
        string disputeID,
        EvidenceFileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Create(parameters with { DisputeID = disputeID }, cancellationToken);
    }
}
