using System.Linq.Expressions;
using ErrorOr;
using HtmlAgilityPack;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Services;

public class TemplateService : ITemplateService
{
    private readonly IRepository<Template> _templateRepository;
    private readonly ITemplateCache _templateCache;

    public TemplateService(IUnitOfWork unitOfWork, ITemplateCache templateCache)
    {
        _templateCache = templateCache;
        _templateRepository = unitOfWork.GetRepository<Template>();
    }
     
    public async Task<ErrorOr<HtmlDocument>> GetTemplateAsync(string name)
    {
        var template = _templateCache.GetHtml(name);
        if (!template.IsError) return template;

        var templateFromDb = await _templateRepository.GetFirstOrDefaultAsync(
            FindByNameAndNotHidden(name),
            tracked: false);
        if (templateFromDb is null) return Error.Failure("Template not found");
        
        var newTeamplate = _templateCache.LoadHtml(templateFromDb.Name, templateFromDb.Path);
        if (newTeamplate.IsError) return Error.Failure("Template init error");
        return newTeamplate;
    }

    private Expression<Func<Template, bool>> FindByNameAndNotHidden(string name)
        => t => t.Name == name && t.Hidden != true;
}