using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

/// <summary>
/// Organization Template configuration for `use_for_organization_discovery` on organization domains.
/// </summary>
[Serializable]
public record OrgUseForOrganizationDiscoveryConfig : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Value applied to a domain when `use_for_organization_discovery` is omitted.
    /// </summary>
    [JsonPropertyName("default_value")]
    public required bool DefaultValue { get; set; }

    /// <summary>
    /// Values the organization may set for `use_for_organization_discovery`.
    /// </summary>
    [JsonPropertyName("allowed_values")]
    public IEnumerable<bool> AllowedValues { get; set; } = new List<bool>();

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
