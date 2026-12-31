using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Services;

/// <inheritdoc/>
public sealed class UpsellFunnelService : IUpsellFunnelService
{
    readonly Lazy<IUpsellFunnelServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IUpsellFunnelServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IDodoPaymentsClient _client;

    /// <inheritdoc/>
    public IUpsellFunnelService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new UpsellFunnelService(this._client.WithOptions(modifier));
    }

    public UpsellFunnelService(IDodoPaymentsClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new UpsellFunnelServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Create(
        UpsellFunnelCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Create(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Retrieve(
        UpsellFunnelRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> Retrieve(
        string id,
        UpsellFunnelRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Update(
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Update(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> Update(
        string id,
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnelListPage> List(
        UpsellFunnelListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.List(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Archive(
        UpsellFunnelArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Archive(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> Archive(
        string id,
        UpsellFunnelArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Publish(
        UpsellFunnelPublishParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Publish(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> Publish(
        string id,
        UpsellFunnelPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Publish(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Restore(
        UpsellFunnelRestoreParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Restore(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> Restore(
        string id,
        UpsellFunnelRestoreParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Restore(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellProductOptions> RetrieveProductOptions(
        UpsellFunnelRetrieveProductOptionsParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.RetrieveProductOptions(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<UpsellReport> RetrieveReport(
        UpsellFunnelRetrieveReportParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.RetrieveReport(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellReport> RetrieveReport(
        string id,
        UpsellFunnelRetrieveReportParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.RetrieveReport(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> Unpublish(
        UpsellFunnelUnpublishParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Unpublish(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> Unpublish(
        string id,
        UpsellFunnelUnpublishParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Unpublish(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<UpsellFunnel> UpdateDraft(
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.UpdateDraft(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<UpsellFunnel> UpdateDraft(
        string id,
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.UpdateDraft(parameters with { ID = id }, cancellationToken);
    }
}

/// <inheritdoc/>
public sealed class UpsellFunnelServiceWithRawResponse : IUpsellFunnelServiceWithRawResponse
{
    readonly IDodoPaymentsClientWithRawResponse _client;

    /// <inheritdoc/>
    public IUpsellFunnelServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new UpsellFunnelServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public UpsellFunnelServiceWithRawResponse(IDodoPaymentsClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Create(
        UpsellFunnelCreateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        HttpRequest<UpsellFunnelCreateParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Retrieve(
        UpsellFunnelRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> Retrieve(
        string id,
        UpsellFunnelRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Update(
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelUpdateParams> request = new()
        {
            Method = DodoPaymentsClientWithRawResponse.PatchMethod,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> Update(
        string id,
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.Update(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnelListPage>> List(
        UpsellFunnelListParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<UpsellFunnelListParams> request = new()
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
                    .Deserialize<UpsellFunnelListPageResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    page.Validate();
                }
                return new UpsellFunnelListPage(this, parameters, page);
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Archive(
        UpsellFunnelArchiveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelArchiveParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> Archive(
        string id,
        UpsellFunnelArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Archive(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Publish(
        UpsellFunnelPublishParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelPublishParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> Publish(
        string id,
        UpsellFunnelPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Publish(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Restore(
        UpsellFunnelRestoreParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelRestoreParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> Restore(
        string id,
        UpsellFunnelRestoreParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Restore(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellProductOptions>> RetrieveProductOptions(
        UpsellFunnelRetrieveProductOptionsParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        HttpRequest<UpsellFunnelRetrieveProductOptionsParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellProductOptions = await response
                    .Deserialize<UpsellProductOptions>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellProductOptions.Validate();
                }
                return upsellProductOptions;
            }
        );
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellReport>> RetrieveReport(
        UpsellFunnelRetrieveReportParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelRetrieveReportParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellReport = await response
                    .Deserialize<UpsellReport>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellReport.Validate();
                }
                return upsellReport;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellReport>> RetrieveReport(
        string id,
        UpsellFunnelRetrieveReportParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.RetrieveReport(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> Unpublish(
        UpsellFunnelUnpublishParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelUnpublishParams> request = new()
        {
            Method = HttpMethod.Post,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> Unpublish(
        string id,
        UpsellFunnelUnpublishParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Unpublish(parameters with { ID = id }, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<UpsellFunnel>> UpdateDraft(
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (parameters.ID == null)
        {
            throw new DodoPaymentsInvalidDataException("'parameters.ID' cannot be null");
        }

        HttpRequest<UpsellFunnelUpdateDraftParams> request = new()
        {
            Method = HttpMethod.Put,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var upsellFunnel = await response
                    .Deserialize<UpsellFunnel>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    upsellFunnel.Validate();
                }
                return upsellFunnel;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<UpsellFunnel>> UpdateDraft(
        string id,
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        return this.UpdateDraft(parameters with { ID = id }, cancellationToken);
    }
}
