using IPNetwork = System.Net.IPNetwork;
using Microsoft.AspNetCore.HttpOverrides;

namespace TeamFlow.Api.Extensions;

public static class ReverseProxyExtensions
{
    // Docker'da istek nginx üzerinden gelir: RemoteIpAddress nginx'in IP'si, scheme "http" olur.
    // nginx gerçek istemci IP'sini X-Forwarded-For'a, "https"i X-Forwarded-Proto'ya yazar.
    // Bunları okumazsak login rate limit'i herkesi tek IP sayar: biri limiti doldurunca herkes kilitlenir.
    public static WebApplication UseReverseProxyHeaders(this WebApplication app)
    {
        var options = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        };

        // Header'a sadece güvendiğimiz proxy'den gelirse inanılır; yoksa herkes sahte IP yazıp limiti atlatır.
        // Loopback varsayılan olarak güvenilir; nginx docker'ın özel ağında (172.16.0.0/12 vb.).
        options.KnownIPNetworks.Add(IPNetwork.Parse("10.0.0.0/8"));
        options.KnownIPNetworks.Add(IPNetwork.Parse("172.16.0.0/12"));
        options.KnownIPNetworks.Add(IPNetwork.Parse("192.168.0.0/16"));

        app.UseForwardedHeaders(options);
        return app;
    }
}
