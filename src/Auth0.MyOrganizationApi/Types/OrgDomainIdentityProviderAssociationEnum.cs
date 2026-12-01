using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[JsonConverter(
    typeof(OrgDomainIdentityProviderAssociationEnum.OrgDomainIdentityProviderAssociationEnumSerializer)
)]
[Serializable]
public readonly record struct OrgDomainIdentityProviderAssociationEnum : IStringEnum
{
    public static readonly OrgDomainIdentityProviderAssociationEnum Associated = new(
        Values.Associated
    );

    public static readonly OrgDomainIdentityProviderAssociationEnum Unassociated = new(
        Values.Unassociated
    );

    public OrgDomainIdentityProviderAssociationEnum(string value)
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
    public static OrgDomainIdentityProviderAssociationEnum FromCustom(string value)
    {
        return new OrgDomainIdentityProviderAssociationEnum(value);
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
        OrgDomainIdentityProviderAssociationEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        OrgDomainIdentityProviderAssociationEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(OrgDomainIdentityProviderAssociationEnum value) =>
        value.Value;

    public static explicit operator OrgDomainIdentityProviderAssociationEnum(string value) =>
        new(value);

    internal class OrgDomainIdentityProviderAssociationEnumSerializer
        : JsonConverter<OrgDomainIdentityProviderAssociationEnum>
    {
        public override OrgDomainIdentityProviderAssociationEnum Read(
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
            return new OrgDomainIdentityProviderAssociationEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OrgDomainIdentityProviderAssociationEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OrgDomainIdentityProviderAssociationEnum ReadAsPropertyName(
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
            return new OrgDomainIdentityProviderAssociationEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OrgDomainIdentityProviderAssociationEnum value,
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
        public const string Associated = "associated";

        public const string Unassociated = "unassociated";
    }
}
