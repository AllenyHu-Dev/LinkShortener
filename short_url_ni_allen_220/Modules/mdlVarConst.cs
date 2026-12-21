using Microsoft.Extensions.Configuration;

namespace short_url_ni_allen_220.Modules
{
    public static class mdlVarConst
    {
        private static IConfiguration _configuration;

        public static void Configure(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static string connection_string =>
            _configuration?.GetConnectionString("ShortUrlDb");

        public static string BaseShortUrl =>
            _configuration?["AppSettings:BaseShortUrl"] ?? "https://localhost:44344/api/GetShortURL?short_code=";
    }
}
