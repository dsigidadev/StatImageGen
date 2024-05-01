using ErrorOr;
using HtmlAgilityPack;
using Microsoft.Extensions.Caching.Memory;

namespace StatImageGen.Api.Core.Services;

public class TemplateCache(IMemoryCache memoryCache) : ITemplateCache
{
    public ErrorOr<HtmlDocument> LoadHtml(string key, string path)
    {
        if (!File.Exists(path))
            return Error.Failure("File not found");

        string html = File.ReadAllText(path);
        var htmlDoc = new HtmlDocument();
        htmlDoc.Load(path);
        memoryCache.Set(key, htmlDoc);
        return htmlDoc;
    }

    public ErrorOr<HtmlDocument> GetHtml(string key)
    {
        var doc = memoryCache.Get<HtmlDocument>(key);
        if (doc is null) return Error.Failure("Not found");
        return doc;
    }
}