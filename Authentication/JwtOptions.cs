namespace GAM106.Authentication;

public class JwtOptions
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "GAM106";
    public string Audience { get; set; } = "GAM106";
    public int ExpiryMinutes { get; set; } = 60;
}
