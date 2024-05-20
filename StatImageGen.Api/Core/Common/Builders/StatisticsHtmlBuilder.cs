using HtmlAgilityPack;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Common.Builders;

public class StatisticsHtmlBuilder : IStatisticsHtmlBuilder
{
    private HtmlDocument _htmlDoc;
    private HtmlNodeCollection _paragraphs => _htmlDoc.DocumentNode.SelectNodes("//p");

    private const int ROLE_INDEX = 0;
    private const int LEVEL_INDEX = 2;
    private const int NICKNAME_INDEX = 0;
    private const int XP = 3;
    private const int XP_MAX_INDEX = 4;

    public IStatisticsHtmlBuilder WithTemplate(string path)
    {
        _htmlDoc = new();
        _htmlDoc.Load(path);
        ArgumentNullException.ThrowIfNull(_paragraphs);
        return this;
    }

    public IStatisticsHtmlBuilder WithTemplate(HtmlDocument htmlTemplate)
    {
        _htmlDoc = htmlTemplate;
        return this;
    }

    public IStatisticsHtmlBuilder WithAvatar(string imageUri)
    {
        HtmlNode imgNode = _htmlDoc.DocumentNode.SelectSingleNode("//img");
        ArgumentNullException.ThrowIfNull(imgNode);
        imgNode.SetAttributeValue("src", imageUri);
        return this;
    }

    public IStatisticsHtmlBuilder WithNickname(string nickname)
    {
        ArgumentNullException.ThrowIfNull(nickname);
        ParagraphNullValidator(NICKNAME_INDEX);
        var node = _htmlDoc.DocumentNode.SelectNodes("//span");
        node[0].InnerHtml = nickname;
        return this;
    }

    public IStatisticsHtmlBuilder WithLevel(int level)
    {
        ParagraphNullValidator(LEVEL_INDEX);
        _paragraphs[LEVEL_INDEX].InnerHtml = level.ToString();
        return this;
    }

    public IStatisticsHtmlBuilder WithRole(string role)
    {
        ParagraphNullValidator(ROLE_INDEX);
        var roleNode = _paragraphs[ROLE_INDEX];
        roleNode.ChildNodes[0].InnerHtml = role;
        return this;
    }

    public IStatisticsHtmlBuilder WithXp(int min, int max, int amount)
    {
        MinMaxXpValidator(min, max);
        _paragraphs[XP].InnerHtml = amount.ToString();
        _paragraphs[XP_MAX_INDEX].InnerHtml = $"{max} ОВ";
        int proc = PercentageLevelCalculator.Calculate(min, max,amount);

        SetNewWidthToProgressBar(proc);

        return this;
    }

    public string Build()
    {
        return _htmlDoc.DocumentNode.OuterHtml;
    }

    private void SetNewWidthToProgressBar(int newWidth)
    {
        var progressBars = _htmlDoc.DocumentNode
            .SelectNodes("//div[@class='progress-bar']");
        ArgumentNullException.ThrowIfNull(progressBars);

        HtmlNode progressBar = _htmlDoc.DocumentNode.SelectSingleNode("//div[contains(@class, 'progress-bar')]/div");
        ArgumentNullException.ThrowIfNull(progressBars);

        string newStyle = $"width: {newWidth}%;";
        progressBar.SetAttributeValue("style", newStyle);
    }
    private void MinMaxXpValidator(int min, int max)
    {
        if (min > max)
            throw new Exception($"Max xp is less than min");
    }
    private void ParagraphNullValidator(int indexOfElement)
    {
        ArgumentNullException.ThrowIfNull(_paragraphs[indexOfElement]);
    }
}