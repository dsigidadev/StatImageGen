using HtmlAgilityPack;

namespace StatImageGen.Api.Core;

public interface IStatisticsHtmlBuilder
{
    public IStatisticsHtmlBuilder WithTemplate(string path);
    IStatisticsHtmlBuilder WithTemplate(HtmlDocument htmlTemplate);
    public IStatisticsHtmlBuilder WithAvatar(string imageUri);
    public IStatisticsHtmlBuilder WithNickname(string nickname);
    public IStatisticsHtmlBuilder WithLevel(int level);
    public IStatisticsHtmlBuilder WithRole(string role);
    IStatisticsHtmlBuilder WithXp(int min, int max, int amount);
    public string Build();
}