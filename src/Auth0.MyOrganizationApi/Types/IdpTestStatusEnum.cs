using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[JsonConverter(typeof(IdpTestStatusEnum.IdpTestStatusEnumSerializer))]
[Serializable]
public readonly record struct IdpTestStatusEnum : IStringEnum
{
    public static readonly IdpTestStatusEnum InProgress = new(Values.InProgress);

    public static readonly IdpTestStatusEnum Success = new(Values.Success);

    public static readonly IdpTestStatusEnum Error = new(Values.Error);

    public IdpTestStatusEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static IdpTestStatusEnum FromCustom(string value)
    {
        return new IdpTestStatusEnum(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(IdpTestStatusEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(IdpTestStatusEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(IdpTestStatusEnum value) => value.Value;

    public static explicit operator IdpTestStatusEnum(string value) => new(value);

    internal class IdpTestStatusEnumSerializer : JsonConverter<IdpTestStatusEnum>
    {
        public override IdpTestStatusEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new IdpTestStatusEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            IdpTestStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override IdpTestStatusEnum ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new IdpTestStatusEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            IdpTestStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string InProgress = "in_progress";

        public const string Success = "success";

        public const string Error = "error";
    }
}
