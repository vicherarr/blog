namespace Portfolio.Api.Configuration;

public class BlobStorageOptions
{
    public const string SectionName = "BlobStorage";
    public string ConnectionString { get; set; } = "UseDevelopmentStorage=true";
    public string ContainerName { get; set; } = "media";
    public bool CreateIfNotExists { get; set; } = true;
}
