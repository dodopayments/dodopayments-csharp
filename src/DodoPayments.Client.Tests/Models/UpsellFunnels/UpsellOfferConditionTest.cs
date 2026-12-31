using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellOfferConditionTest : TestBase
{
    [Fact]
    public void OneClickAvailableValidationWorks()
    {
        UpsellOfferCondition value = new OneClickAvailable(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        value.Validate();
    }

    [Fact]
    public void CountryInValidationWorks()
    {
        UpsellOfferCondition value = new CountryIn(new Params([CountryCode.Af]));
        value.Validate();
    }

    [Fact]
    public void ProductBoughtInValidationWorks()
    {
        UpsellOfferCondition value = new ProductBoughtIn(new ProductBoughtInParams(["string"]));
        value.Validate();
    }

    [Fact]
    public void OneClickAvailableSerializationRoundtripWorks()
    {
        UpsellOfferCondition value = new OneClickAvailable(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellOfferCondition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CountryInSerializationRoundtripWorks()
    {
        UpsellOfferCondition value = new CountryIn(new Params([CountryCode.Af]));
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellOfferCondition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProductBoughtInSerializationRoundtripWorks()
    {
        UpsellOfferCondition value = new ProductBoughtIn(new ProductBoughtInParams(["string"]));
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellOfferCondition>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class OneClickAvailableTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OneClickAvailable
        {
            Params = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        JsonElement expectedKind = JsonSerializer.SerializeToElement("one_click_available");
        JsonElement expectedParams = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.True(JsonElement.DeepEquals(expectedKind, model.Kind));
        Assert.True(JsonElement.DeepEquals(expectedParams, model.Params));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OneClickAvailable
        {
            Params = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OneClickAvailable>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OneClickAvailable
        {
            Params = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OneClickAvailable>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedKind = JsonSerializer.SerializeToElement("one_click_available");
        JsonElement expectedParams = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.True(JsonElement.DeepEquals(expectedKind, deserialized.Kind));
        Assert.True(JsonElement.DeepEquals(expectedParams, deserialized.Params));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OneClickAvailable
        {
            Params = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OneClickAvailable
        {
            Params = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        OneClickAvailable copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CountryInTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CountryIn { Params = new([CountryCode.Af]) };

        JsonElement expectedKind = JsonSerializer.SerializeToElement("country_in");
        Params expectedParams = new([CountryCode.Af]);

        Assert.True(JsonElement.DeepEquals(expectedKind, model.Kind));
        Assert.Equal(expectedParams, model.Params);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CountryIn { Params = new([CountryCode.Af]) };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CountryIn>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CountryIn { Params = new([CountryCode.Af]) };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CountryIn>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedKind = JsonSerializer.SerializeToElement("country_in");
        Params expectedParams = new([CountryCode.Af]);

        Assert.True(JsonElement.DeepEquals(expectedKind, deserialized.Kind));
        Assert.Equal(expectedParams, deserialized.Params);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CountryIn { Params = new([CountryCode.Af]) };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CountryIn { Params = new([CountryCode.Af]) };

        CountryIn copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Params { Countries = [CountryCode.Af] };

        List<ApiEnum<string, CountryCode>> expectedCountries = [CountryCode.Af];

        Assert.Equal(expectedCountries.Count, model.Countries.Count);
        for (int i = 0; i < expectedCountries.Count; i++)
        {
            Assert.Equal(expectedCountries[i], model.Countries[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Params { Countries = [CountryCode.Af] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Params>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Params { Countries = [CountryCode.Af] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Params>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        List<ApiEnum<string, CountryCode>> expectedCountries = [CountryCode.Af];

        Assert.Equal(expectedCountries.Count, deserialized.Countries.Count);
        for (int i = 0; i < expectedCountries.Count; i++)
        {
            Assert.Equal(expectedCountries[i], deserialized.Countries[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Params { Countries = [CountryCode.Af] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Params { Countries = [CountryCode.Af] };

        Params copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductBoughtInTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductBoughtIn { Params = new(["string"]) };

        JsonElement expectedKind = JsonSerializer.SerializeToElement("product_bought_in");
        ProductBoughtInParams expectedParams = new(["string"]);

        Assert.True(JsonElement.DeepEquals(expectedKind, model.Kind));
        Assert.Equal(expectedParams, model.Params);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductBoughtIn { Params = new(["string"]) };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductBoughtIn>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductBoughtIn { Params = new(["string"]) };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductBoughtIn>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedKind = JsonSerializer.SerializeToElement("product_bought_in");
        ProductBoughtInParams expectedParams = new(["string"]);

        Assert.True(JsonElement.DeepEquals(expectedKind, deserialized.Kind));
        Assert.Equal(expectedParams, deserialized.Params);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductBoughtIn { Params = new(["string"]) };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductBoughtIn { Params = new(["string"]) };

        ProductBoughtIn copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductBoughtInParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductBoughtInParams { ProductIds = ["string"] };

        List<string> expectedProductIds = ["string"];

        Assert.Equal(expectedProductIds.Count, model.ProductIds.Count);
        for (int i = 0; i < expectedProductIds.Count; i++)
        {
            Assert.Equal(expectedProductIds[i], model.ProductIds[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductBoughtInParams { ProductIds = ["string"] };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductBoughtInParams>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductBoughtInParams { ProductIds = ["string"] };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductBoughtInParams>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedProductIds = ["string"];

        Assert.Equal(expectedProductIds.Count, deserialized.ProductIds.Count);
        for (int i = 0; i < expectedProductIds.Count; i++)
        {
            Assert.Equal(expectedProductIds[i], deserialized.ProductIds[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductBoughtInParams { ProductIds = ["string"] };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductBoughtInParams { ProductIds = ["string"] };

        ProductBoughtInParams copied = new(model);

        Assert.Equal(model, copied);
    }
}
