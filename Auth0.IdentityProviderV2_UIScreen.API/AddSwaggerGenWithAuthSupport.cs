using Microsoft.OpenApi;
using System.Reflection.Metadata;

namespace Auth0.IdentityProviderV2_UIScreen.API
{
    public static class ServiceCollectionExtensions        
    {
        public static IServiceCollection AddSwaggerGenWithAuthSupport(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Auth0 Identity Provider API", Version = "v1" });

                c.AddSecurityDefinition("Auth0-UI", new OpenApiSecurityScheme  // Buradaki schema Name: Auth0-UI adı ile aşağıda OpenApiSecuritySchemeReference içerisinde verilen aynı olmalı!
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri("https://dev-b7s02c4hls7pc302.us.auth0.com/authorize"),
                            TokenUrl = new Uri("https://dev-b7s02c4hls7pc302.us.auth0.com/oauth/token"),
                            Scopes = new Dictionary<string, string>
                            {
                                { "openid", "openid" },
                                { "profile", "profile" }
                            }
                        }
                    }
                });

                c.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("Auth0-UI", document),
                        []
                    }
                });
            });

            return services;
        }
    }
}
