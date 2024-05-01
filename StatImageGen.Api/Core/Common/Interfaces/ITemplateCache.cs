using ErrorOr;
using HtmlAgilityPack;

namespace StatImageGen.Api.Core;

public interface ITemplateCache
{
    ErrorOr<HtmlDocument> LoadHtml(string key, string path);
    ErrorOr<HtmlDocument> GetHtml(string key);

}