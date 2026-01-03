using Duende.IdentityServer.Models;
using Duende.IdentityServer;

namespace DummyOidcServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            // No API scopes for now; identity-only
        };

    public static IEnumerable<Client> Clients =>
        new Client[]
        {
            new Client
            {
                ClientId = "ClientId",
                ClientName = "Waleed Client (Dummy)",
                AllowedGrantTypes = GrantTypes.Code,  // Authorization Code flow (suitable for confidential clients)
                ClientSecrets =
                {
                    new Secret("ClientSecret".Sha256())  // Your exact secret, hashed
                },
                RequireClientSecret = true,
                RequirePkce = true,  // Recommended for security
                RedirectUris =
                {
                   "https://localhost:4201/signin-oidc",
                    "https://localhost:7000/signin-oidc"// Add this (matches your error) // Adjust to your .NET backend's callback URL
                },
                PostLogoutRedirectUris =
                {
                    "https://localhost:4201/signout-callback-oidc",
                    "https://localhost:7000/signin-oidc" // Adjust similarly
                },

                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile
                },
                AllowOfflineAccess = true  // Enables refresh tokens if needed
            }
        };
}
