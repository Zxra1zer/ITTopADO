using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "Public"
});
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapStaticAssets();
var sharedPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "SharedFiles"));
Directory.CreateDirectory(sharedPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(sharedPath),
    RequestPath = "/shared"
});
app.Run();
