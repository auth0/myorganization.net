using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[Serializable]
public record IdentityProviderConfigSamlp : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [Optional]
    [JsonPropertyName("cross_app_access_resource_app")]
    public CrossAppAccessResourceAppConfig? CrossAppAccessResourceApp { get; set; }

    /// <summary>
    /// Enabled features for a connections profile strategy override.
    /// </summary>
    [JsonPropertyName("enabled_features")]
    public IEnumerable<IdentityProvidersConfigEnabledFeaturesEnum> EnabledFeatures { get; set; } =
        new List<IdentityProvidersConfigEnabledFeaturesEnum>();

    [JsonPropertyName("provisioning_methods")]
    public IEnumerable<IdentityProvidersConfigProvisioningMethodsEnum> ProvisioningMethods { get; set; } =
        new List<IdentityProvidersConfigProvisioningMethodsEnum>();

    [Nullable, Optional]
    [JsonPropertyName("provisioning")]
    public Optional<IdentityProvidersConfigProvisioningConfiguration?> Provisioning { get; set; }

    [Optional]
    [JsonPropertyName("user_attributes")]
    public Dictionary<string, IdentityProvidersConfigUserAttribute>? UserAttributes { get; set; }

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
