using System;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products.Translations;

namespace DodoPayments.Client.Tests.Models.Products.Translations;

public class TranslationUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new TranslationUpdateParams
        {
            ID = "id",
            Locale = Locale.Ar,
            Description = "description",
            Name = "name",
            ReceiptNote = "receipt_note",
        };

        string expectedID = "id";
        ApiEnum<string, Locale> expectedLocale = Locale.Ar;
        string expectedDescription = "description";
        string expectedName = "name";
        string expectedReceiptNote = "receipt_note";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedLocale, parameters.Locale);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedReceiptNote, parameters.ReceiptNote);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new TranslationUpdateParams { ID = "id", Locale = Locale.Ar };

        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.ReceiptNote);
        Assert.False(parameters.RawBodyData.ContainsKey("receipt_note"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new TranslationUpdateParams
        {
            ID = "id",
            Locale = Locale.Ar,

            Description = null,
            Name = null,
            ReceiptNote = null,
        };

        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.ReceiptNote);
        Assert.True(parameters.RawBodyData.ContainsKey("receipt_note"));
    }

    [Fact]
    public void Url_Works()
    {
        TranslationUpdateParams parameters = new() { ID = "id", Locale = Locale.Ar };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/products/id/translations/ar"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        TranslationUpdateParams parameters = new() { ID = "../a b?c", Locale = Locale.Ar };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/products/..%2Fa%20b%3Fc/translations/ar"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new TranslationUpdateParams
        {
            ID = "id",
            Locale = Locale.Ar,
            Description = "description",
            Name = "name",
            ReceiptNote = "receipt_note",
        };

        TranslationUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
