using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes;
using DodoPayments.Client.Services.Disputes;

namespace DodoPayments.Client.Services;

/// <inheritdoc/>
public sealed class DisputeService : IDisputeService
{
    readonly Lazy<IDisputeServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IDisputeServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IDisputeService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DisputeService(this._client.WithOptions(modifier));
    }

    public DisputeService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() => new DisputeServiceWithRawResponse(client.WithRawResponse));
        _evidences = new(() => new EvidenceService(client));
        _evidenceFiles = new(() => new EvidenceFileService(client));
    }

    readonly Lazy<IEvidenceService> _evidences;
    public IEvidenceService Evidences
    {
        get { return _evidences.Value; }
    }

    readonly Lazy<IEvidenceFileService> _evidenceFiles;
    public IEvidenceFileService EvidenceFiles
    {
        get { return _evidenceFiles.Value; }
    }

    /// <inheritdoc/>
    public async Task<GetDispute> Retrieve(
        DisputeRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<GetDispute> Retrieve(
        string disputeID,
        DisputeRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { DisputeID = disputeID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<DisputeListPage> List(
        DisputeListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<GetDispute> Accept(
        DisputeAcceptParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Accept(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<GetDispute> Accept(
        string disputeID,
        DisputeAcceptParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Accept(parameters with { DisputeID = disputeID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<GetDispute> Challenge(
        DisputeChallengeParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Challenge(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<GetDispute> Challenge(
        string disputeID,
        DisputeChallengeParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Challenge(parameters with { DisputeID = disputeID }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class DisputeServiceWithRawResponse : IDisputeServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IDisputeServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DisputeServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public DisputeServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;

        _evidences = new(() => new EvidenceServiceWithRawResponse(client));
        _evidenceFiles = new(() => new EvidenceFileServiceWithRawResponse(client));
    }

    readonly Lazy<IEvidenceServiceWithRawResponse> _evidences;
    public IEvidenceServiceWithRawResponse Evidences
    {
        get { return _evidences.Value; }
    }

    readonly Lazy<IEvidenceFileServiceWithRawResponse> _evidenceFiles;
    public IEvidenceFileServiceWithRawResponse EvidenceFiles
    {
        get { return _evidenceFiles.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<GetDispute>> Retrieve(
        DisputeRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DisputeID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DisputeID' cannot be null");
        }

        HttpRequest<DisputeRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var getDispute = await response
                    .Deserialize<GetDispute>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    getDispute.Validate();
                }
                return getDispute;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<GetDispute>> Retrieve(
        string disputeID,
        DisputeRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { DisputeID = disputeID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<DisputeListPage>> List(
        DisputeListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<DisputeListParams> request = new()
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
                    .Deserialize<DisputeListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new DisputeListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<GetDispute>> Accept(
        DisputeAcceptParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DisputeID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DisputeID' cannot be null");
        }

        HttpRequest<DisputeAcceptParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var getDispute = await response
                    .Deserialize<GetDispute>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    getDispute.Validate();
                }
                return getDispute;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<GetDispute>> Accept(
        string disputeID,
        DisputeAcceptParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Accept(parameters with { DisputeID = disputeID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<GetDispute>> Challenge(
        DisputeChallengeParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DisputeID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DisputeID' cannot be null");
        }

        HttpRequest<DisputeChallengeParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var getDispute = await response
                    .Deserialize<GetDispute>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    getDispute.Validate();
                }
                return getDispute;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<GetDispute>> Challenge(
        string disputeID,
        DisputeChallengeParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Challenge(parameters with { DisputeID = disputeID }, cancellationToken);
    }
}
