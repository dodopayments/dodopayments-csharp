using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.SecurityHistory;

namespace DodoPayments.Client.Services;

/// <inheritdoc/>
public sealed class SecurityHistoryService : ISecurityHistoryService
{
    readonly Lazy<ISecurityHistoryServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public ISecurityHistoryServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public ISecurityHistoryService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new SecurityHistoryService(this._client.WithOptions(modifier));
    }

    public SecurityHistoryService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new SecurityHistoryServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<SecurityHistoryListPage> List(
        SecurityHistoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }
}

/// <inheritdoc/>
public sealed class SecurityHistoryServiceWithRawResponse : ISecurityHistoryServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public ISecurityHistoryServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new SecurityHistoryServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public SecurityHistoryServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<SecurityHistoryListPage>> List(
        SecurityHistoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<SecurityHistoryListParams> request = new()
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
                    .Deserialize<SecurityHistoryListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new SecurityHistoryListPage(this, parameters, page);
            }
        );
    }
}
