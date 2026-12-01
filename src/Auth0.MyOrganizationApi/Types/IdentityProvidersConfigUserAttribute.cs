using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

/// <summary>
/// A user attribute and the identity provider fields it maps to.
/// </summary>
[Serializable]
public record IdentityProvidersConfigUserAttribute : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The label of the user attribute.
    /// </summary>
    [Optional]
    [JsonPropertyName("label")]
    public string? Label { get; set; }

    /// <summary>
    /// The description of the user attribute.
    /// </summary>
    [Optional]
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the attribute is required.
    /// </summary>
    [JsonPropertyName("is_required")]
    public required bool IsRequired { get; set; }

    /// <summary>
    /// The name(s) of the claim (OIDC) or attribute (SAML / WS-Federation) the identity provider must send. When several names are listed, the identity provider can send any one of them. Only returned when the attribute has an SSO mapping for the strategy.
    /// </summary>
    [Optional]
    [JsonPropertyName("sso_field")]
    public IEnumerable<string>? SsoField { get; set; }

    /// <summary>
    /// The SCIM attribute the identity provider must send. Only returned when the strategy has SCIM provisioning enabled and the attribute has a SCIM mapping.
    /// </summary>
    [Optional]
    [JsonPropertyName("provisioning_field")]
    public string? ProvisioningField { get; set; }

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
