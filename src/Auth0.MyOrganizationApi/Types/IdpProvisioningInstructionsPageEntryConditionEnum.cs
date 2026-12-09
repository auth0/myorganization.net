using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[JsonConverter(
    typeof(IdpProvisioningInstructionsPageEntryConditionEnum.IdpProvisioningInstructionsPageEntryConditionEnumSerializer)
)]
[Serializable]
public readonly record struct IdpProvisioningInstructionsPageEntryConditionEnum : IStringEnum
{
    public static readonly IdpProvisioningInstructionsPageEntryConditionEnum IfGroupProvisioningEnabled =
        new(Values.IfGroupProvisioningEnabled);

    public IdpProvisioningInstructionsPageEntryConditionEnum(string value)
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
    public static IdpProvisioningInstructionsPageEntryConditionEnum FromCustom(string value)
    {
        return new IdpProvisioningInstructionsPageEntryConditionEnum(value);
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
        IdpProvisioningInstructionsPageEntryConditionEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        IdpProvisioningInstructionsPageEntryConditionEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        IdpProvisioningInstructionsPageEntryConditionEnum value
    ) => value.Value;

    public static explicit operator IdpProvisioningInstructionsPageEntryConditionEnum(
        string value
    ) => new(value);

    internal class IdpProvisioningInstructionsPageEntryConditionEnumSerializer
        : JsonConverter<IdpProvisioningInstructionsPageEntryConditionEnum>
    {
        public override IdpProvisioningInstructionsPageEntryConditionEnum Read(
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
            return new IdpProvisioningInstructionsPageEntryConditionEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            IdpProvisioningInstructionsPageEntryConditionEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override IdpProvisioningInstructionsPageEntryConditionEnum ReadAsPropertyName(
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
            return new IdpProvisioningInstructionsPageEntryConditionEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            IdpProvisioningInstructionsPageEntryConditionEnum value,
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
        public const string IfGroupProvisioningEnabled = "if_group_provisioning_enabled";
    }
}
