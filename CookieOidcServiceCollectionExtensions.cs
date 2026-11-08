using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using lmi.external.ui.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

internal static partial class CookieOidcServiceCollectionExtensions
{
    public static IServiceCollection ConfigureCookieOidc(this IServiceCollection services, string cookieScheme, string oidcScheme)
    {
        //services.AddSingleton<CookieOidcRefresher>();
        //services.AddOptions<CookieAuthenticationOptions>(cookieScheme).Configure<CookieOidcRefresher>((cookieOptions, refresher) =>
        //{
        //    cookieOptions.Events.OnValidatePrincipal = context => refresher.ValidateOrRefreshCookieAsync(context, oidcScheme);
        //});
        services.AddOptions<OpenIdConnectOptions>(oidcScheme).Configure(oidcOptions =>
        {
            oidcOptions.Scope.Clear();
            oidcOptions.Scope.Add(OpenIdConnectScope.OpenId);
            oidcOptions.Scope.Add(OpenIdConnectScope.Profile);
            oidcOptions.Scope.Add(OpenIdConnectScope.Email);
            // Request a refresh_token.
           //oidcOptions.Scope.Add(OpenIdConnectScope.OfflineAccess);
            // Store the refresh_token.
            oidcOptions.SaveTokens = true;


            // Optional: See the claims issued
            oidcOptions.GetClaimsFromUserInfoEndpoint = true;
        });
        return services;
    }
}
