using Auth0.IdentityProviderV2_UIScreen.API;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenWithAuthSupport();  // AddSwaggerGen configration ayarları burada yapıldı!

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

builder.Services.AddAuthentication().AddJwtBearer(options =>
{
    options.Audience = "my-test-api"; // https://manage.auth0.com/ üzerinden API oluşturup(ona application access yetkisi de verip) audience kısmını buraya yazıyoruz.
    options.MetadataAddress = "https://dev-b7s02c4hls7pc302.us.auth0.com/.well-known/openid-configuration"; // Auth0 domain adresi
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidIssuer = "https://dev-b7s02c4hls7pc302.us.auth0.com/" // Auth0 domain adresi
    };
});


builder.Services.AddAuthorization();


var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.UseCors("AllowAll");
app.MapScalarApiReference();

app.UseSwagger();
app.UseSwaggerUI(opt =>
{
    opt.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth0 Identity Provider API v1");
    opt.RoutePrefix = "swagger";

    opt.OAuthClientId("6oQn5GeS8h7sB1TBJ9rVE4NbyTg0FYSV");
    opt.OAuthClientSecret("Ghq8bdm-kzys8B3E9HKlCXnNf_aoQUHqsgL0Lxoy_q-eVTaZC8vQTNFiWnZD4mDa");
    opt.OAuthUsePkce();

    opt.OAuthAdditionalQueryStringParams(new Dictionary<string, string>
    {
        ["audience"] = "my-test-api" // https://manage.auth0.com/ üzerinden API oluşturup(ona application access yetkisi de verip) audience kısmını buraya yazıyoruz.
    });

});

app.MapGet("/register", async (IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) =>
{
    var client = httpClientFactory.CreateClient("Auth0-Register");

    var registerPayload = new Dictionary<string, object>
    {
        ["client_id"] = "Z0KCsihozKHhhFzVgUd58aLbMylXa3tt",
        ["username"] = "ahmetdilli",
        ["email"] = "ahmetdilliblgsyr@gmail.com",
        ["password"] = "Password12!",
        ["connection"] = "Username-Password-Authentication"
    };

    var request = new HttpRequestMessage(HttpMethod.Post,
            "https://dev-b7s02c4hls7pc302.us.auth0.com/dbconnections/signup")
    {
        Content = JsonContent.Create(registerPayload)
    };


    var message = await client.SendAsync(request, cancellationToken);

    var responseContent = await message.Content.ReadAsStringAsync(cancellationToken);

    return Results.Content(content: responseContent,
        contentType: "application/json",
        contentEncoding: Encoding.UTF8,
        statusCode: (int)message.StatusCode);
});


app.MapGet("/login", async (IHttpClientFactory httpClientFactory, CancellationToken cancellationToken) =>
{
    var client = httpClientFactory.CreateClient("Auth0-Login");

    var loginPayload = new Dictionary<string, string>
    {
        ["client_id"] = "Z0KCsihozKHhhFzVgUd58aLbMylXa3tt",
        ["client_secret"] = "bfBFjb3t_poH4LOOO14tElgO22571K9qlG1FjdiCzp0VtBU5RnZZxrgMJNsQC1sN",
        ["username"] = "ahmetdilliblgsyr@gmail.com", // kullanıcı adı bilgisine email eklenmeli. Yoksa login işlemi başarısız olur.
        ["password"] = "Password12!",
        ["audience"] = "my-test-api",  //https://manage.auth0.com/ üzerinden API oluşturup(ona application access yetkisi de verip) audience kısmını buraya yazıyoruz.
        ["realm"] = "Username-Password-Authentication",
        ["grant_type"] = "http://auth0.com/oauth/grant-type/password-realm",
        ["scope"] = "openid profile email"
    };

    var request = new HttpRequestMessage(HttpMethod.Post,
            "https://dev-b7s02c4hls7pc302.us.auth0.com/oauth/token")
    {
        Content = new FormUrlEncodedContent(loginPayload)
    };

    var message = await client.SendAsync(request, cancellationToken);

    var responseContent = await message.Content.ReadAsStringAsync(cancellationToken);


    return Results.Content(content: responseContent,
        contentType: "application/json",
        contentEncoding: Encoding.UTF8,
        statusCode: (int)message.StatusCode);
});


// Test endpoint to verify that the API is working correctly
app.MapGet("/auth-test", async () =>
{
    return Results.Ok(new
    {
        Message = "Auth0 Identity Provider API is working correctly."
    });

}).RequireAuthorization();


app.MapGet("/products", () => new[] { "Product 1", "Product 2", "Product 3" })
    .RequireAuthorization();


app.Run();
