using YamlDotNet.RepresentationModel;

namespace Homework5.Configuration;

public class YamlConfigurationProvider : ConfigurationProvider
{
    private readonly string _filePath;
    public YamlConfigurationProvider(string filePath)
    {
        _filePath = filePath;
    }

    public override void Load()
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException(
                $"Configuration file '{_filePath}' was not found.");
        }

        try
        {
            var yaml = new YamlStream();

            using var reader = new StreamReader(_filePath);

            yaml.Load(reader);

            if (yaml.Documents.Count == 0)
            {
                Data = new Dictionary<string, string?>();
                return;
            }

            if (yaml.Documents[0].RootNode is not YamlMappingNode root)
            {
                throw new FormatException(
                    "The YAML root element must be a mapping.");
            }

            var data = new Dictionary<string, string?>();

            FlattenYaml(root, string.Empty, data);

            Data = data;
        }
        catch (YamlDotNet.Core.YamlException exception)
        {
            throw new FormatException(
                $"Invalid YAML configuration file: {_filePath}",
                exception);
        }
    }

    private void FlattenYaml(
        YamlMappingNode node,
        string prefix,
        Dictionary<string, string?> data)
    {
        foreach (var entry in node.Children)
        {
            var key = ((YamlScalarNode)entry.Key).Value;

            if (key is null)
            {
                throw new FormatException("YAML keys cannot be null.");
            }

            var fullKey = string.IsNullOrEmpty(prefix)
                ? key
                : $"{prefix}:{key}";

            if (entry.Value is YamlMappingNode mappingNode)
            {
                FlattenYaml(mappingNode, fullKey, data);
            }
            else if (entry.Value is YamlScalarNode scalarNode)
            {
                data[fullKey] = scalarNode.Value;
            }
        }
    }
    }
