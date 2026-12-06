using Microsoft.Extensions.Configuration;
namespace Homework5.Configuration;

public class YamlConfigurationSource : IConfigurationSource
{
    public string Path { get; set; }
    public YamlConfigurationSource(string path)
    {
        Path = path;
    }
    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new YamlConfigurationProvider(Path);
    }
}