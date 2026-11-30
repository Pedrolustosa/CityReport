using CityReport.Application.Auth.Dtos;

namespace CityReport.Application.Interfaces.Email;

public interface IEmailTemplateRenderer
{
    RenderedEmailDto Render(string templateName, IReadOnlyDictionary<string, string> values);
}
