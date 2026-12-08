using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Brands.Policies;

namespace DodoPayments.Client.Services.Brands;

/// <inheritdoc/>
public sealed class PolicyService : IPolicyService
{
    readonly Lazy<IPolicyServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IPolicyServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IPolicyService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PolicyService(this._client.WithOptions(modifier));
    }

    public PolicyService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() => new PolicyServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<BrandPolicies> Retrieve(
        PolicyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BrandPolicies> Retrieve(
        string id,
        PolicyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<BrandPolicies> Update(
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<BrandPolicies> Update(
        string id,
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { ID = id }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class PolicyServiceWithRawResponse : IPolicyServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IPolicyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new PolicyServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public PolicyServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BrandPolicies>> Retrieve(
        PolicyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<PolicyRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var brandPolicies = await response
                    .Deserialize<BrandPolicies>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    brandPolicies.Validate();
                }
                return brandPolicies;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BrandPolicies>> Retrieve(
        string id,
        PolicyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<BrandPolicies>> Update(
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<PolicyUpdateParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var brandPolicies = await response
                    .Deserialize<BrandPolicies>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    brandPolicies.Validate();
                }
                return brandPolicies;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<BrandPolicies>> Update(
        string id,
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { ID = id }, cancellationToken);
    }
}
