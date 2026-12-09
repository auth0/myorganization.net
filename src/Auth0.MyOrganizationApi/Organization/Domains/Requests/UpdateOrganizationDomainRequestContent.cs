using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi.Organization;

[Serializable]
public record UpdateOrganizationDomainRequestContent
{
    /// <summary>
    /// Whether the domain is used for organization discovery. Must be one of the `allowed_values` configured in the Organization Template.
    /// </summary>
    [JsonPropertyName("use_for_organization_discovery")]
    public required bool UseForOrganizationDiscovery { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
