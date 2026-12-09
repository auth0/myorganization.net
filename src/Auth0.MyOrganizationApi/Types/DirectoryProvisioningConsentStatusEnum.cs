using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[JsonConverter(
    typeof(DirectoryProvisioningConsentStatusEnum.DirectoryProvisioningConsentStatusEnumSerializer)
)]
[Serializable]
public readonly record struct DirectoryProvisioningConsentStatusEnum : IStringEnum
{
    public static readonly DirectoryProvisioningConsentStatusEnum Waiting = new(Values.Waiting);

    public static readonly DirectoryProvisioningConsentStatusEnum Complete = new(Values.Complete);

    public DirectoryProvisioningConsentStatusEnum(string value)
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
    public static DirectoryProvisioningConsentStatusEnum FromCustom(string value)
    {
        return new DirectoryProvisioningConsentStatusEnum(value);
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

    public static bool operator ==(DirectoryProvisioningConsentStatusEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DirectoryProvisioningConsentStatusEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DirectoryProvisioningConsentStatusEnum value) =>
        value.Value;

    public static explicit operator DirectoryProvisioningConsentStatusEnum(string value) =>
        new(value);

    internal class DirectoryProvisioningConsentStatusEnumSerializer
        : JsonConverter<DirectoryProvisioningConsentStatusEnum>
    {
        public override DirectoryProvisioningConsentStatusEnum Read(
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
            return new DirectoryProvisioningConsentStatusEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DirectoryProvisioningConsentStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DirectoryProvisioningConsentStatusEnum ReadAsPropertyName(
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
            return new DirectoryProvisioningConsentStatusEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DirectoryProvisioningConsentStatusEnum value,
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
        public const string Waiting = "waiting";

        public const string Complete = "complete";
    }
}
