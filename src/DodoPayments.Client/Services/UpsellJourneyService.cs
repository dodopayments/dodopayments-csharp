using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Services;

/// <inheritdoc/>
public sealed class UpsellJourneyService : IUpsellJourneyService
{
    readonly Lazy<IUpsellJourneyServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IUpsellJourneyServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IUpsellJourneyService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UpsellJourneyService(this._client.WithOptions(modifier));
    }

    public UpsellJourneyService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new UpsellJourneyServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<UpsellJourney> Retrieve(
        UpsellJourneyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellJourney> Retrieve(
        string id,
        UpsellJourneyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class UpsellJourneyServiceWithRawResponse : IUpsellJourneyServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IUpsellJourneyServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new UpsellJourneyServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public UpsellJourneyServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellJourney>> Retrieve(
        UpsellJourneyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellJourneyRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellJourney = await response
                    .Deserialize<UpsellJourney>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellJourney.Validate();
                }
                return upsellJourney;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellJourney>> Retrieve(
        string id,
        UpsellJourneyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }
}
