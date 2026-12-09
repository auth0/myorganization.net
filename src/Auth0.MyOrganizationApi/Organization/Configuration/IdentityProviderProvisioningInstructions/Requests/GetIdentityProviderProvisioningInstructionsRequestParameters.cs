using Auth0.MyOrganizationApi;
using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi.Organization.Configuration;

[Serializable]
public record GetIdentityProviderProvisioningInstructionsRequestParameters
{
    /// <summary>
    /// The language the instructions should be returned in. Defaults to `en`. If instructions have not yet been translated into the requested locale, `en` is returned.
    /// </summary>
    [JsonIgnore]
    public Optional<IdpInstructionsLocaleEnum?> Locale { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
