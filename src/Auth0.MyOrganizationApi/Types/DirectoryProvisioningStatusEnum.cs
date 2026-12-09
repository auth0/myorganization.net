using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[JsonConverter(typeof(DirectoryProvisioningStatusEnum.DirectoryProvisioningStatusEnumSerializer))]
[Serializable]
public readonly record struct DirectoryProvisioningStatusEnum : IStringEnum
{
    public static readonly DirectoryProvisioningStatusEnum Incomplete = new(Values.Incomplete);

    public static readonly DirectoryProvisioningStatusEnum Complete = new(Values.Complete);

    public DirectoryProvisioningStatusEnum(string value)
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
    public static DirectoryProvisioningStatusEnum FromCustom(string value)
    {
        return new DirectoryProvisioningStatusEnum(value);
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

    public static bool operator ==(DirectoryProvisioningStatusEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(DirectoryProvisioningStatusEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(DirectoryProvisioningStatusEnum value) => value.Value;

    public static explicit operator DirectoryProvisioningStatusEnum(string value) => new(value);

    internal class DirectoryProvisioningStatusEnumSerializer
        : JsonConverter<DirectoryProvisioningStatusEnum>
    {
        public override DirectoryProvisioningStatusEnum Read(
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
            return new DirectoryProvisioningStatusEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            DirectoryProvisioningStatusEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override DirectoryProvisioningStatusEnum ReadAsPropertyName(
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
            return new DirectoryProvisioningStatusEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            DirectoryProvisioningStatusEnum value,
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
        public const string Incomplete = "incomplete";

        public const string Complete = "complete";
    }
}
