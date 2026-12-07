using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi.Organization.IdentityProviders;

[Serializable]
public record UpdateDirectoryProvisioningRequestContent
{
    /// <summary>
    /// Enable or disable periodic automatic synchronization.
    /// </summary>
    [Optional]
    [JsonPropertyName("synchronize_automatically")]
    public bool? SynchronizeAutomatically { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
