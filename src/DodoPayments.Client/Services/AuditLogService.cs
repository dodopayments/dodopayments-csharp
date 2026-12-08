using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Services;

/// <inheritdoc/>
public sealed class AuditLogService : IAuditLogService
{
    readonly Lazy<IAuditLogServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IAuditLogServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IAuditLogService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AuditLogService(this._client.WithOptions(modifier));
    }

    public AuditLogService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() => new AuditLogServiceWithRawResponse(client.WithRawResponse));
    }

    /// <inheritdoc/>
    public async Task<AuditEntry> Retrieve(
        AuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<AuditEntry> Retrieve(
        string id,
        AuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<AuditLogListPage> List(
        AuditLogListParams? parameters = null,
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
public sealed class AuditLogServiceWithRawResponse : IAuditLogServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IAuditLogServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new AuditLogServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public AuditLogServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<AuditEntry>> Retrieve(
        AuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<AuditLogRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var auditEntry = await response
                    .Deserialize<AuditEntry>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    auditEntry.Validate();
                }
                return auditEntry;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<AuditEntry>> Retrieve(
        string id,
        AuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<AuditLogListPage>> List(
        AuditLogListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<AuditLogListParams> request = new()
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
                    .Deserialize<AuditLogListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new AuditLogListPage(this, parameters, page);
            }
        );
    }
}
