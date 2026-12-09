// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

/// <summary>
/// Identity Provider test. The shape depends on `status`.
/// </summary>
[JsonConverter(typeof(GetIdpTestResponseContent.JsonConverter))]
[Serializable]
public class GetIdpTestResponseContent
{
    private GetIdpTestResponseContent(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Type discriminator
    /// </summary>
    [JsonIgnore]
    public string Type { get; internal set; }

    /// <summary>
    /// Union value
    /// </summary>
    [JsonIgnore]
    public object? Value { get; internal set; }

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.MyOrganizationApi.IdpTestInProgress"/> value.
    /// </summary>
    public static GetIdpTestResponseContent FromIdpTestInProgress(
        Auth0.MyOrganizationApi.IdpTestInProgress value
    ) => new("idpTestInProgress", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.MyOrganizationApi.IdpTestSuccess"/> value.
    /// </summary>
    public static GetIdpTestResponseContent FromIdpTestSuccess(
        Auth0.MyOrganizationApi.IdpTestSuccess value
    ) => new("idpTestSuccess", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.MyOrganizationApi.IdpTestError"/> value.
    /// </summary>
    public static GetIdpTestResponseContent FromIdpTestError(
        Auth0.MyOrganizationApi.IdpTestError value
    ) => new("idpTestError", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "idpTestInProgress"
    /// </summary>
    public bool IsIdpTestInProgress() => Type == "idpTestInProgress";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "idpTestSuccess"
    /// </summary>
    public bool IsIdpTestSuccess() => Type == "idpTestSuccess";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "idpTestError"
    /// </summary>
    public bool IsIdpTestError() => Type == "idpTestError";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.MyOrganizationApi.IdpTestInProgress"/> if <see cref="Type"/> is 'idpTestInProgress', otherwise throws an exception.
    /// </summary>
    /// <exception cref="MyOrganizationException">Thrown when <see cref="Type"/> is not 'idpTestInProgress'.</exception>
    public Auth0.MyOrganizationApi.IdpTestInProgress AsIdpTestInProgress() =>
        IsIdpTestInProgress()
            ? (Auth0.MyOrganizationApi.IdpTestInProgress)Value!
            : throw new MyOrganizationException("Union type is not 'idpTestInProgress'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.MyOrganizationApi.IdpTestSuccess"/> if <see cref="Type"/> is 'idpTestSuccess', otherwise throws an exception.
    /// </summary>
    /// <exception cref="MyOrganizationException">Thrown when <see cref="Type"/> is not 'idpTestSuccess'.</exception>
    public Auth0.MyOrganizationApi.IdpTestSuccess AsIdpTestSuccess() =>
        IsIdpTestSuccess()
            ? (Auth0.MyOrganizationApi.IdpTestSuccess)Value!
            : throw new MyOrganizationException("Union type is not 'idpTestSuccess'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.MyOrganizationApi.IdpTestError"/> if <see cref="Type"/> is 'idpTestError', otherwise throws an exception.
    /// </summary>
    /// <exception cref="MyOrganizationException">Thrown when <see cref="Type"/> is not 'idpTestError'.</exception>
    public Auth0.MyOrganizationApi.IdpTestError AsIdpTestError() =>
        IsIdpTestError()
            ? (Auth0.MyOrganizationApi.IdpTestError)Value!
            : throw new MyOrganizationException("Union type is not 'idpTestError'");

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.MyOrganizationApi.IdpTestInProgress"/> and returns true if successful.
    /// </summary>
    public bool TryGetIdpTestInProgress(out Auth0.MyOrganizationApi.IdpTestInProgress? value)
    {
        if (Type == "idpTestInProgress")
        {
            value = (Auth0.MyOrganizationApi.IdpTestInProgress)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.MyOrganizationApi.IdpTestSuccess"/> and returns true if successful.
    /// </summary>
    public bool TryGetIdpTestSuccess(out Auth0.MyOrganizationApi.IdpTestSuccess? value)
    {
        if (Type == "idpTestSuccess")
        {
            value = (Auth0.MyOrganizationApi.IdpTestSuccess)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.MyOrganizationApi.IdpTestError"/> and returns true if successful.
    /// </summary>
    public bool TryGetIdpTestError(out Auth0.MyOrganizationApi.IdpTestError? value)
    {
        if (Type == "idpTestError")
        {
            value = (Auth0.MyOrganizationApi.IdpTestError)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<Auth0.MyOrganizationApi.IdpTestInProgress, T> onIdpTestInProgress,
        Func<Auth0.MyOrganizationApi.IdpTestSuccess, T> onIdpTestSuccess,
        Func<Auth0.MyOrganizationApi.IdpTestError, T> onIdpTestError
    )
    {
        return Type switch
        {
            "idpTestInProgress" => onIdpTestInProgress(AsIdpTestInProgress()),
            "idpTestSuccess" => onIdpTestSuccess(AsIdpTestSuccess()),
            "idpTestError" => onIdpTestError(AsIdpTestError()),
            _ => throw new MyOrganizationException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        Action<Auth0.MyOrganizationApi.IdpTestInProgress> onIdpTestInProgress,
        Action<Auth0.MyOrganizationApi.IdpTestSuccess> onIdpTestSuccess,
        Action<Auth0.MyOrganizationApi.IdpTestError> onIdpTestError
    )
    {
        switch (Type)
        {
            case "idpTestInProgress":
                onIdpTestInProgress(AsIdpTestInProgress());
                break;
            case "idpTestSuccess":
                onIdpTestSuccess(AsIdpTestSuccess());
                break;
            case "idpTestError":
                onIdpTestError(AsIdpTestError());
                break;
            default:
                throw new MyOrganizationException($"Unknown union type: {Type}");
        }
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = Type.GetHashCode();
            if (Value != null)
            {
                hashCode = (hashCode * 397) ^ Value.GetHashCode();
            }
            return hashCode;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not GetIdpTestResponseContent other)
            return false;

        // Compare type discriminators
        if (Type != other.Type)
            return false;

        // Compare values using EqualityComparer for deep comparison
        return System.Collections.Generic.EqualityComparer<object?>.Default.Equals(
            Value,
            other.Value
        );
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator GetIdpTestResponseContent(
        Auth0.MyOrganizationApi.IdpTestInProgress value
    ) => new("idpTestInProgress", value);

    public static implicit operator GetIdpTestResponseContent(
        Auth0.MyOrganizationApi.IdpTestSuccess value
    ) => new("idpTestSuccess", value);

    public static implicit operator GetIdpTestResponseContent(
        Auth0.MyOrganizationApi.IdpTestError value
    ) => new("idpTestError", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<GetIdpTestResponseContent>
    {
        public override GetIdpTestResponseContent? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    ("idpTestInProgress", typeof(Auth0.MyOrganizationApi.IdpTestInProgress)),
                    ("idpTestSuccess", typeof(Auth0.MyOrganizationApi.IdpTestSuccess)),
                    ("idpTestError", typeof(Auth0.MyOrganizationApi.IdpTestError)),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            GetIdpTestResponseContent result = new(key, value);
                            return result;
                        }
                    }
                    catch (JsonException)
                    {
                        // Try next type;
                    }
                }
            }

            throw new JsonException(
                $"Cannot deserialize JSON token {reader.TokenType} into GetIdpTestResponseContent"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            GetIdpTestResponseContent value,
            JsonSerializerOptions options
        )
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            value.Visit(
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override GetIdpTestResponseContent ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            GetIdpTestResponseContent result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            GetIdpTestResponseContent value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
