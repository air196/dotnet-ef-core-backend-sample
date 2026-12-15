namespace ApiTemplate.CA.Infrastructure.Configuration;

public class CorsSettings
{
    public static string SectionName => "CorsSettings";

    public bool AnyOrigins { get; set; } = false;
    public string[] Origins { get; set; } = [];

    public bool AnyMethods { get; set; } = false;
    public string[] Methods { get; set; } = [];

    public bool AnyHeaders { get; set; } = false;
    public string[] Headers { get; set; } = [];

    public bool AllowCredentials { get; set; } = false;
}