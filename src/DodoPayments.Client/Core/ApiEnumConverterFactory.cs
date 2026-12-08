using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DodoPayments.Client.Core;

/// <summary>
/// Creates an <see cref="ApiEnumConverter{TRaw, TEnum}"/> for any <see cref="ApiEnum{TRaw, TEnum}"/>.
///
/// <para>The generated converter list in <see cref="ModelBase"/> registers only top-level enums, so
/// enums declared under a parent schema or params class (for example AuditLogs.ActorType) would
/// otherwise serialize as <c>{}</c> and fail to read.</para>
/// </summary>
sealed class ApiEnumConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
    {
        return typeToConvert.IsGenericType
            && typeToConvert.GetGenericTypeDefinition() == typeof(ApiEnum<,>);
    }

    public override JsonConverter? CreateConverter(
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var converterType = typeof(ApiEnumConverter<,>).MakeGenericType(
            typeToConvert.GetGenericArguments()
        );
        return (JsonConverter?)Activator.CreateInstance(converterType);
    }
}
