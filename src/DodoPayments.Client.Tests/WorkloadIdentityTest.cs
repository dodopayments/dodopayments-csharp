using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using Moq;
using Moq.Protected;

namespace DodoPayments.Client.Tests;

// The environment belongs to the whole process, so this test does not run next to others.
[CollectionDefinition(nameof(WorkloadIdentityEnvironmentTest), DisableParallelization = true)]
[Collection(nameof(WorkloadIdentityEnvironmentTest))]
public class WorkloadIdentityEnvironmentTest
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("My Bearer Token", false)]
    public void EmptyApiKey_IsNotSet(string? apiKey, bool usesWorkloadIdentity)
    {
        var tokenFileEnv = "DODO_PAYMENTS_IDENTITY_TOKEN_FILE";
        string[] names =
        [
            "DODO_PAYMENTS_API_KEY",
            "DODO_PAYMENTS_IDENTITY_PROVIDER_ID",
            tokenFileEnv,
        ];
        string?[] values = [apiKey, "wip_test", "token.jwt"];
        string?[] before = [.. names.Select(Environment.GetEnvironmentVariable)];
        try
        {
            for (var i = 0; i < names.Length; i++)
            {
                Environment.SetEnvironmentVariable(names[i], values[i]);
            }

            Assert.Equal(usesWorkloadIdentity, WorkloadIdentityOptions.FromEnvironment() != null);
        }
        finally
        {
            for (var i = 0; i < names.Length; i++)
            {
                Environment.SetEnvironmentVariable(names[i], before[i]);
            }
        }
    }
}

public class WorkloadIdentityTest
{
    const string SubjectToken = "test-subject-token";

    const string IdentityProviderID = "wip_test";

    record class ApiParams : ParamsBase
    {
        public string? IdempotencyKey { get; init; }

        internal override void AddHeadersToRequest(
            HttpRequestMessage request,
            ClientOptions options
        )
        {
            ParamsBase.AddDefaultHeaders(request, options);
            if (this.IdempotencyKey != null)
            {
                request.Headers.Add("X-Idempotency-Key", this.IdempotencyKey);
            }
        }

        public override Uri Url(ClientOptions options)
        {
            return new Uri(options.BaseUrl.TrimEnd('/') + "/payments");
        }
    }

    sealed class RecordedRequest
    {
        public RecordedRequest(
            string path,
            string? authorization,
            string idempotencyKey,
            string? body
        )
        {
            Path = path;
            Authorization = authorization;
            IdempotencyKey = idempotencyKey;
            Body = body;
        }

        public string Path { get; }

        public string? Authorization { get; }

        public string IdempotencyKey { get; }

        public string? Body { get; }
    }

    sealed class FakeApi
    {
        public ConcurrentQueue<RecordedRequest> Requests { get; } = new();

        public int ExpiresIn { get; set; } = 3600;

        public string AccessTokenSuffix { get; set; } = "";

        public TimeSpan ExchangeDelay { get; set; } = TimeSpan.Zero;

        public Func<int, HttpStatusCode> ExchangeStatus { get; set; } = _ => HttpStatusCode.OK;

        public string ExchangeErrorBody { get; set; } = "";

        public Func<int, HttpStatusCode> ApiStatus { get; set; } = _ => HttpStatusCode.OK;

        int _exchanges = 0;

        int _apiCalls = 0;

        public RecordedRequest[] Exchanges
        {
            get { return [.. Requests.Where(r => r.Path == "/workload-identity/token")]; }
        }

        public RecordedRequest[] ApiCalls
        {
            get { return [.. Requests.Where(r => r.Path == "/payments")]; }
        }

        public RecordedRequest[] Revokes
        {
            get { return [.. Requests.Where(r => r.Path == "/workload-identity/token/revoke")]; }
        }

        public HttpClient HttpClient()
        {
            var handlerMock = new Mock<HttpMessageHandler>();
            handlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .Returns<HttpRequestMessage, CancellationToken>((request, _) => Handle(request));
            return new HttpClient(handlerMock.Object);
        }

        async Task<HttpResponseMessage> Handle(HttpRequestMessage request)
        {
            var path = request.RequestUri!.AbsolutePath;
            var authorization = request.Headers.Authorization?.ToString();
            var body =
                request.Content == null
                    ? null
                    : await request.Content.ReadAsStringAsync().ConfigureAwait(false);
            var idempotencyKey = request.Headers.GetValues("X-Idempotency-Key").Single();
            Requests.Enqueue(new(path, authorization, idempotencyKey, body));

            switch (path)
            {
                case "/workload-identity/token":
                    var exchange = Interlocked.Increment(ref _exchanges);
                    await Task.Delay(ExchangeDelay).ConfigureAwait(false);
                    if (ExchangeStatus(exchange) != HttpStatusCode.OK)
                    {
                        return new()
                        {
                            StatusCode = ExchangeStatus(exchange),
                            Content = new StringContent(ExchangeErrorBody),
                        };
                    }
                    var expiresAt = DateTimeOffset.UtcNow.AddSeconds(ExpiresIn).ToString("o");
                    return new()
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(
                            $"{{\"access_token\":\"access-token-{exchange}{AccessTokenSuffix}\",\"issued_token_type\":\"urn:ietf:params:oauth:token-type:access_token\",\"token_type\":\"Bearer\",\"expires_in\":{ExpiresIn},\"expires_at\":\"{expiresAt}\",\"scope\":\"payments:read\"}}"
                        ),
                    };
                case "/workload-identity/token/revoke":
                    return new() { StatusCode = HttpStatusCode.NoContent };
                default:
                    var call = Interlocked.Increment(ref _apiCalls);
                    return new()
                    {
                        StatusCode = ApiStatus(call),
                        Content = new StringContent("{}"),
                    };
            }
        }

        public DodoPaymentsClient Client()
        {
            return new()
            {
                HttpClient = HttpClient(),
                BaseUrl = "http://localhost",
                WorkloadIdentity = new()
                {
                    IdentityProviderID = IdentityProviderID,
                    Provider = WorkloadIdentityProviders.Static(SubjectToken),
                },
            };
        }
    }

    static Task<HttpResponse> CallApi(
        DodoPaymentsClient client,
        CancellationToken cancellationToken,
        string? idempotencyKey = null
    )
    {
        return client.WithRawResponse.Execute(
            new HttpRequest<ApiParams>
            {
                Method = HttpMethod.Get,
                Params = new() { IdempotencyKey = idempotencyKey },
            },
            cancellationToken
        );
    }

    [Fact]
    public async Task Exchange_ThenApiCallSendsAccessToken()
    {
        var api = new FakeApi();
        var client = api.Client();

        using var response = await CallApi(client, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var exchange = Assert.Single(api.Exchanges);
        Assert.Null(exchange.Authorization);
        Assert.Equal(
            "{\"grant_type\":\"urn:ietf:params:oauth:grant-type:token-exchange\",\"subject_token_type\":\"urn:ietf:params:oauth:token-type:jwt\",\"subject_token\":\"test-subject-token\",\"identity_provider_id\":\"wip_test\"}",
            exchange.Body
        );
        Assert.Equal("Bearer access-token-1", Assert.Single(api.ApiCalls).Authorization);
    }

    [Fact]
    public async Task ConcurrentCalls_ShareOneExchange()
    {
        var api = new FakeApi { ExchangeDelay = TimeSpan.FromMilliseconds(200) };
        var client = api.Client();

        var responses = await Task.WhenAll(
            CallApi(client, TestContext.Current.CancellationToken),
            CallApi(client, TestContext.Current.CancellationToken)
        );

        foreach (var response in responses)
        {
            response.Dispose();
        }
        Assert.Single(api.Exchanges);
        Assert.All(api.ApiCalls, call => Assert.Equal("Bearer access-token-1", call.Authorization));
        Assert.Equal(2, api.ApiCalls.Length);
    }

    [Fact]
    public async Task TokenWithFiveMinutesOrLessLeft_IsExchangedAgain()
    {
        var api = new FakeApi { ExpiresIn = 200 };
        var client = api.Client();

        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();
        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();

        Assert.Equal(2, api.Exchanges.Length);
        Assert.Equal("Bearer access-token-2", api.ApiCalls[1].Authorization);
    }

    [Fact]
    public async Task TokenWithMoreThanFiveMinutesLeft_IsReused()
    {
        var api = new FakeApi { ExpiresIn = 3600 };
        var client = api.Client();

        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();
        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();

        Assert.Single(api.Exchanges);
        Assert.All(api.ApiCalls, call => Assert.Equal("Bearer access-token-1", call.Authorization));
    }

    [Fact]
    public async Task ApiUnauthorized_ExchangesAgainAndRetriesOnce()
    {
        var api = new FakeApi
        {
            ApiStatus = call => call == 1 ? HttpStatusCode.Unauthorized : HttpStatusCode.OK,
        };
        var client = api.Client();

        using var response = await CallApi(client, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, api.Exchanges.Length);
        Assert.Equal(2, api.ApiCalls.Length);
        Assert.Equal("Bearer access-token-1", api.ApiCalls[0].Authorization);
        Assert.Equal("Bearer access-token-2", api.ApiCalls[1].Authorization);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("my-key")]
    public async Task EachCall_KeepsItsIdempotencyKey(string? idempotencyKey)
    {
        var api = new FakeApi
        {
            ApiStatus = call =>
                call switch
                {
                    1 => HttpStatusCode.ServiceUnavailable,
                    2 => HttpStatusCode.Unauthorized,
                    _ => HttpStatusCode.OK,
                },
        };
        var client = api.Client();

        (await CallApi(client, TestContext.Current.CancellationToken, idempotencyKey)).Dispose();
        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();

        string[] keys = [.. api.ApiCalls.Select(call => call.IdempotencyKey)];
        Assert.Equal(4, keys.Length);
        Assert.Equal(idempotencyKey ?? keys[0], keys[0]);
        Assert.Equal(keys[0], keys[1]);
        Assert.Equal(keys[0], keys[2]);
        Assert.NotEqual(keys[0], keys[3]);
    }

    [Fact]
    public async Task ApiUnauthorizedTwice_SurfacesSecondUnauthorized()
    {
        var api = new FakeApi { ApiStatus = _ => HttpStatusCode.Unauthorized };
        var client = api.Client();

        await Assert.ThrowsAsync<DodoPaymentsUnauthorizedException>(() =>
            CallApi(client, TestContext.Current.CancellationToken)
        );

        Assert.Equal(2, api.Exchanges.Length);
        Assert.Equal(2, api.ApiCalls.Length);
    }

    [Fact]
    public void BearerTokenAndWorkloadIdentity_AreRejected()
    {
        var workloadIdentity = new WorkloadIdentityOptions
        {
            IdentityProviderID = IdentityProviderID,
            Provider = WorkloadIdentityProviders.Static(SubjectToken),
        };

        Assert.Throws<DodoPaymentsInvalidDataException>(() =>
            new DodoPaymentsClient
            {
                BearerToken = "My Bearer Token",
                WorkloadIdentity = workloadIdentity,
            }
        );
        Assert.Throws<DodoPaymentsInvalidDataException>(() =>
            new DodoPaymentsClient
            {
                WorkloadIdentity = workloadIdentity,
                BearerToken = "My Bearer Token",
            }
        );
    }

    [Fact]
    public async Task ExchangeInvalidGrant_ThrowsForbiddenWithDescription()
    {
        var api = new FakeApi
        {
            ExchangeStatus = _ => HttpStatusCode.Forbidden,
            ExchangeErrorBody =
                "{\"error\":\"invalid_grant\",\"error_description\":\"No mapping matches the token claims.\"}",
        };
        var client = api.Client();

        var exception = await Assert.ThrowsAsync<DodoPaymentsForbiddenException>(() =>
            CallApi(client, TestContext.Current.CancellationToken)
        );

        Assert.Contains("invalid_grant", exception.Message);
        Assert.Contains("No mapping matches the token claims.", exception.Message);
        Assert.Single(api.Exchanges);
        Assert.Empty(api.ApiCalls);
    }

    [Fact]
    public async Task ExchangeRateLimited_IsRetried()
    {
        var api = new FakeApi
        {
            ExchangeStatus = exchange => exchange == 1 ? (HttpStatusCode)429 : HttpStatusCode.OK,
        };
        var client = api.Client();

        using var response = await CallApi(client, TestContext.Current.CancellationToken);

        Assert.Equal(2, api.Exchanges.Length);
        Assert.Equal(api.Exchanges[0].IdempotencyKey, api.Exchanges[1].IdempotencyKey);
        Assert.Equal("Bearer access-token-2", Assert.Single(api.ApiCalls).Authorization);
    }

    [Fact]
    public async Task AccessTokenThatCannotBeSent_ThrowsWithoutTheValue()
    {
        var api = new FakeApi { AccessTokenSuffix = "\\n" };
        var client = api.Client();

        var exception = await Assert.ThrowsAsync<DodoPaymentsInvalidDataException>(() =>
            CallApi(client, TestContext.Current.CancellationToken)
        );

        Assert.Contains("Authorization", exception.Message);
        Assert.DoesNotContain("access-token", exception.ToString());
    }

    [Fact]
    public async Task Revoke_SendsAccessTokenAndClearsCache()
    {
        var api = new FakeApi();
        var client = api.Client();
        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();

        await client.RevokeWorkloadIdentityToken(TestContext.Current.CancellationToken);
        (await CallApi(client, TestContext.Current.CancellationToken)).Dispose();

        Assert.Equal("Bearer access-token-1", Assert.Single(api.Revokes).Authorization);
        Assert.Equal(2, api.Exchanges.Length);
        Assert.Equal("Bearer access-token-2", api.ApiCalls[1].Authorization);
    }

    [Fact]
    public async Task Revoke_WithoutCachedToken_SendsNoRequest()
    {
        var api = new FakeApi();
        var client = api.Client();

        await client.RevokeWorkloadIdentityToken(TestContext.Current.CancellationToken);

        Assert.Empty(api.Requests);
    }
}
