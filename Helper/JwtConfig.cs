namespace Ngulik.Helper
{
    public class JwtConfig
    {
        public string? secretKey { get; set; }
        public string? issuer { get; set; }
        public string? audience { get; set; }
        public int expiryInMinutes { get; set; }
    }
}
