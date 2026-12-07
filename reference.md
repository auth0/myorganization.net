# Reference
## Organization
<details><summary><code>client.Organization.<a href="/src/Auth0.MyOrganizationApi/Organization/OrganizationClient.cs">DeleteAsync</a>() -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Permanently delete this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.DeleteAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## OrganizationDetails
<details><summary><code>client.OrganizationDetails.<a href="/src/Auth0.MyOrganizationApi/OrganizationDetails/OrganizationDetailsClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;OrgDetailsRead&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details for this Organization, including display name and branding options. To learn more about Auth0 Organizations, read [Organizations](https://auth0.com/docs/manage-users/organizations).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationDetails.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationDetails.<a href="/src/Auth0.MyOrganizationApi/OrganizationDetails/OrganizationDetailsClient.cs">UpdateAsync</a>(OrgDetails { ... }) -> WithRawResponseTask&lt;OrgDetailsRead&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update details for this Organization, such as display name and branding options. To learn more about Auth0 Organizations, read [Organizations](https://auth0.com/docs/manage-users/organizations).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationDetails.UpdateAsync(
    new OrgDetails
    {
        Name = "testorg",
        DisplayName = "Test Organization",
        Branding = new OrgBranding
        {
            LogoUrl = "https://example.com/logo.png",
            Colors = new OrgBrandingColors { Primary = "#000000", PageBackground = "#FFFFFF" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `OrgDetails` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Configuration
<details><summary><code>client.Organization.Configuration.<a href="/src/Auth0.MyOrganizationApi/Organization/Configuration/ConfigurationClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetConfigurationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the My Organization API configuration. Returns the `allowed_strategies`, `connection_deletion_behavior`, `organization_deletion_behavior`, and (when enabled) `third_party_client_access` settings. Identifier attributes such as `user_attribute_profile_id` and `connection_profile_id` are not included. Cache this information, as it does not change frequently.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Configuration.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization UserStores
<details><summary><code>client.Organization.UserStores.<a href="/src/Auth0.MyOrganizationApi/Organization/UserStores/UserStoresClient.cs">ListAsync</a>(ListOrganizationUserStoresRequestParameters { ... }) -> WithRawResponseTask&lt;ListUserStoresResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the user stores for the associated Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.UserStores.ListAsync(
    new ListOrganizationUserStoresRequestParameters
    {
        MemberAccessLevel = new List<OrganizationAccessLevelEnum?>()
        {
            OrganizationAccessLevelEnum.None,
        },
        IsEnabled = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationUserStoresRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Domains
<details><summary><code>client.Organization.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/DomainsClient.cs">ListAsync</a>(ListOrganizationDomainsRequestParameters { ... }) -> Pager&lt;OrgDomain&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of all pending and verified domains for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.ListAsync(
    new ListOrganizationDomainsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationDomainsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/DomainsClient.cs">CreateAsync</a>(CreateOrganizationDomainRequestContent { ... }) -> WithRawResponseTask&lt;OrgDomain&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a domain for an Auth0 Organization and optionally enable Organization Discovery for members during the user login flow
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.CreateAsync(
    new CreateOrganizationDomainRequestContent { Domain = "acme.com" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateOrganizationDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/DomainsClient.cs">GetAsync</a>(domainId) -> WithRawResponseTask&lt;OrgDomain&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the details of an Auth0 Organization domain using its unique domain ID, including the domain name and its current verification status.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.GetAsync("domain_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/DomainsClient.cs">DeleteAsync</a>(domainId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete an Auth0 Organization domain using its unique domain ID, including all associated details and verification status.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.DeleteAsync("domain_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/DomainsClient.cs">UpdateAsync</a>(domainId, UpdateOrganizationDomainRequestContent { ... }) -> WithRawResponseTask&lt;OrgDomain&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an Auth0 Organization domain. Currently only `use_for_organization_discovery` can be updated. The value must be one of the `allowed_values` configured in the Organization Template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.UpdateAsync(
    "domain_id",
    new UpdateOrganizationDomainRequestContent { UseForOrganizationDiscovery = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization IdentityProviders
<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">ListAsync</a>(ListOrganizationIdentityProvidersRequestParameters { ... }) -> WithRawResponseTask&lt;ListIdentityProvidersResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the comprehensive list of identity providers and their respective configurations associated with an Auth0 Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.ListAsync(
    new ListOrganizationIdentityProvidersRequestParameters
    {
        MemberAccessLevel = new List<OrganizationAccessLevelEnum?>()
        {
            OrganizationAccessLevelEnum.None,
        },
        IsEnabled = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationIdentityProvidersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">CreateAsync</a>(IdpKnownRequest { ... }) -> WithRawResponseTask&lt;IdpKnownResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new enterprise Identity Provider utilizing the specified configuration settings and details for this Auth0 Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.CreateAsync(
    new IdpOidcRequest
    {
        Name = "oidcIdp",
        Strategy = IdpOidcRequestStrategy.Oidc,
        Domains = new List<string>() { "mydomain.com" },
        DisplayName = "OIDC IdP",
        ShowAsButton = true,
        AssignMembershipOnLogin = false,
        IsEnabled = true,
        Options = new IdpOidcOptionsRequest
        {
            Type = IdpOidcOptionsTypeEnum.FrontChannel,
            ClientId = "a8f3b2e7-5d1c-4f9a-8b0d-2e1c3a5b6f7d",
            ClientSecret = "KzQp2sVxR8nTgMjFhYcEWuLoIbDvUoC6A9B1zX7yWqFjHkGrP5sQdLmNp",
            DiscoveryUrl = "https://{yourDomain}/.well-known/openid-configuration",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IdpKnownRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">GetAsync</a>(idpId) -> WithRawResponseTask&lt;IdpKnownResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.GetAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">DeleteAsync</a>(idpId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete an Identity Provider specified by ID from this Organization. This will remove the association and delete the underlying Identity Provider. Members will no longer be able to authenticate using this Identity Provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DeleteAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">UpdateAsync</a>(idpId, IdpUpdateKnownRequest { ... }) -> WithRawResponseTask&lt;IdpUpdateKnownResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the details of an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.UpdateAsync(
    "idp_id",
    new IdpOidcUpdateRequest
    {
        DisplayName = "OIDC IdP",
        ShowAsButton = true,
        AssignMembershipOnLogin = false,
        IsEnabled = true,
        Options = new IdpOidcOptionsRequest
        {
            Type = IdpOidcOptionsTypeEnum.FrontChannel,
            ClientId = "a8f3b2e7-5d1c-4f9a-8b0d-2e1c3a5b6f7d",
            ClientSecret = "KzQp2sVxR8nTgMjFhYcEWuLoIbDvUoC6A9B1zX7yWqFjHkGrP5sQdLmNp",
            DiscoveryUrl = "https://{yourDomain}/.well-known/openid-configuration",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `IdpUpdateKnownRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">UpdateAttributesAsync</a>(idpId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;IdpKnownResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Refresh the attribute mapping for an Identity Provider specified by ID for this Organization. Mappings are reset to the admin-defined defaults.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.UpdateAttributesAsync(
    "idp_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/IdentityProvidersClient.cs">DetachAsync</a>(idpId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove an Identity Provider specified by ID from this Organization. This only removes the association; the underlying Identity Provider is not deleted. Members will no longer be able to authenticate using this Identity Provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DetachAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Members
<details><summary><code>client.Organization.Members.<a href="/src/Auth0.MyOrganizationApi/Organization/Members/MembersClient.cs">ListAsync</a>(ListOrganizationMembersRequestParameters { ... }) -> Pager&lt;OrgMember&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of all members for this Organization. The `roles` field is only included for each member when the token also carries the `read:my_org:member_roles` scope; without that scope the `roles` field is omitted from the response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Members.ListAsync(
    new ListOrganizationMembersRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        From = "from",
        Take = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationMembersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Members.<a href="/src/Auth0.MyOrganizationApi/Organization/Members/MembersClient.cs">GetAsync</a>(userId, GetOrganizationMemberRequestParameters { ... }) -> WithRawResponseTask&lt;OrgMemberBase&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of a member specified by user ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Members.GetAsync(
    "user_id",
    new GetOrganizationMemberRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetOrganizationMemberRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Memberships
<details><summary><code>client.Organization.Memberships.<a href="/src/Auth0.MyOrganizationApi/Organization/Memberships/MembershipsClient.cs">DeleteMembershipsAsync</a>(DeleteOrganizationMembershipsRequestParameters { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove one member from this Organization. The underlying user account is not deleted.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Memberships.DeleteMembershipsAsync(
    new DeleteOrganizationMembershipsRequestParameters
    {
        Members = new List<string>() { "auth0|1234567890" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteOrganizationMembershipsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Invitations
<details><summary><code>client.Organization.Invitations.<a href="/src/Auth0.MyOrganizationApi/Organization/Invitations/InvitationsClient.cs">ListAsync</a>(ListMemberInvitationsRequestParameters { ... }) -> Pager&lt;MemberInvitation&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of all member invitations for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Invitations.ListAsync(
    new ListMemberInvitationsRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        From = "from",
        Take = 1,
        Sort = "sort",
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListMemberInvitationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Invitations.<a href="/src/Auth0.MyOrganizationApi/Organization/Invitations/InvitationsClient.cs">CreateAsync</a>(CreateMemberInvitationRequestContent { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;MemberInvitation&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create one or more member invitations for this Organization. If an active invitation already exists for a user, generating a new invitation will automatically revoke any outstanding invitations for that user. Roles specified in the payload will be granted to the user upon acceptance of the invitation.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Invitations.CreateAsync(
    new CreateMemberInvitationRequestContent
    {
        Invitees = new List<CreateMemberInvitationInvitee>()
        {
            new CreateMemberInvitationInvitee
            {
                Email = "user@example.com",
                Roles = new List<string>() { "rol_0000000000000001" },
            },
        },
        Inviter = new MemberInvitationInviter { Name = "Allison the Admin" },
        IdentityProviderId = "con_2CZPv6IY0gWzDaQJ",
        TtlSec = 3600,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateMemberInvitationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Invitations.<a href="/src/Auth0.MyOrganizationApi/Organization/Invitations/InvitationsClient.cs">DeleteAsync</a>(DeleteMemberInvitationsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revoke a set of member invitations specified by IDs for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Invitations.DeleteAsync(
    new DeleteMemberInvitationsRequestContent
    {
        Invitations = new List<string>()
        {
            "uinv_0000000000000001",
            "uinv_0000000000000002",
            "uinv_0000000000000003",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteMemberInvitationsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Invitations.<a href="/src/Auth0.MyOrganizationApi/Organization/Invitations/InvitationsClient.cs">GetAsync</a>(invitationId, GetMemberInvitationRequestParameters { ... }) -> WithRawResponseTask&lt;MemberInvitation&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of a member invitation specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Invitations.GetAsync(
    "invitation_id",
    new GetMemberInvitationRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invitationId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetMemberInvitationRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Roles
<details><summary><code>client.Organization.Roles.<a href="/src/Auth0.MyOrganizationApi/Organization/Roles/RolesClient.cs">ListAsync</a>(ListRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the list of roles available for binding to members and invitations for this Organization. Only roles made visible to this Organization by the Tenant Admin are returned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Roles.ListAsync(
    new ListRolesRequestParameters
    {
        From = "from",
        Take = 1,
        Name = "name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Configuration IdentityProviders
<details><summary><code>client.Organization.Configuration.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/Configuration/IdentityProviders/IdentityProvidersClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;IdentityProvidersConfig&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the [Connection Profile](https://auth0.com/docs/authenticate/enterprise-connections/connection-profile) for this application. When a User Attribute Profile is configured, each strategy also includes `user_attributes`: the fields an administrator must configure in their identity provider for that strategy, available before an identity provider exists. You should cache this information as it does not change frequently.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Configuration.IdentityProviders.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Configuration IdentityProviderInstructions
<details><summary><code>client.Organization.Configuration.IdentityProviderInstructions.<a href="/src/Auth0.MyOrganizationApi/Organization/Configuration/IdentityProviderInstructions/IdentityProviderInstructionsClient.cs">GetAsync</a>(strategy, GetIdentityProviderInstructionsRequestParameters { ... }) -> WithRawResponseTask&lt;GetIdentityProviderInstructionsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the step-by-step instructions a client should render to guide an administrator through creating an identity provider of the given strategy. The response describes an ordered list of pages, each containing an ordered list of content items. Content items are either Markdown prose or a reference to an interactive component the client is responsible for rendering. Instructions do not depend on any existing identity provider, so you should cache this information; it does not change frequently.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Configuration.IdentityProviderInstructions.GetAsync(
    IdpStrategyEnum.Adfs,
    new GetIdentityProviderInstructionsRequestParameters { Locale = IdpInstructionsLocaleEnum.En }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**strategy:** `IdpStrategyEnum` — The identity provider strategy.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetIdentityProviderInstructionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Configuration IdentityProviderProvisioningInstructions
<details><summary><code>client.Organization.Configuration.IdentityProviderProvisioningInstructions.<a href="/src/Auth0.MyOrganizationApi/Organization/Configuration/IdentityProviderProvisioningInstructions/IdentityProviderProvisioningInstructionsClient.cs">GetAsync</a>(strategy, GetIdentityProviderProvisioningInstructionsRequestParameters { ... }) -> WithRawResponseTask&lt;GetIdentityProviderProvisioningInstructionsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the step-by-step instructions a client should render to guide an administrator through setting up user provisioning for an identity provider of the given strategy. The response describes an ordered list of pages, each containing an ordered list of content items. Content items are either Markdown prose or a reference to an interactive component the client is responsible for rendering; components such as the SCIM endpoint URL and the bearer token are named rather than inlined, because the instructions themselves carry no organization-specific data. Instructions do not depend on any existing identity provider, so you should cache this information; it does not change frequently.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Configuration.IdentityProviderProvisioningInstructions.GetAsync(
    IdpStrategyEnum.Adfs,
    new GetIdentityProviderProvisioningInstructionsRequestParameters
    {
        Locale = IdpInstructionsLocaleEnum.En,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**strategy:** `IdpStrategyEnum` — The identity provider strategy.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetIdentityProviderProvisioningInstructionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Domains Verify
<details><summary><code>client.Organization.Domains.Verify.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/Verify/VerifyClient.cs">CreateAsync</a>(domainId) -> WithRawResponseTask&lt;OrgDomain&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Initiate the verification process for a domain specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.Verify.CreateAsync("domain_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Domains IdentityProviders
<details><summary><code>client.Organization.Domains.IdentityProviders.<a href="/src/Auth0.MyOrganizationApi/Organization/Domains/IdentityProviders/IdentityProvidersClient.cs">ListAsync</a>(domainId) -> WithRawResponseTask&lt;ListDomainIdentityProvidersResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the list of Identity Providers associated with a domain specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Domains.IdentityProviders.ListAsync("domain_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**domainId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization IdentityProviders Domains
<details><summary><code>client.Organization.IdentityProviders.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Domains/DomainsClient.cs">CreateAsync</a>(idpId, CreateIdpDomainRequestContent { ... }) -> WithRawResponseTask&lt;CreateIdpDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Associate a domain with an Identity Provider specified by ID for this Organization. The domain must be claimed and verified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Domains.CreateAsync(
    "idp_id",
    new CreateIdpDomainRequestContent { Domain = "my-domain.com" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateIdpDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Domains.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Domains/DomainsClient.cs">DeleteAsync</a>(idpId, domain) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a domain specified by name from an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Domains.DeleteAsync("idp_id", "domain");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**domain:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization IdentityProviders Provisioning
<details><summary><code>client.Organization.IdentityProviders.Provisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ProvisioningClient.cs">GetAsync</a>(idpId) -> WithRawResponseTask&lt;GetIdPProvisioningConfigResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the Provisioning Configuration for an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.GetAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Provisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ProvisioningClient.cs">CreateAsync</a>(idpId) -> WithRawResponseTask&lt;CreateIdPProvisioningConfigResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new Provisioning Configuration for an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.CreateAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Provisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ProvisioningClient.cs">DeleteAsync</a>(idpId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the Provisioning Configuration for an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.DeleteAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Provisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ProvisioningClient.cs">UpdateAttributesAsync</a>(idpId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;GetIdPProvisioningConfigResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Refresh the attribute mapping for the Provisioning Configuration of an Identity Provider specified by ID for this Organization. Mappings are reset to the admin-defined defaults.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.UpdateAttributesAsync(
    "idp_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization IdentityProviders DirectoryProvisioning
<details><summary><code>client.Organization.IdentityProviders.DirectoryProvisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/DirectoryProvisioning/DirectoryProvisioningClient.cs">GetAsync</a>(idpId) -> WithRawResponseTask&lt;DirectoryProvisioningConfig&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the Directory Provisioning Configuration for an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DirectoryProvisioning.GetAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.DirectoryProvisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/DirectoryProvisioning/DirectoryProvisioningClient.cs">CreateAsync</a>(idpId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;CreateDirectoryProvisioningResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Start the Google Workspace directory provisioning consent flow for an Identity Provider specified by ID for this Organization. Returns a `provisioning_ticket_url` — an Auth0-hosted ticket URL that the Organization administrator opens in a new tab, which redirects to the Google admin-consent screen to grant access. The directory synchronization configuration is not created at this point — it is created only once consent completes, which is detected by polling `POST /identity-providers/{idp_id}/directory-provisioning/verify`. Calling this endpoint again while a flow is in progress returns the existing ticket URL rather than starting a new one.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DirectoryProvisioning.CreateAsync(
    "idp_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.DirectoryProvisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/DirectoryProvisioning/DirectoryProvisioningClient.cs">DeleteAsync</a>(idpId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the Directory Provisioning Configuration for an Identity Provider specified by ID for this Organization. Succeeds with 204 even if no Directory Provisioning Configuration exists.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DirectoryProvisioning.DeleteAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.DirectoryProvisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/DirectoryProvisioning/DirectoryProvisioningClient.cs">UpdateAsync</a>(idpId, UpdateDirectoryProvisioningRequestContent { ... }) -> WithRawResponseTask&lt;DirectoryProvisioningConfig&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the Directory Provisioning Configuration for an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DirectoryProvisioning.UpdateAsync(
    "idp_id",
    new UpdateDirectoryProvisioningRequestContent { SynchronizeAutomatically = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateDirectoryProvisioningRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.DirectoryProvisioning.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/DirectoryProvisioning/DirectoryProvisioningClient.cs">VerifyAsync</a>(idpId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;VerifyDirectoryProvisioningResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Poll the status of the Google Workspace directory provisioning consent flow for an Identity Provider specified by ID for this Organization, at a minimum interval of 5000 ms. Returns `waiting` until the administrator completes consent, then `complete` once the directory synchronization configuration exists (with automatic synchronization initially disabled).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.DirectoryProvisioning.VerifyAsync(
    "idp_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization IdentityProviders Tests
<details><summary><code>client.Organization.IdentityProviders.Tests.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Tests/TestsClient.cs">CreateAsync</a>(idpId, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask&lt;CreateIdpTestResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Start a test of an Identity Provider specified by ID for this Organization. The test is created with status `in_progress`. Open the returned `test_url` to sign in with the Identity Provider; once sign-in completes, the status changes to `success` or `error`. If sign-in is not completed, the test remains `in_progress` until it expires. Retrieve the result by polling `GET /identity-providers/{idp_id}/tests/{test_id}`. Tests expire at `expires_at` and are then no longer available. Each call starts a new test; to retry a test (for example, if the URL expired or the tab was blocked), call this endpoint again. Only one test is kept per Identity Provider in the Organization: starting a test replaces the previous one, whose `id` and `test_url` stop working.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Tests.CreateAsync(
    "idp_id",
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Tests.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Tests/TestsClient.cs">GetAsync</a>(idpId, testId) -> WithRawResponseTask&lt;GetIdpTestResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve an Identity Provider test specified by ID, as returned by `POST /identity-providers/{idp_id}/tests`. Clients should poll at an interval of approximately 5000 ms until a terminal status (`success` or `error`) is returned. Tests expire at `expires_at`; once a test expires, or is replaced because a newer test was started for the same Identity Provider, this endpoint returns `404`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Tests.GetAsync("idp_id", "test_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**testId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization IdentityProviders Provisioning ScimTokens
<details><summary><code>client.Organization.IdentityProviders.Provisioning.ScimTokens.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ScimTokens/ScimTokensClient.cs">ListAsync</a>(idpId) -> WithRawResponseTask&lt;ListIdpProvisioningScimTokensResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of [SCIM tokens](https://auth0.com/docs/authenticate/protocols/scim/configure-inbound-scim#scim-endpoints-and-tokens) for the Provisioning Configuration of an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.ScimTokens.ListAsync("idp_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Provisioning.ScimTokens.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ScimTokens/ScimTokensClient.cs">CreateAsync</a>(idpId, CreateIdpProvisioningScimTokenRequestContent { ... }) -> WithRawResponseTask&lt;IdpScimTokenCreate&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new SCIM token for the Provisioning Configuration of an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.ScimTokens.CreateAsync(
    "idp_id",
    new CreateIdpProvisioningScimTokenRequestContent { TokenLifetime = 86400 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateIdpProvisioningScimTokenRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Provisioning.ScimTokens.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ScimTokens/ScimTokensClient.cs">GetAsync</a>(idpId, idpScimTokenId) -> WithRawResponseTask&lt;IdpScimTokenBase&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the metadata of a SCIM token specified by token ID for the Provisioning Configuration of an Identity Provider specified by ID for this Organization. The token value is never returned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.ScimTokens.GetAsync(
    "idp_id",
    "idp_scim_token_id"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**idpScimTokenId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.IdentityProviders.Provisioning.ScimTokens.<a href="/src/Auth0.MyOrganizationApi/Organization/IdentityProviders/Provisioning/ScimTokens/ScimTokensClient.cs">DeleteAsync</a>(idpId, idpScimTokenId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revoke a SCIM token specified by token ID for the Provisioning Configuration of an Identity Provider specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.IdentityProviders.Provisioning.ScimTokens.DeleteAsync(
    "idp_id",
    "idp_scim_token_id"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**idpId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**idpScimTokenId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Invitations Roles
<details><summary><code>client.Organization.Invitations.Roles.<a href="/src/Auth0.MyOrganizationApi/Organization/Invitations/Roles/RolesClient.cs">ListAsync</a>(invitationId) -> WithRawResponseTask&lt;GetMemberInvitationRolesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the roles assigned to a member invitation specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Invitations.Roles.ListAsync("invitation_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**invitationId:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organization Members Roles
<details><summary><code>client.Organization.Members.Roles.<a href="/src/Auth0.MyOrganizationApi/Organization/Members/Roles/RolesClient.cs">ListAsync</a>(userId, ListOrgMemberRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of roles assigned to a member specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Members.Roles.ListAsync(
    "user_id",
    new ListOrgMemberRolesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrgMemberRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Members.Roles.<a href="/src/Auth0.MyOrganizationApi/Organization/Members/Roles/RolesClient.cs">AssignAsync</a>(userId, OrganizationMemberRolesChangeRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign roles to a member specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Members.Roles.AssignAsync(
    "user_id",
    new OrganizationMemberRolesChangeRequestContent
    {
        RoleIds = new List<string>() { "rol_SO2j0sFo9NFa3F9w" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrganizationMemberRolesChangeRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organization.Members.Roles.<a href="/src/Auth0.MyOrganizationApi/Organization/Members/Roles/RolesClient.cs">UnassignAsync</a>(userId, OrganizationMemberRolesChangeRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove roles from a member specified by ID for this Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organization.Members.Roles.UnassignAsync(
    "user_id",
    new OrganizationMemberRolesChangeRequestContent
    {
        RoleIds = new List<string>() { "rol_SO2j0sFo9NFa3F9w" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `OrganizationMemberRolesChangeRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

