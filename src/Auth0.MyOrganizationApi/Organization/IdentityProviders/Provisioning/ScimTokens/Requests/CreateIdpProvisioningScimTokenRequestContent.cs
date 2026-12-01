using Auth0.MyOrganizationApi;
using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi.Organization.IdentityProviders.Provisioning;

[Serializable]
public record CreateIdpProvisioningScimTokenRequestContent
{
    /// <summary>
    /// Lifetime of the token in seconds. If omitted, the connection profile's default expiry applies, or its maximum allowed expiry if no default is set; if neither is set, the token does not expire. Set to null for a non-expiring token; this is rejected if the connection profile sets a maximum allowed expiry.
    /// </summary>
    [Nullable, Optional]
    [JsonPropertyName("token_lifetime")]
    public Optional<int?> TokenLifetime { get; set; }

    /// <summary>
    /// The scopes of the token. Must be a subset of the scopes allowed by the connection profile. Defaults to all the scopes allowed by the connection profile.
    /// </summary>
    [Optional]
    [JsonPropertyName("scopes")]
    public IEnumerable<IdentityProvidersConfigProvisioningConfigurationScimTokensScopesEnum>? Scopes { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
