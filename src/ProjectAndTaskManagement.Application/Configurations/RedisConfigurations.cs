namespace ProjectAndTaskManagement.Application.Configurations;

public class RedisConfigurations
{
    public const string SectionName = "Redis";

    public string InstanceName { get; set; } = string.Empty;
    public int DefaultCacheDurationInMinutes { get; set; }
}
