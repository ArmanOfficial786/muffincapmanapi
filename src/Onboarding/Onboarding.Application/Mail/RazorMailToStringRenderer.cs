using RazorLight;

namespace Onboarding.Application.Mail;

public class RazorMailToStringRenderer
{
    private readonly RazorLightEngine _engine;

    public RazorMailToStringRenderer()
    {
        _engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(Directory.GetCurrentDirectory())
            .UseMemoryCachingProvider()
            .Build();
    }

    public async Task<string> RenderTemplateToStringAsync<TModel>(string templatePath, TModel model)
    {
        string templateKey = Path.GetFileName(templatePath);
        string templateContent = await File.ReadAllTextAsync(templatePath);
        string result = await _engine.CompileRenderStringAsync(templateKey, templateContent, model);
        return result;
    }
}
