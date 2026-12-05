# Auth0 Identity Provider API

Auth0 ile kullanıcı kaydı ve giriş örneklerini, JWT doğrulamasını ve Swagger UI üzerinden etkileşimli OAuth 2.0 yetkilendirmesini gösteren ASP.NET Core Web API projesi.

## Özellikler

- Auth0 Database Connection kullanarak kullanıcı kaydı (`/register`)
- Auth0 Resource Owner Password Realm akışını kullanan örnek giriş (`/login`)
- Auth0 tarafından imzalanan access token'ların JWT Bearer ile doğrulanması
- Swagger UI üzerinden Auth0'nun giriş/onay ekranına yönlendiren Authorization Code + PKCE akışı
- Swagger UI'da yetkilendirilmiş istekler için `Authorization: Bearer <access_token>` başlığının otomatik eklenmesi
- Yetki gerektiren örnek servisler: `/auth-test` ve `/products`

## Teknoloji

- .NET 10
- ASP.NET Core Minimal API
- Auth0
- Swashbuckle / Swagger UI
- JWT Bearer Authentication

## Auth0 yapılandırması

Projede kullanılan Auth0 uygulama ayarlarını Auth0 Dashboard üzerinden kontrol edin:
https://auth0.com/

[Auth0 uygulama ayarları](https://manage.auth0.com/dashboard/us/dev-b7s02c4hls7pc302/applications/6oQn5GeS8h7sB1TBJ9rVE4NbyTg0FYSV/urls)

Uygulama şu Auth0 tenant bilgileriyle yapılandırılmıştır:

| Ayar | Değer |
|---|---|
| Domain / Issuer | `https://dev-b7s02c4hls7pc302.us.auth0.com/` |
| API audience | `my-test-api` |
| Swagger OAuth uygulaması | `6oQn5GeS8h7sB1TBJ9rVE4NbyTg0FYSV` |
| Database connection örneği | `Username-Password-Authentication` |

Auth0 Dashboard'da API'nizin Identifier değeri `my-test-api` olmalı veya `Program.cs` içindeki `Audience` ve Swagger'ın `audience` değeri oluşturduğunuz API Identifier ile aynı olacak şekilde güncellenmelidir. Swagger OAuth uygulaması için Authorization Code akışını etkinleştirin. Swagger UI tarayıcıda çalışan bir istemci olduğundan PKCE kullanın; istemci sırrını tarayıcıya veya kaynak koda koymayın.

ÖnemliNot!: my-test-api değeri oluşturulan uygulamaya ait access yetkisi olan bir API'nin identifier'ı olmalıdır. Auth0 Dashboard'da API oluşturup uygulamaya access yetkisi verin ve identifier'ı `Program.cs` içindeki `Audience` ve Swagger UI'daki `audience` ile eşleştirin.

Ör: Burada;
client_id: Z0KCsihozKHhhFzVgUd58aLbMylXa3tt uygulama adı: my-first-auth-app bu benim oluşturduğum uygulamadır. 
bu uygulamaya ait access yetkisi olan API'nin identifier'ı: my-test-api
Eğer bir API oluşturmazsanız; Login servisini ve Swagger UI'daki Authorize akışı Auth0 giriş ekranına yönlendirme yapmaz ve Swagger UI'da yetkilendirilmiş istekler için token alamazsınız.


### Yerel geliştirme URL'leri

`Properties/launchSettings.json` tarafından tanımlanan adresler:

- HTTP: `http://localhost:5135`
- HTTPS: `https://localhost:7151`
- Swagger UI: `http://localhost:5135/swagger` veya `https://localhost:7151/swagger`

Auth0 uygulamasının **Allowed Callback URLs** ayarına kullandığınız profile göre aşağıdaki callback adreslerini ekleyin:

- `http://localhost:5135/swagger/oauth2-redirect.html`
- `https://localhost:7151/swagger/oauth2-redirect.html`

Kullandığınız yerel adresleri ayrıca **Allowed Web Origins** ve gerekiyorsa **Allowed Origins (CORS)** ayarlarına ekleyin:

- `http://localhost:5135`
- `https://localhost:7151`

Port veya protokol değişirse Auth0 Dashboard'daki adresleri de güncelleyin. Callback URL birebir eşleşmelidir; aksi halde Auth0 `Callback URL mismatch` hatası verir.

## Çalıştırma

.NET 10 SDK kurulu olmalıdır. Depo kökünden:

```bash
dotnet restore Auth0.IdentityProviderV2_UIScreen.API/Auth0.IdentityProviderV2_UIScreen.API.csproj
dotnet run --project Auth0.IdentityProviderV2_UIScreen.API/Auth0.IdentityProviderV2_UIScreen.API.csproj
```

Uygulama başladıktan sonra terminalde bildirilen URL'lerden birini açıp `/swagger` yoluna gidin. Visual Studio kullanıyorsanız `http` veya `https` çalıştırma profilini başlatın; profiller Swagger UI'ı açacak şekilde ayarlanmıştır.

## Kullanım akışları

### 1. Kullanıcı kaydı: `/register`

`GET /register`, Auth0 `dbconnections/signup` adresine örnek bir kayıt isteği gönderir ve Auth0 yanıtını istemciye döndürür. Mevcut kodda kayıt bilgileri istek gövdesinden alınmıyor; demo amaçlı sabit değerler kullanılıyor. Bu nedenle endpoint'i gerçek kullanıcı kaydı için doğrudan kullanmayın. Gerçek uygulamada kullanıcı bilgilerini güvenli bir istek modeliyle alın, sunucu tarafında doğrulayın ve parolaları loglamayın. Kayıt işlemi için uygun HTTP metodu olarak `POST` kullanılması gerekir.

Swagger'daki OAuth giriş akışı kullanıcı kaydını kendiliğinden yapmaz. Kullanıcı daha önce Auth0'da kayıtlı değilse önce kayıt olun veya Auth0 Universal Login ekranındaki sign-up seçeneğini etkinleştirin.

### 2. Örnek kullanıcı adı/parola girişi: `/login`

`GET /login`, mevcut kodda Auth0 `/oauth/token` uç noktasına Resource Owner Password Realm grant isteği gönderir. Örnek, `Username-Password-Authentication` bağlantısını kullanır ve Auth0 yanıtını (başarılıysa token alanlarını da içeren JSON'u) döndürür. Giriş bilgileri mevcut örnekte sabit yazıldığı için bu endpoint üretim amaçlı değildir. Ayrıca bu akış kullanıcıyı Auth0'nun barındırdığı giriş ekranına yönlendirmez.

### 3. Swagger UI ile Auth0 giriş ekranı ve API yetkilendirmesi

Swagger UI'daki **Authorize** düğmesi `/register` ve `/login` endpoint'lerinden ayrıdır. Bu yol kullanıcıyı Auth0'nun OAuth yetkilendirme akışına yönlendirir:

1. Swagger UI'da **Authorize** seçilir.
2. Tarayıcı, yapılandırılmış `client_id`, `audience=my-test-api` ve izin verilen kapsamlarla Auth0 `/authorize` adresine yönlendirilir. PKCE için Swagger UI bir code verifier/challenge çifti oluşturur.
3. Auth0 Universal Login ekranında kullanıcı oturum açar ve istenen yetkilendirmeyi onaylar.
4. Auth0, tarayıcıyı Swagger callback adresine bir authorization code ile geri yönlendirir.
5. Swagger UI, PKCE doğrulamasıyla kodu Auth0 `/oauth/token` adresinde access token ile değiştirir.
6. Yetkilendirme tamamlanınca Swagger UI token'ı korur. Korumalı bir endpoint için **Try it out** ardından **Execute** seçildiğinde Swagger UI isteğe `Authorization: Bearer <access_token>` başlığını otomatik ekler.
7. API, JWT'nin imzasını, issuer ve audience değerlerini Auth0 metaverisinden alınan anahtarlarla doğrular. Token geçerliyse endpoint çalışır; değilse istek reddedilir.

`Authorize` işlemi token'ı alır ve sonraki Swagger API çağrılarında kullanıma hazırlar; tek başına tüm servisleri çağırmaz. Her endpoint'i Swagger UI'da **Execute** ile çalıştırın. Token süresi dolarsa **Authorize** ile yeniden giriş yapın.

### 4. Yetkili ve genel endpoint'ler

| Metot | Yol | Yetkilendirme | Açıklama |
|---|---|---|---|
| GET | `/register` | Gerekmez | Auth0 Database Connection kayıt örneği; mevcut hali sabit demo verisi kullanır. |
| GET | `/login` | Gerekmez | Password Realm grant ile token alma örneği; mevcut hali sabit demo verisi kullanır. |
| GET | `/auth-test` | Gerekir | Geçerli access token ile API'nin yanıt verdiğini doğrular. |
| GET | `/products` | Gerekir | Örnek ürün listesini döndürür. |

`/auth-test` ve `/products` endpoint'leri `.RequireAuthorization()` ile korunur. Swagger üzerinden bu endpoint'lere erişmeden önce Authorize akışını tamamlayın.

## Güvenlik notları

- Mevcut kaynak kodda istemci sırrı ve test kullanıcı bilgileri sabit değer olarak yer alıyor. Bunları README'ye veya başka bir herkese açık dosyaya kopyalamayın. Kaynak kodda bulunan sırları açığa çıkmış kabul edip Auth0 Dashboard'dan yenileyin/iptal edin; gerçek sırları User Secrets, ortam değişkenleri veya bir secret manager üzerinden sağlayın.
- Swagger UI tarayıcıda çalıştığı için uygulama istemci sırrı gizli tutulamaz. PKCE kullanan bir public client yapılandırın ve istemci sırrını Swagger UI'a vermeyin. Mevcut `Program.cs` içindeki `OAuthClientSecret` yapılandırmasını production dağıtımından önce kaldırın ve Auth0 uygulama tipinizle akış ayarlarını doğrulayın.
- Password Realm / Resource Owner Password grant, Universal Login yönlendirmeli tarayıcı akışının alternatifi değildir ve genel olarak yeni kullanıcı giriş akışlarında tercih edilmemelidir. `/login` yalnızca mevcut demo örneğidir; etkileşimli Swagger girişi için **Authorize** akışını kullanın.
- `/register` ve `/login` şu an kullanıcı girdisi almayan `GET` endpoint'leridir. Üretimde bu tasarımı kullanmayın; gizli bilgileri ve parolaları loglamayın, istekleri doğrulayın, rate limit uygulayın ve uygun HTTP metotlarını kullanın.
- Test veya gerçek kullanıcı parolalarını depoda tutmayın. Bu örnekte kaynakta tanımlı test kimlik bilgileri varsa bunları kullanmayı bırakın ve değiştirin.

## Yapılandırmanın kaynak kodu

- `Program.cs`: JWT Bearer doğrulaması, Auth0 issuer/audience, Swagger UI OAuth istemci ayarları ve minimal API endpoint'leri.
- `AddSwaggerGenWithAuthSupport.cs`: Swagger OAuth 2.0 Authorization Code akışı, Auth0 authorize/token URL'leri ve OpenAPI güvenlik şeması.
- `Properties/launchSettings.json`: Yerel HTTP/HTTPS adresleri ve geliştirme başlatma profilleri.

Faydalandığım Video: https://www.youtube.com/watch?v=SjPAeviaRc4

