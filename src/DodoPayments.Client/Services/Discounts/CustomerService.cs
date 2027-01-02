using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Discounts.Customers;

namespace DodoPayments.Client.Services.Discounts;

/// <inheritdoc/>
public sealed class CustomerService : ICustomerService
{
    readonly Lazy<ICustomerServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ICustomerServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public ICustomerService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CustomerService(this._client.WithOptions(modifier));
    }

    public CustomerService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() => new CustomerServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<CustomerListPage> List(
        CustomerListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerListPage> List(
        string discountID,
        CustomerListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { DiscountID = discountID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<CustomerAttachResponse> Attach(
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Attach(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<CustomerAttachResponse> Attach(
        string discountID,
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Attach(parameters with { DiscountID = discountID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task Detach(
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Detach(parameters, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task Detach(
        string customerID,
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        await this.Detach(parameters with { CustomerID = customerID }, cancellationToken)
            .ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class CustomerServiceWithRawResponse : ICustomerServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public ICustomerServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new CustomerServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public CustomerServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerListPage>> List(
        CustomerListParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DiscountID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DiscountID' cannot be null");
        }

        HttpRequest<CustomerListParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async (token) =>
        {
            var page = await response
                .Deserialize<CustomerListPageResponse>(token)
                .ConfigureAwait(false);
            if (this._client.ResponseValidation)
            {
                page.Validate();
            }
            return new CustomerListPage(this, parameters, page);
        });
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerListPage>> List(
        string discountID,
        CustomerListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.List(parameters with { DiscountID = discountID }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<CustomerAttachResponse>> Attach(
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.DiscountID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.DiscountID' cannot be null");
        }

        HttpRequest<CustomerAttachParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(response, async (token) =>
        {
            var deserializedResponse = await response
                .Deserialize<CustomerAttachResponse>(token)
                .ConfigureAwait(false);
            if (this._client.ResponseValidation)
            {
                deserializedResponse.Validate();
            }
            return deserializedResponse;
        });
    }

    /// <inheritdoc/>
    public Task<HttpResponse<CustomerAttachResponse>> Attach(
        string discountID,
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Attach(parameters with { DiscountID = discountID }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Detach(
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.CustomerID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.CustomerID' cannot be null");
        }

        HttpRequest<CustomerDetachParams> request = new()
        {
            Method = HttpMethod.Delete,
            Params = parameters,
        };
        return this._client.Execute(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<HttpResponse> Detach(
        string customerID,
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Detach(parameters with { CustomerID = customerID }, cancellationToken);
    }
}
