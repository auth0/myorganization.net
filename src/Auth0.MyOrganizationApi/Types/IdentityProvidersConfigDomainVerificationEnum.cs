using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[JsonConverter(
    typeof(IdentityProvidersConfigDomainVerificationEnum.IdentityProvidersConfigDomainVerificationEnumSerializer)
)]
[Serializable]
public readonly record struct IdentityProvidersConfigDomainVerificationEnum : IStringEnum
{
    public static readonly IdentityProvidersConfigDomainVerificationEnum None = new(Values.None);

    public static readonly IdentityProvidersConfigDomainVerificationEnum Optional = new(
        Values.Optional
    );

    public static readonly IdentityProvidersConfigDomainVerificationEnum Required = new(
        Values.Required
    );

    public IdentityProvidersConfigDomainVerificationEnum(string value)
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
    public static IdentityProvidersConfigDomainVerificationEnum FromCustom(string value)
    {
        return new IdentityProvidersConfigDomainVerificationEnum(value);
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

    public static bool operator ==(
        IdentityProvidersConfigDomainVerificationEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        IdentityProvidersConfigDomainVerificationEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(IdentityProvidersConfigDomainVerificationEnum value) =>
        value.Value;

    public static explicit operator IdentityProvidersConfigDomainVerificationEnum(string value) =>
        new(value);

    internal class IdentityProvidersConfigDomainVerificationEnumSerializer
        : JsonConverter<IdentityProvidersConfigDomainVerificationEnum>
    {
        public override IdentityProvidersConfigDomainVerificationEnum Read(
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
            return new IdentityProvidersConfigDomainVerificationEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            IdentityProvidersConfigDomainVerificationEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override IdentityProvidersConfigDomainVerificationEnum ReadAsPropertyName(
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
            return new IdentityProvidersConfigDomainVerificationEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            IdentityProvidersConfigDomainVerificationEnum value,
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
        public const string None = "none";

        public const string Optional = "optional";

        public const string Required = "required";
    }
}
