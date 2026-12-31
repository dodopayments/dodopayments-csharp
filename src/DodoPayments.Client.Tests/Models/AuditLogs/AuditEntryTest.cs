using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using AuditLogs = DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Tests.Models.AuditLogs;

public class AuditEntryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
            Error = new() { Code = "code", Message = "message" },
            Response = new()
            {
                BodyBytes = 0,
                HttpStatus = 0,
                Body = "body",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        };

        string expectedID = "id";
        string expectedAction = "action";
        AuditLogs::Actor expectedActor = new()
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };
        string expectedCategory = "category";
        JsonElement expectedChanges = JsonSerializer.Deserialize<JsonElement>("{}");
        AuditLogs::Context expectedContext = new()
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        AuditLogs::Device expectedDevice = new() { ID = "id", UserAgent = "user_agent" };
        AuditLogs::IP expectedIP = new()
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };
        ApiEnum<string, AuditLogs::Log> expectedLog = AuditLogs::Log.Security;
        List<string> expectedObjectIds = ["string"];
        AuditLogs::Request expectedRequest = new()
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };
        ApiEnum<string, AuditLogs::AuditEntryStatus> expectedStatus =
            AuditLogs::AuditEntryStatus.Pending;
        string expectedSummary = "summary";
        ApiEnum<string, AuditLogs::AuditEntrySurface> expectedSurface =
            AuditLogs::AuditEntrySurface.Dashboard;
        AuditLogs::Error expectedError = new() { Code = "code", Message = "message" };
        AuditLogs::Response expectedResponse = new()
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAction, model.Action);
        Assert.Equal(expectedActor, model.Actor);
        Assert.Equal(expectedCategory, model.Category);
        Assert.True(JsonElement.DeepEquals(expectedChanges, model.Changes));
        Assert.Equal(expectedContext, model.Context);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDevice, model.Device);
        Assert.Equal(expectedIP, model.IP);
        Assert.Equal(expectedLog, model.Log);
        Assert.Equal(expectedObjectIds.Count, model.ObjectIds.Count);
        for (int i = 0; i < expectedObjectIds.Count; i++)
        {
            Assert.Equal(expectedObjectIds[i], model.ObjectIds[i]);
        }
        Assert.Equal(expectedRequest, model.Request);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSummary, model.Summary);
        Assert.Equal(expectedSurface, model.Surface);
        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedResponse, model.Response);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
            Error = new() { Code = "code", Message = "message" },
            Response = new()
            {
                BodyBytes = 0,
                HttpStatus = 0,
                Body = "body",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::AuditEntry>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
            Error = new() { Code = "code", Message = "message" },
            Response = new()
            {
                BodyBytes = 0,
                HttpStatus = 0,
                Body = "body",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::AuditEntry>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedAction = "action";
        AuditLogs::Actor expectedActor = new()
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };
        string expectedCategory = "category";
        JsonElement expectedChanges = JsonSerializer.Deserialize<JsonElement>("{}");
        AuditLogs::Context expectedContext = new()
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        AuditLogs::Device expectedDevice = new() { ID = "id", UserAgent = "user_agent" };
        AuditLogs::IP expectedIP = new()
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };
        ApiEnum<string, AuditLogs::Log> expectedLog = AuditLogs::Log.Security;
        List<string> expectedObjectIds = ["string"];
        AuditLogs::Request expectedRequest = new()
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };
        ApiEnum<string, AuditLogs::AuditEntryStatus> expectedStatus =
            AuditLogs::AuditEntryStatus.Pending;
        string expectedSummary = "summary";
        ApiEnum<string, AuditLogs::AuditEntrySurface> expectedSurface =
            AuditLogs::AuditEntrySurface.Dashboard;
        AuditLogs::Error expectedError = new() { Code = "code", Message = "message" };
        AuditLogs::Response expectedResponse = new()
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAction, deserialized.Action);
        Assert.Equal(expectedActor, deserialized.Actor);
        Assert.Equal(expectedCategory, deserialized.Category);
        Assert.True(JsonElement.DeepEquals(expectedChanges, deserialized.Changes));
        Assert.Equal(expectedContext, deserialized.Context);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDevice, deserialized.Device);
        Assert.Equal(expectedIP, deserialized.IP);
        Assert.Equal(expectedLog, deserialized.Log);
        Assert.Equal(expectedObjectIds.Count, deserialized.ObjectIds.Count);
        for (int i = 0; i < expectedObjectIds.Count; i++)
        {
            Assert.Equal(expectedObjectIds[i], deserialized.ObjectIds[i]);
        }
        Assert.Equal(expectedRequest, deserialized.Request);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSummary, deserialized.Summary);
        Assert.Equal(expectedSurface, deserialized.Surface);
        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedResponse, deserialized.Response);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
            Error = new() { Code = "code", Message = "message" },
            Response = new()
            {
                BodyBytes = 0,
                HttpStatus = 0,
                Body = "body",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
        };

        Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));
        Assert.Null(model.Response);
        Assert.False(model.RawData.ContainsKey("response"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,

            Error = null,
            Response = null,
        };

        Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));
        Assert.Null(model.Response);
        Assert.True(model.RawData.ContainsKey("response"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,

            Error = null,
            Response = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::AuditEntry
        {
            ID = "id",
            Action = "action",
            Actor = new()
            {
                Type = AuditLogs::Type.MerchantUser,
                CredentialID = "credential_id",
                CredentialName = "credential_name",
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Role = "role",
            },
            Category = "category",
            Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
            Context = new()
            {
                BusinessID = "business_id",
                BrandID = "brand_id",
                LiveMode = true,
            },
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Device = new() { ID = "id", UserAgent = "user_agent" },
            IP = new()
            {
                Address = "address",
                City = "city",
                Country = "country",
                Latitude = 0,
                Longitude = 0,
            },
            Log = AuditLogs::Log.Security,
            ObjectIds = ["string"],
            Request = new()
            {
                BodyBytes = 0,
                ID = "id",
                Body = "body",
                Endpoint = "endpoint",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                Method = "method",
            },
            Status = AuditLogs::AuditEntryStatus.Pending,
            Summary = "summary",
            Surface = AuditLogs::AuditEntrySurface.Dashboard,
            Error = new() { Code = "code", Message = "message" },
            Response = new()
            {
                BodyBytes = 0,
                HttpStatus = 0,
                Body = "body",
                Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            },
        };

        AuditLogs::AuditEntry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ActorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };

        ApiEnum<string, AuditLogs::Type> expectedType = AuditLogs::Type.MerchantUser;
        string expectedCredentialID = "credential_id";
        string expectedCredentialName = "credential_name";
        string expectedCustomerID = "customer_id";
        string expectedEmail = "email";
        string expectedName = "name";
        string expectedRole = "role";

        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedCredentialID, model.CredentialID);
        Assert.Equal(expectedCredentialName, model.CredentialName);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedRole, model.Role);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Actor>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Actor>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, AuditLogs::Type> expectedType = AuditLogs::Type.MerchantUser;
        string expectedCredentialID = "credential_id";
        string expectedCredentialName = "credential_name";
        string expectedCustomerID = "customer_id";
        string expectedEmail = "email";
        string expectedName = "name";
        string expectedRole = "role";

        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedCredentialID, deserialized.CredentialID);
        Assert.Equal(expectedCredentialName, deserialized.CredentialName);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedRole, deserialized.Role);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::Actor { Type = AuditLogs::Type.MerchantUser };

        Assert.Null(model.CredentialID);
        Assert.False(model.RawData.ContainsKey("credential_id"));
        Assert.Null(model.CredentialName);
        Assert.False(model.RawData.ContainsKey("credential_name"));
        Assert.Null(model.CustomerID);
        Assert.False(model.RawData.ContainsKey("customer_id"));
        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Role);
        Assert.False(model.RawData.ContainsKey("role"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::Actor { Type = AuditLogs::Type.MerchantUser };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,

            CredentialID = null,
            CredentialName = null,
            CustomerID = null,
            Email = null,
            Name = null,
            Role = null,
        };

        Assert.Null(model.CredentialID);
        Assert.True(model.RawData.ContainsKey("credential_id"));
        Assert.Null(model.CredentialName);
        Assert.True(model.RawData.ContainsKey("credential_name"));
        Assert.Null(model.CustomerID);
        Assert.True(model.RawData.ContainsKey("customer_id"));
        Assert.Null(model.Email);
        Assert.True(model.RawData.ContainsKey("email"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.Role);
        Assert.True(model.RawData.ContainsKey("role"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,

            CredentialID = null,
            CredentialName = null,
            CustomerID = null,
            Email = null,
            Name = null,
            Role = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::Actor
        {
            Type = AuditLogs::Type.MerchantUser,
            CredentialID = "credential_id",
            CredentialName = "credential_name",
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Role = "role",
        };

        AuditLogs::Actor copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TypeTest : TestBase
{
    [Theory]
    [InlineData(AuditLogs::Type.MerchantUser)]
    [InlineData(AuditLogs::Type.ApiKey)]
    [InlineData(AuditLogs::Type.OAuthClient)]
    [InlineData(AuditLogs::Type.Customer)]
    [InlineData(AuditLogs::Type.DodoTeam)]
    [InlineData(AuditLogs::Type.System)]
    [InlineData(AuditLogs::Type.ConnectedAccount)]
    public void Validation_Works(AuditLogs::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::Type> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AuditLogs::Type.MerchantUser)]
    [InlineData(AuditLogs::Type.ApiKey)]
    [InlineData(AuditLogs::Type.OAuthClient)]
    [InlineData(AuditLogs::Type.Customer)]
    [InlineData(AuditLogs::Type.DodoTeam)]
    [InlineData(AuditLogs::Type.System)]
    [InlineData(AuditLogs::Type.ConnectedAccount)]
    public void SerializationRoundtrip_Works(AuditLogs::Type rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::Type> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Type>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Type>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ContextTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };

        string expectedBusinessID = "business_id";
        string expectedBrandID = "brand_id";
        bool expectedLiveMode = true;

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedLiveMode, model.LiveMode);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Context>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Context>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        string expectedBrandID = "brand_id";
        bool expectedLiveMode = true;

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedLiveMode, deserialized.LiveMode);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::Context { BusinessID = "business_id" };

        Assert.Null(model.BrandID);
        Assert.False(model.RawData.ContainsKey("brand_id"));
        Assert.Null(model.LiveMode);
        Assert.False(model.RawData.ContainsKey("live_mode"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::Context { BusinessID = "business_id" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",

            BrandID = null,
            LiveMode = null,
        };

        Assert.Null(model.BrandID);
        Assert.True(model.RawData.ContainsKey("brand_id"));
        Assert.Null(model.LiveMode);
        Assert.True(model.RawData.ContainsKey("live_mode"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",

            BrandID = null,
            LiveMode = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::Context
        {
            BusinessID = "business_id",
            BrandID = "brand_id",
            LiveMode = true,
        };

        AuditLogs::Context copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DeviceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::Device { ID = "id", UserAgent = "user_agent" };

        string expectedID = "id";
        string expectedUserAgent = "user_agent";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedUserAgent, model.UserAgent);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::Device { ID = "id", UserAgent = "user_agent" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Device>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::Device { ID = "id", UserAgent = "user_agent" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Device>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedUserAgent = "user_agent";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedUserAgent, deserialized.UserAgent);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::Device { ID = "id", UserAgent = "user_agent" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::Device { };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.UserAgent);
        Assert.False(model.RawData.ContainsKey("user_agent"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::Device { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::Device { ID = null, UserAgent = null };

        Assert.Null(model.ID);
        Assert.True(model.RawData.ContainsKey("id"));
        Assert.Null(model.UserAgent);
        Assert.True(model.RawData.ContainsKey("user_agent"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::Device { ID = null, UserAgent = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::Device { ID = "id", UserAgent = "user_agent" };

        AuditLogs::Device copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IPTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };

        string expectedAddress = "address";
        string expectedCity = "city";
        string expectedCountry = "country";
        double expectedLatitude = 0;
        double expectedLongitude = 0;

        Assert.Equal(expectedAddress, model.Address);
        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedCountry, model.Country);
        Assert.Equal(expectedLatitude, model.Latitude);
        Assert.Equal(expectedLongitude, model.Longitude);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::IP>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::IP>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAddress = "address";
        string expectedCity = "city";
        string expectedCountry = "country";
        double expectedLatitude = 0;
        double expectedLongitude = 0;

        Assert.Equal(expectedAddress, deserialized.Address);
        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedCountry, deserialized.Country);
        Assert.Equal(expectedLatitude, deserialized.Latitude);
        Assert.Equal(expectedLongitude, deserialized.Longitude);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::IP { };

        Assert.Null(model.Address);
        Assert.False(model.RawData.ContainsKey("address"));
        Assert.Null(model.City);
        Assert.False(model.RawData.ContainsKey("city"));
        Assert.Null(model.Country);
        Assert.False(model.RawData.ContainsKey("country"));
        Assert.Null(model.Latitude);
        Assert.False(model.RawData.ContainsKey("latitude"));
        Assert.Null(model.Longitude);
        Assert.False(model.RawData.ContainsKey("longitude"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::IP { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = null,
            City = null,
            Country = null,
            Latitude = null,
            Longitude = null,
        };

        Assert.Null(model.Address);
        Assert.True(model.RawData.ContainsKey("address"));
        Assert.Null(model.City);
        Assert.True(model.RawData.ContainsKey("city"));
        Assert.Null(model.Country);
        Assert.True(model.RawData.ContainsKey("country"));
        Assert.Null(model.Latitude);
        Assert.True(model.RawData.ContainsKey("latitude"));
        Assert.Null(model.Longitude);
        Assert.True(model.RawData.ContainsKey("longitude"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = null,
            City = null,
            Country = null,
            Latitude = null,
            Longitude = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::IP
        {
            Address = "address",
            City = "city",
            Country = "country",
            Latitude = 0,
            Longitude = 0,
        };

        AuditLogs::IP copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LogTest : TestBase
{
    [Theory]
    [InlineData(AuditLogs::Log.Security)]
    [InlineData(AuditLogs::Log.Audit)]
    public void Validation_Works(AuditLogs::Log rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::Log> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Log>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AuditLogs::Log.Security)]
    [InlineData(AuditLogs::Log.Audit)]
    public void SerializationRoundtrip_Works(AuditLogs::Log rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::Log> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Log>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Log>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::Log>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class RequestTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };

        int expectedBodyBytes = 0;
        string expectedID = "id";
        string expectedBody = "body";
        string expectedEndpoint = "endpoint";
        JsonElement expectedHeaders = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedMethod = "method";

        Assert.Equal(expectedBodyBytes, model.BodyBytes);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBody, model.Body);
        Assert.Equal(expectedEndpoint, model.Endpoint);
        Assert.NotNull(model.Headers);
        Assert.True(JsonElement.DeepEquals(expectedHeaders, model.Headers.Value));
        Assert.Equal(expectedMethod, model.Method);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Request>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Request>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedBodyBytes = 0;
        string expectedID = "id";
        string expectedBody = "body";
        string expectedEndpoint = "endpoint";
        JsonElement expectedHeaders = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedMethod = "method";

        Assert.Equal(expectedBodyBytes, deserialized.BodyBytes);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBody, deserialized.Body);
        Assert.Equal(expectedEndpoint, deserialized.Endpoint);
        Assert.NotNull(deserialized.Headers);
        Assert.True(JsonElement.DeepEquals(expectedHeaders, deserialized.Headers.Value));
        Assert.Equal(expectedMethod, deserialized.Method);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::Request { BodyBytes = 0 };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.Endpoint);
        Assert.False(model.RawData.ContainsKey("endpoint"));
        Assert.Null(model.Headers);
        Assert.False(model.RawData.ContainsKey("headers"));
        Assert.Null(model.Method);
        Assert.False(model.RawData.ContainsKey("method"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::Request { BodyBytes = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,

            ID = null,
            Body = null,
            Endpoint = null,
            Headers = null,
            Method = null,
        };

        Assert.Null(model.ID);
        Assert.True(model.RawData.ContainsKey("id"));
        Assert.Null(model.Body);
        Assert.True(model.RawData.ContainsKey("body"));
        Assert.Null(model.Endpoint);
        Assert.True(model.RawData.ContainsKey("endpoint"));
        Assert.Null(model.Headers);
        Assert.True(model.RawData.ContainsKey("headers"));
        Assert.Null(model.Method);
        Assert.True(model.RawData.ContainsKey("method"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,

            ID = null,
            Body = null,
            Endpoint = null,
            Headers = null,
            Method = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::Request
        {
            BodyBytes = 0,
            ID = "id",
            Body = "body",
            Endpoint = "endpoint",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
            Method = "method",
        };

        AuditLogs::Request copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AuditEntryStatusTest : TestBase
{
    [Theory]
    [InlineData(AuditLogs::AuditEntryStatus.Pending)]
    [InlineData(AuditLogs::AuditEntryStatus.Succeeded)]
    [InlineData(AuditLogs::AuditEntryStatus.Failed)]
    [InlineData(AuditLogs::AuditEntryStatus.Interrupted)]
    public void Validation_Works(AuditLogs::AuditEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::AuditEntryStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::AuditEntryStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AuditLogs::AuditEntryStatus.Pending)]
    [InlineData(AuditLogs::AuditEntryStatus.Succeeded)]
    [InlineData(AuditLogs::AuditEntryStatus.Failed)]
    [InlineData(AuditLogs::AuditEntryStatus.Interrupted)]
    public void SerializationRoundtrip_Works(AuditLogs::AuditEntryStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::AuditEntryStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::AuditEntryStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::AuditEntryStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::AuditEntryStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AuditEntrySurfaceTest : TestBase
{
    [Theory]
    [InlineData(AuditLogs::AuditEntrySurface.Dashboard)]
    [InlineData(AuditLogs::AuditEntrySurface.Api)]
    [InlineData(AuditLogs::AuditEntrySurface.Mcp)]
    [InlineData(AuditLogs::AuditEntrySurface.Sentra)]
    [InlineData(AuditLogs::AuditEntrySurface.CustomerPortal)]
    [InlineData(AuditLogs::AuditEntrySurface.DodoInternal)]
    [InlineData(AuditLogs::AuditEntrySurface.System)]
    [InlineData(AuditLogs::AuditEntrySurface.ConnectedAccountPortal)]
    public void Validation_Works(AuditLogs::AuditEntrySurface rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::AuditEntrySurface> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::AuditEntrySurface>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AuditLogs::AuditEntrySurface.Dashboard)]
    [InlineData(AuditLogs::AuditEntrySurface.Api)]
    [InlineData(AuditLogs::AuditEntrySurface.Mcp)]
    [InlineData(AuditLogs::AuditEntrySurface.Sentra)]
    [InlineData(AuditLogs::AuditEntrySurface.CustomerPortal)]
    [InlineData(AuditLogs::AuditEntrySurface.DodoInternal)]
    [InlineData(AuditLogs::AuditEntrySurface.System)]
    [InlineData(AuditLogs::AuditEntrySurface.ConnectedAccountPortal)]
    public void SerializationRoundtrip_Works(AuditLogs::AuditEntrySurface rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AuditLogs::AuditEntrySurface> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AuditLogs::AuditEntrySurface>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AuditLogs::AuditEntrySurface>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AuditLogs::AuditEntrySurface>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ErrorTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::Error { Code = "code", Message = "message" };

        string expectedCode = "code";
        string expectedMessage = "message";

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedMessage, model.Message);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::Error { Code = "code", Message = "message" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Error>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::Error { Code = "code", Message = "message" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Error>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "code";
        string expectedMessage = "message";

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedMessage, deserialized.Message);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::Error { Code = "code", Message = "message" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::Error { };

        Assert.Null(model.Code);
        Assert.False(model.RawData.ContainsKey("code"));
        Assert.Null(model.Message);
        Assert.False(model.RawData.ContainsKey("message"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::Error { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::Error { Code = null, Message = null };

        Assert.Null(model.Code);
        Assert.True(model.RawData.ContainsKey("code"));
        Assert.Null(model.Message);
        Assert.True(model.RawData.ContainsKey("message"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::Error { Code = null, Message = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::Error { Code = "code", Message = "message" };

        AuditLogs::Error copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        int expectedBodyBytes = 0;
        int expectedHttpStatus = 0;
        string expectedBody = "body";
        JsonElement expectedHeaders = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedBodyBytes, model.BodyBytes);
        Assert.Equal(expectedHttpStatus, model.HttpStatus);
        Assert.Equal(expectedBody, model.Body);
        Assert.NotNull(model.Headers);
        Assert.True(JsonElement.DeepEquals(expectedHeaders, model.Headers.Value));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Response>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AuditLogs::Response>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedBodyBytes = 0;
        int expectedHttpStatus = 0;
        string expectedBody = "body";
        JsonElement expectedHeaders = JsonSerializer.Deserialize<JsonElement>("{}");

        Assert.Equal(expectedBodyBytes, deserialized.BodyBytes);
        Assert.Equal(expectedHttpStatus, deserialized.HttpStatus);
        Assert.Equal(expectedBody, deserialized.Body);
        Assert.NotNull(deserialized.Headers);
        Assert.True(JsonElement.DeepEquals(expectedHeaders, deserialized.Headers.Value));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AuditLogs::Response { BodyBytes = 0, HttpStatus = 0 };

        Assert.Null(model.Body);
        Assert.False(model.RawData.ContainsKey("body"));
        Assert.Null(model.Headers);
        Assert.False(model.RawData.ContainsKey("headers"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AuditLogs::Response { BodyBytes = 0, HttpStatus = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,

            Body = null,
            Headers = null,
        };

        Assert.Null(model.Body);
        Assert.True(model.RawData.ContainsKey("body"));
        Assert.Null(model.Headers);
        Assert.True(model.RawData.ContainsKey("headers"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,

            Body = null,
            Headers = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AuditLogs::Response
        {
            BodyBytes = 0,
            HttpStatus = 0,
            Body = "body",
            Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        AuditLogs::Response copied = new(model);

        Assert.Equal(model, copied);
    }
}
