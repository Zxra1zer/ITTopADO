using Homework5.Options;
using Microsoft.Extensions.Options;

namespace Homework5.Services;
public class ApplicationInfoService
{
    private readonly ApplicationOptions _options;
    public ApplicationInfoService(IOptions<ApplicationOptions> options)
    {
        _options = options.Value;
    }
    public ApplicationOptions GetApplicationInfo()
    {
        return _options;
    }
}