using Microsoft.Extensions.Configuration;
namespace Homework5.Configuration;

public static class YamlConfigurationExtensions
{
    public static IConfigurationBuilder AddYamlFile(
        this IConfigurationBuilder builder,
        string path,
        bool required = true)
    {
        var fullPath = Path.IsPathRooted(path)
            ? path
            : Path.Combine(Directory.GetCurrentDirectory(), path);
        if (required && !File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                $"Required YAML configuration file '{fullPath}' was not found.");
        }
        if (!required && !File.Exists(fullPath))
        {
            return builder;
        }
        var source = new YamlConfigurationSource(fullPath);
        builder.Add(source);
        return builder;
    }
}