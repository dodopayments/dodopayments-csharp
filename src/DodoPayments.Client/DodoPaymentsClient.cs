using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Services;

namespace DodoPayments.Client;

/// <inheritdoc/>
public sealed class DodoPaymentsClient : IDodoPaymentsClient
{
    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string BearerToken
    {
        get { return this._options.BearerToken; }
        init { this._options.BearerToken = value; }
    }

    /// <inheritdoc/>
    public string? WebhookKey
    {
        get { return this._options.WebhookKey; }
        init { this._options.WebhookKey = value; }
    }

    /// <inheritdoc/>
    public WorkloadIdentityOptions? WorkloadIdentity
    {
        get { return this._options.WorkloadIdentity; }
        init { this._options.WorkloadIdentity = value; }
    }

    readonly Lazy<IDodoPaymentsClientWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IDodoPaymentsClientWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    /// <inheritdoc/>
    public IDodoPaymentsClient WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new DodoPaymentsClient(modifier(this._options with { OwnsHttpClient = false }));
    }

    readonly Lazy<ICheckoutSessionService> _checkoutSessions;
    public ICheckoutSessionService CheckoutSessions
    {
        get { return _checkoutSessions.Value; }
    }

    readonly Lazy<IPaymentService> _payments;
    public IPaymentService Payments
    {
        get { return _payments.Value; }
    }

    readonly Lazy<ISubscriptionService> _subscriptions;
    public ISubscriptionService Subscriptions
    {
        get { return _subscriptions.Value; }
    }

    readonly Lazy<IInvoiceService> _invoices;
    public IInvoiceService Invoices
    {
        get { return _invoices.Value; }
    }

    readonly Lazy<ILicenseService> _licenses;
    public ILicenseService Licenses
    {
        get { return _licenses.Value; }
    }

    readonly Lazy<ILicenseKeyService> _licenseKeys;
    public ILicenseKeyService LicenseKeys
    {
        get { return _licenseKeys.Value; }
    }

    readonly Lazy<ILicenseKeyInstanceService> _licenseKeyInstances;
    public ILicenseKeyInstanceService LicenseKeyInstances
    {
        get { return _licenseKeyInstances.Value; }
    }

    readonly Lazy<ICustomerService> _customers;
    public ICustomerService Customers
    {
        get { return _customers.Value; }
    }

    readonly Lazy<IBlocklistService> _blocklist;
    public IBlocklistService Blocklist
    {
        get { return _blocklist.Value; }
    }

    readonly Lazy<IRefundService> _refunds;
    public IRefundService Refunds
    {
        get { return _refunds.Value; }
    }

    readonly Lazy<IDisputeService> _disputes;
    public IDisputeService Disputes
    {
        get { return _disputes.Value; }
    }

    readonly Lazy<IPayoutService> _payouts;
    public IPayoutService Payouts
    {
        get { return _payouts.Value; }
    }

    readonly Lazy<IProductService> _products;
    public IProductService Products
    {
        get { return _products.Value; }
    }

    readonly Lazy<IMiscService> _misc;
    public IMiscService Misc
    {
        get { return _misc.Value; }
    }

    readonly Lazy<IDiscountService> _discounts;
    public IDiscountService Discounts
    {
        get { return _discounts.Value; }
    }

    readonly Lazy<IAddonService> _addons;
    public IAddonService Addons
    {
        get { return _addons.Value; }
    }

    readonly Lazy<IBrandService> _brands;
    public IBrandService Brands
    {
        get { return _brands.Value; }
    }

    readonly Lazy<IWebhookService> _webhooks;
    public IWebhookService Webhooks
    {
        get { return _webhooks.Value; }
    }

    readonly Lazy<IWebhookEventService> _webhookEvents;
    public IWebhookEventService WebhookEvents
    {
        get { return _webhookEvents.Value; }
    }

    readonly Lazy<IUsageEventService> _usageEvents;
    public IUsageEventService UsageEvents
    {
        get { return _usageEvents.Value; }
    }

    readonly Lazy<IMeterService> _meters;
    public IMeterService Meters
    {
        get { return _meters.Value; }
    }

    readonly Lazy<IBalanceService> _balances;
    public IBalanceService Balances
    {
        get { return _balances.Value; }
    }

    readonly Lazy<ICreditEntitlementService> _creditEntitlements;
    public ICreditEntitlementService CreditEntitlements
    {
        get { return _creditEntitlements.Value; }
    }

    readonly Lazy<IEntitlementService> _entitlements;
    public IEntitlementService Entitlements
    {
        get { return _entitlements.Value; }
    }

    readonly Lazy<IProductCollectionService> _productCollections;
    public IProductCollectionService ProductCollections
    {
        get { return _productCollections.Value; }
    }

    readonly Lazy<IModerationService> _moderation;
    public IModerationService Moderation
    {
        get { return _moderation.Value; }
    }

    readonly Lazy<IAppInstallationService> _appInstallation;
    public IAppInstallationService AppInstallation
    {
        get { return _appInstallation.Value; }
    }

    readonly Lazy<IAuditLogService> _auditLogs;
    public IAuditLogService AuditLogs
    {
        get { return _auditLogs.Value; }
    }

    readonly Lazy<ISecurityHistoryService> _securityHistory;
    public ISecurityHistoryService SecurityHistory
    {
        get { return _securityHistory.Value; }
    }

    readonly Lazy<IMeService> _me;
    public IMeService Me
    {
        get { return _me.Value; }
    }

    public void Dispose()
    {
        if (this._options.OwnsHttpClient)
        {
            this.HttpClient.Dispose();
        }
    }

    /// <inheritdoc/>
    public Task RevokeWorkloadIdentityToken(CancellationToken cancellationToken = default)
    {
        return new DodoPaymentsClientWithRawResponse(this._options).RevokeWorkloadIdentityToken(
            cancellationToken
        );
    }

    public DodoPaymentsClient()
    {
        _options = new();

        _withRawResponse = new(() =>
            new DodoPaymentsClientWithRawResponse(this._options with { OwnsHttpClient = false })
        );
        _checkoutSessions = new(() => new CheckoutSessionService(this));
        _payments = new(() => new PaymentService(this));
        _subscriptions = new(() => new SubscriptionService(this));
        _invoices = new(() => new InvoiceService(this));
        _licenses = new(() => new LicenseService(this));
        _licenseKeys = new(() => new LicenseKeyService(this));
        _licenseKeyInstances = new(() => new LicenseKeyInstanceService(this));
        _customers = new(() => new CustomerService(this));
        _blocklist = new(() => new BlocklistService(this));
        _refunds = new(() => new RefundService(this));
        _disputes = new(() => new DisputeService(this));
        _payouts = new(() => new PayoutService(this));
        _products = new(() => new ProductService(this));
        _misc = new(() => new MiscService(this));
        _discounts = new(() => new DiscountService(this));
        _addons = new(() => new AddonService(this));
        _brands = new(() => new BrandService(this));
        _webhooks = new(() => new WebhookService(this));
        _webhookEvents = new(() => new WebhookEventService(this));
        _usageEvents = new(() => new UsageEventService(this));
        _meters = new(() => new MeterService(this));
        _balances = new(() => new BalanceService(this));
        _creditEntitlements = new(() => new CreditEntitlementService(this));
        _entitlements = new(() => new EntitlementService(this));
        _productCollections = new(() => new ProductCollectionService(this));
        _moderation = new(() => new ModerationService(this));
        _appInstallation = new(() => new AppInstallationService(this));
        _auditLogs = new(() => new AuditLogService(this));
        _securityHistory = new(() => new SecurityHistoryService(this));
        _me = new(() => new MeService(this));
    }

    public DodoPaymentsClient(ClientOptions options)
        : this()
    {
        _options = options;
    }
}

/// <inheritdoc/>
public sealed class DodoPaymentsClientWithRawResponse : IDodoPaymentsClientWithRawResponse
{
#if NET
    static readonly Random Random = Random.Shared;
#else
    static readonly ThreadLocal<Random> _threadLocalRandom = new(() => new Random());

    static Random Random
    {
        get { return _threadLocalRandom.Value!; }
    }
#endif

    internal static HttpMethod PatchMethod = new("PATCH");

    readonly ClientOptions _options;

    /// <inheritdoc/>
    public HttpClient HttpClient
    {
        get { return this._options.HttpClient; }
        init { this._options.HttpClient = value; }
    }

    /// <inheritdoc/>
    public string BaseUrl
    {
        get { return this._options.BaseUrl; }
        init { this._options.BaseUrl = value; }
    }

    /// <inheritdoc/>
    public bool ResponseValidation
    {
        get { return this._options.ResponseValidation; }
        init { this._options.ResponseValidation = value; }
    }

    /// <inheritdoc/>
    public int? MaxRetries
    {
        get { return this._options.MaxRetries; }
        init { this._options.MaxRetries = value; }
    }

    /// <inheritdoc/>
    public TimeSpan? Timeout
    {
        get { return this._options.Timeout; }
        init { this._options.Timeout = value; }
    }

    /// <inheritdoc/>
    public string BearerToken
    {
        get { return this._options.BearerToken; }
        init { this._options.BearerToken = value; }
    }

    /// <inheritdoc/>
    public string? WebhookKey
    {
        get { return this._options.WebhookKey; }
        init { this._options.WebhookKey = value; }
    }

    /// <inheritdoc/>
    public WorkloadIdentityOptions? WorkloadIdentity
    {
        get { return this._options.WorkloadIdentity; }
        init { this._options.WorkloadIdentity = value; }
    }

    /// <inheritdoc/>
    public IDodoPaymentsClientWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new DodoPaymentsClientWithRawResponse(
            modifier(this._options with { OwnsHttpClient = false })
        );
    }

    readonly Lazy<ICheckoutSessionServiceWithRawResponse> _checkoutSessions;
    public ICheckoutSessionServiceWithRawResponse CheckoutSessions
    {
        get { return _checkoutSessions.Value; }
    }

    readonly Lazy<IPaymentServiceWithRawResponse> _payments;
    public IPaymentServiceWithRawResponse Payments
    {
        get { return _payments.Value; }
    }

    readonly Lazy<ISubscriptionServiceWithRawResponse> _subscriptions;
    public ISubscriptionServiceWithRawResponse Subscriptions
    {
        get { return _subscriptions.Value; }
    }

    readonly Lazy<IInvoiceServiceWithRawResponse> _invoices;
    public IInvoiceServiceWithRawResponse Invoices
    {
        get { return _invoices.Value; }
    }

    readonly Lazy<ILicenseServiceWithRawResponse> _licenses;
    public ILicenseServiceWithRawResponse Licenses
    {
        get { return _licenses.Value; }
    }

    readonly Lazy<ILicenseKeyServiceWithRawResponse> _licenseKeys;
    public ILicenseKeyServiceWithRawResponse LicenseKeys
    {
        get { return _licenseKeys.Value; }
    }

    readonly Lazy<ILicenseKeyInstanceServiceWithRawResponse> _licenseKeyInstances;
    public ILicenseKeyInstanceServiceWithRawResponse LicenseKeyInstances
    {
        get { return _licenseKeyInstances.Value; }
    }

    readonly Lazy<ICustomerServiceWithRawResponse> _customers;
    public ICustomerServiceWithRawResponse Customers
    {
        get { return _customers.Value; }
    }

    readonly Lazy<IBlocklistServiceWithRawResponse> _blocklist;
    public IBlocklistServiceWithRawResponse Blocklist
    {
        get { return _blocklist.Value; }
    }

    readonly Lazy<IRefundServiceWithRawResponse> _refunds;
    public IRefundServiceWithRawResponse Refunds
    {
        get { return _refunds.Value; }
    }

    readonly Lazy<IDisputeServiceWithRawResponse> _disputes;
    public IDisputeServiceWithRawResponse Disputes
    {
        get { return _disputes.Value; }
    }

    readonly Lazy<IPayoutServiceWithRawResponse> _payouts;
    public IPayoutServiceWithRawResponse Payouts
    {
        get { return _payouts.Value; }
    }

    readonly Lazy<IProductServiceWithRawResponse> _products;
    public IProductServiceWithRawResponse Products
    {
        get { return _products.Value; }
    }

    readonly Lazy<IMiscServiceWithRawResponse> _misc;
    public IMiscServiceWithRawResponse Misc
    {
        get { return _misc.Value; }
    }

    readonly Lazy<IDiscountServiceWithRawResponse> _discounts;
    public IDiscountServiceWithRawResponse Discounts
    {
        get { return _discounts.Value; }
    }

    readonly Lazy<IAddonServiceWithRawResponse> _addons;
    public IAddonServiceWithRawResponse Addons
    {
        get { return _addons.Value; }
    }

    readonly Lazy<IBrandServiceWithRawResponse> _brands;
    public IBrandServiceWithRawResponse Brands
    {
        get { return _brands.Value; }
    }

    readonly Lazy<IWebhookServiceWithRawResponse> _webhooks;
    public IWebhookServiceWithRawResponse Webhooks
    {
        get { return _webhooks.Value; }
    }

    readonly Lazy<IWebhookEventServiceWithRawResponse> _webhookEvents;
    public IWebhookEventServiceWithRawResponse WebhookEvents
    {
        get { return _webhookEvents.Value; }
    }

    readonly Lazy<IUsageEventServiceWithRawResponse> _usageEvents;
    public IUsageEventServiceWithRawResponse UsageEvents
    {
        get { return _usageEvents.Value; }
    }

    readonly Lazy<IMeterServiceWithRawResponse> _meters;
    public IMeterServiceWithRawResponse Meters
    {
        get { return _meters.Value; }
    }

    readonly Lazy<IBalanceServiceWithRawResponse> _balances;
    public IBalanceServiceWithRawResponse Balances
    {
        get { return _balances.Value; }
    }

    readonly Lazy<ICreditEntitlementServiceWithRawResponse> _creditEntitlements;
    public ICreditEntitlementServiceWithRawResponse CreditEntitlements
    {
        get { return _creditEntitlements.Value; }
    }

    readonly Lazy<IEntitlementServiceWithRawResponse> _entitlements;
    public IEntitlementServiceWithRawResponse Entitlements
    {
        get { return _entitlements.Value; }
    }

    readonly Lazy<IProductCollectionServiceWithRawResponse> _productCollections;
    public IProductCollectionServiceWithRawResponse ProductCollections
    {
        get { return _productCollections.Value; }
    }

    readonly Lazy<IModerationServiceWithRawResponse> _moderation;
    public IModerationServiceWithRawResponse Moderation
    {
        get { return _moderation.Value; }
    }

    readonly Lazy<IAppInstallationServiceWithRawResponse> _appInstallation;
    public IAppInstallationServiceWithRawResponse AppInstallation
    {
        get { return _appInstallation.Value; }
    }

    readonly Lazy<IAuditLogServiceWithRawResponse> _auditLogs;
    public IAuditLogServiceWithRawResponse AuditLogs
    {
        get { return _auditLogs.Value; }
    }

    readonly Lazy<ISecurityHistoryServiceWithRawResponse> _securityHistory;
    public ISecurityHistoryServiceWithRawResponse SecurityHistory
    {
        get { return _securityHistory.Value; }
    }

    readonly Lazy<IMeServiceWithRawResponse> _me;
    public IMeServiceWithRawResponse Me
    {
        get { return _me.Value; }
    }

    /// <inheritdoc/>
    public async Task<HttpResponse> Execute<T>(
        HttpRequest<T> request,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        // A call keeps its key when it is sent again with a new access token.
        var idempotencyHeaderValue = NewIdempotencyHeaderValue();
        var workloadIdentity = this._options.ResolvedWorkloadIdentity;
        if (workloadIdentity == null)
        {
            return await this.ExecuteWithRetries(
                    request,
                    null,
                    true,
                    idempotencyHeaderValue,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }

        var accessToken = await workloadIdentity
            .Cache.GetAccessToken(workloadIdentity, this._options, cancellationToken)
            .ConfigureAwait(false);
        try
        {
            return await this.ExecuteWithRetries(
                    request,
                    accessToken,
                    true,
                    idempotencyHeaderValue,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (DodoPaymentsUnauthorizedException)
        {
            // The access token can stop working before it expires. Exchange again and retry once.
            workloadIdentity.Cache.Invalidate(accessToken);
        }
        accessToken = await workloadIdentity
            .Cache.GetAccessToken(workloadIdentity, this._options, cancellationToken)
            .ConfigureAwait(false);
        return await this.ExecuteWithRetries(
                request,
                accessToken,
                true,
                idempotencyHeaderValue,
                cancellationToken
            )
            .ConfigureAwait(false);
    }

    internal static string NewIdempotencyHeaderValue() =>
        string.Format("stainless-csharp-retry-{0}", Guid.NewGuid());

    internal async Task<HttpResponse> ExecuteWithRetries<T>(
        HttpRequest<T> request,
        string? accessToken,
        bool retryClientErrors,
        string idempotencyHeaderValue,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        var maxRetries = this.MaxRetries ?? ClientOptions.DefaultMaxRetries;
        var retries = 0;
        while (true)
        {
            HttpResponse? response = null;
            try
            {
                response = await ExecuteOnce(
                        request,
                        retries,
                        accessToken,
                        idempotencyHeaderValue,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                if (++retries > maxRetries || !ShouldRetry(e))
                {
                    throw;
                }
            }

            if (
                response != null
                && (
                    ++retries > maxRetries
                    || !ShouldRetry(response)
                    || (
                        !retryClientErrors
                        && (int)response.StatusCode < 500
                        && (int)response.StatusCode != 429
                    )
                )
            )
            {
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                try
                {
                    var exception = DodoPaymentsExceptionFactory.CreateApiException(
                        response.StatusCode,
                        await response.ReadAsString(cancellationToken).ConfigureAwait(false)
                    );
                    exception.Headers = response.RawMessage.Headers;
                    throw exception;
                }
                finally
                {
                    response.Dispose();
                }
            }

            var backoff = ComputeRetryBackoff(retries, response);
            response?.Dispose();
            await Task.Delay(backoff, cancellationToken).ConfigureAwait(false);
        }
    }

    async Task<HttpResponse> ExecuteOnce<T>(
        HttpRequest<T> request,
        int retryCount,
        string? accessToken,
        string idempotencyHeaderValue,
        CancellationToken cancellationToken = default
    )
        where T : ParamsBase
    {
        using HttpRequestMessage requestMessage = new(
            request.Method,
            request.Params.Url(this._options)
        )
        {
            Content = request.Params.BodyContent(),
        };
        request.Params.AddHeadersToRequest(requestMessage, this._options);
        if (accessToken != null)
        {
            requestMessage.Headers.Remove("Authorization");
            ParamsBase.AddHeader(
                requestMessage,
                "Authorization",
                string.Format("Bearer {0}", accessToken)
            );
        }
        if (!requestMessage.Headers.Contains("x-stainless-retry-count"))
        {
            requestMessage.Headers.Add("x-stainless-retry-count", retryCount.ToString());
        }
        if (!requestMessage.Headers.Contains("X-Idempotency-Key"))
        {
            requestMessage.Headers.Add("X-Idempotency-Key", idempotencyHeaderValue);
        }
        var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        try
        {
            timeoutSource.CancelAfter(this.Timeout ?? ClientOptions.DefaultTimeout);
            var responseMessage = await this
                .HttpClient.SendAsync(
                    requestMessage,
                    HttpCompletionOption.ResponseHeadersRead,
                    timeoutSource.Token
                )
                .ConfigureAwait(false);
            return new()
            {
                RawMessage = responseMessage,
                CancellationToken = timeoutSource.Token,
                TimeoutSource = timeoutSource,
                CallerToken = cancellationToken,
            };
        }
        catch (Exception e)
        {
            timeoutSource.Dispose();
            if (
                e is HttpRequestException
                || (e is OperationCanceledException && !cancellationToken.IsCancellationRequested)
            )
            {
                throw DodoPaymentsIOException.From(e);
            }
            throw;
        }
    }

    internal static TimeSpan ComputeRetryBackoff(int retries, HttpResponse? response)
    {
        TimeSpan? apiBackoff = ParseRetryAfterMsHeader(response) ?? ParseRetryAfterHeader(response);
        if (apiBackoff != null)
        {
            // If the API asks us to wait a certain amount of time (and it's a reasonable amount), then just
            // do what it says.
            return (TimeSpan)apiBackoff;
        }

        // Apply exponential backoff, but not more than the max.
        var backoffSeconds = Math.Min(0.5 * Math.Pow(2.0, retries - 1), 8.0);
        var jitter = 1.0 - 0.25 * Random.NextDouble();
        return TimeSpan.FromSeconds(backoffSeconds * jitter);
    }

    static TimeSpan? ParseRetryAfterMsHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After-Ms", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        return
            double.TryParse(
                headerValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var retryAfterMs
            ) && retryAfterMs is >= 0 and <= 60_000
            ? TimeSpan.FromMilliseconds(retryAfterMs)
            : null;
    }

    static TimeSpan? ParseRetryAfterHeader(HttpResponse? response)
    {
        IEnumerable<string>? headerValues = null;
        response?.TryGetHeaderValues("Retry-After", out headerValues);
        var headerValue = headerValues == null ? null : Enumerable.FirstOrDefault(headerValues);
        if (headerValue == null)
        {
            return null;
        }

        if (
            !double.TryParse(
                headerValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var retryAfterSeconds
            )
        )
        {
            if (
                !DateTimeOffset.TryParse(
                    headerValue,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal,
                    out var retryAfterDate
                )
            )
            {
                return null;
            }
            retryAfterSeconds = (retryAfterDate - DateTimeOffset.UtcNow).TotalSeconds;
        }

        return retryAfterSeconds is >= 0 and <= 60 ? TimeSpan.FromSeconds(retryAfterSeconds) : null;
    }

    static bool ShouldRetry(HttpResponse response)
    {
        if (
            response.TryGetHeaderValues("X-Should-Retry", out var headerValues)
            && bool.TryParse(Enumerable.FirstOrDefault(headerValues), out var shouldRetry)
        )
        {
            // If the server explicitly says whether to retry, then we obey.
            return shouldRetry;
        }

        return (int)response.StatusCode switch
        {
            // Retry on request timeouts
            408
            or
            // Retry on lock timeouts
            409
            or
            // Retry on rate limits
            429
            or
            // Retry internal errors
            >= 500 => true,
            _ => false,
        };
    }

    internal async Task RevokeWorkloadIdentityToken(CancellationToken cancellationToken = default)
    {
        var workloadIdentity = this._options.ResolvedWorkloadIdentity;
        var accessToken = workloadIdentity?.Cache.CachedAccessToken;
        if (workloadIdentity == null || accessToken == null)
        {
            return;
        }

        try
        {
            using var response = await this.ExecuteWithRetries(
                    new HttpRequest<WorkloadIdentityParams>
                    {
                        Method = HttpMethod.Post,
                        Params = new() { Path = WorkloadIdentityOptions.RevokePath },
                    },
                    accessToken,
                    false,
                    NewIdempotencyHeaderValue(),
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        finally
        {
            workloadIdentity.Cache.Invalidate(accessToken);
        }
    }

    static bool ShouldRetry(Exception e)
    {
        return e is IOException || e is DodoPaymentsIOException;
    }

    public void Dispose()
    {
        if (this._options.OwnsHttpClient)
        {
            this.HttpClient.Dispose();
        }
    }

    public DodoPaymentsClientWithRawResponse()
    {
        _options = new();

        _checkoutSessions = new(() => new CheckoutSessionServiceWithRawResponse(this));
        _payments = new(() => new PaymentServiceWithRawResponse(this));
        _subscriptions = new(() => new SubscriptionServiceWithRawResponse(this));
        _invoices = new(() => new InvoiceServiceWithRawResponse(this));
        _licenses = new(() => new LicenseServiceWithRawResponse(this));
        _licenseKeys = new(() => new LicenseKeyServiceWithRawResponse(this));
        _licenseKeyInstances = new(() => new LicenseKeyInstanceServiceWithRawResponse(this));
        _customers = new(() => new CustomerServiceWithRawResponse(this));
        _blocklist = new(() => new BlocklistServiceWithRawResponse(this));
        _refunds = new(() => new RefundServiceWithRawResponse(this));
        _disputes = new(() => new DisputeServiceWithRawResponse(this));
        _payouts = new(() => new PayoutServiceWithRawResponse(this));
        _products = new(() => new ProductServiceWithRawResponse(this));
        _misc = new(() => new MiscServiceWithRawResponse(this));
        _discounts = new(() => new DiscountServiceWithRawResponse(this));
        _addons = new(() => new AddonServiceWithRawResponse(this));
        _brands = new(() => new BrandServiceWithRawResponse(this));
        _webhooks = new(() => new WebhookServiceWithRawResponse(this));
        _webhookEvents = new(() => new WebhookEventServiceWithRawResponse(this));
        _usageEvents = new(() => new UsageEventServiceWithRawResponse(this));
        _meters = new(() => new MeterServiceWithRawResponse(this));
        _balances = new(() => new BalanceServiceWithRawResponse(this));
        _creditEntitlements = new(() => new CreditEntitlementServiceWithRawResponse(this));
        _entitlements = new(() => new EntitlementServiceWithRawResponse(this));
        _productCollections = new(() => new ProductCollectionServiceWithRawResponse(this));
        _moderation = new(() => new ModerationServiceWithRawResponse(this));
        _appInstallation = new(() => new AppInstallationServiceWithRawResponse(this));
        _auditLogs = new(() => new AuditLogServiceWithRawResponse(this));
        _securityHistory = new(() => new SecurityHistoryServiceWithRawResponse(this));
        _me = new(() => new MeServiceWithRawResponse(this));
    }

    public DodoPaymentsClientWithRawResponse(ClientOptions options)
        : this()
    {
        _options = options;
    }
}
