using ErrorOr;
using HtmlAgilityPack;

namespace StatImageGen.Api.Core;

public interface ITemplateService
{
    Task<ErrorOr<HtmlDocument>> GetTemplateAsync(string name);
}