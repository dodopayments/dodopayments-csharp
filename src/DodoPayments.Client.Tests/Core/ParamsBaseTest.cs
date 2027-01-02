using System;
using System.Net.Http;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Tests.Core;

public class ParamsBaseTest
{
    record class HeaderParams : ParamsBase
    {
        public required string Name { get; init; }

        public required string Value { get; init; }

        internal override void AddHeadersToRequest(
            HttpRequestMessage request,
            ClientOptions _options
        )
        {
            ParamsBase.AddHeaderElementToRequest(
                request,
                this.Name,
                JsonSerializer.SerializeToElement(this.Value)
            );
        }

        public override Uri Url(ClientOptions _options)
        {
            return new Uri("http://localhost/something");
        }
    }

    [Theory]
    [InlineData("If-Match", "12")]
    [InlineData("If-Match", "\"12\"")]
    [InlineData("If-Modified-Since", "yesterday")]
    [InlineData("X-Custom", "a, b")]
    public void HeaderParam_IsSentAsGiven(string name, string value)
    {
        HttpRequestMessage request = new();

        new HeaderParams { Name = name, Value = value }.AddHeadersToRequest(request, new());

        Assert.Equal([value], request.Headers.GetValues(name));
    }

    [Theory]
    [InlineData("If-Match", "12\n")]
    [InlineData("X-Custom", "a\r\nX-Other: b")]
    [InlineData("Content-Type", "text/plain")]
    public void HeaderParamThatCannotBeSent_Throws(string name, string value)
    {
        HeaderParams parameters = new() { Name = name, Value = value };

        var exception = Assert.Throws<DodoPaymentsInvalidDataException>(() =>
            parameters.AddHeadersToRequest(new(), new())
        );

        Assert.Contains(name, exception.Message);
        Assert.DoesNotContain(value, exception.Message);
    }

    [Theory]
    [InlineData("a/b", "a%2Fb")]
    [InlineData("a%2Fb", "a%252Fb")]
    [InlineData("a?b#c", "a%3Fb%23c")]
    [InlineData("...", "...")]
    [InlineData(1.5, "1.5")]
    public void PathSegment_EscapesValue(object value, string expected)
    {
        Assert.Equal(expected, ParamsBase.PathSegment("ID", value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    public void PathSegmentWithoutName_Throws(string? value)
    {
        var exception = Assert.Throws<DodoPaymentsInvalidDataException>(() =>
            ParamsBase.PathSegment("ID", value)
        );

        Assert.Contains("'ID'", exception.Message);
    }
}
