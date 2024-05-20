using ErrorOr;
using HtmlAgilityPack;
using MediatR;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Features;

public record CreateStatisticsCardRequest(
    long UserId,
    string Username,
    string UserAvatar,
    string UserRole,
    uint AmountOfXp,
    uint Level,
    int MinLimit,
    int MaxLimit) : IRequest<ErrorOr<string>>;

public class CreateStatisticsCardHandler : IRequestHandler<CreateStatisticsCardRequest, ErrorOr<string>>
{
    private readonly IStatisticsHtmlBuilder _roleBasedHtmlCardBuilder;
    private readonly IHtmlToImageConverter _htmlLevelCardConverter;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<UserTemplates> _userTemplatesRepository;
    private readonly ITemplateService _templateService;
    private readonly IExternalImageStorage _externalImageStorage;
    private readonly ILogger<CreateStatisticsCardHandler> _logger;
    
    public CreateStatisticsCardHandler(
        IStatisticsHtmlBuilder roleBasedHtmlCardBuilder, 
        IHtmlToImageConverter htmlLevelCardConverter, 
        IUnitOfWork unitOfWork, 
        ITemplateService templateService, 
        IExternalImageStorage externalImageStorage,
        ILogger<CreateStatisticsCardHandler> logger)
    {
        _roleBasedHtmlCardBuilder = roleBasedHtmlCardBuilder;
        _htmlLevelCardConverter = htmlLevelCardConverter;
        _unitOfWork = unitOfWork;
        _templateService = templateService;
        _externalImageStorage = externalImageStorage;
        _userTemplatesRepository = unitOfWork.GetRepository<UserTemplates>();
        _logger = logger;
    }
    
    public async Task<ErrorOr<string>> Handle(CreateStatisticsCardRequest request, CancellationToken cancellationToken)
    {
        var currentUserTemplate = await _userTemplatesRepository
            .GetFirstOrDefaultAsync(
                t => t.Current == true && t.UserId == request.UserId, 
                includes: t => t.Template);
        ErrorOr<HtmlDocument> template;
        if (currentUserTemplate is not null)
        {
            template = await GetTemplateForUserAsync(currentUserTemplate.Template.Name);
            if (template.IsError) return template.FirstError;
        }
        else
        {
            template = await GetTemplateForUserAsync(request.UserRole);
            if (template.IsError) return template.FirstError;
        }

        var html = GenerateHtmlCard(template.Value, request);

        var bytes = await _htmlLevelCardConverter.ConvertToPngBytesAsync(html);
        if (bytes.IsError)
        {
            _logger.LogError(string.Join(" ",bytes.Errors));
            return Error.Failure("Error when convert to png");
        }

        var filename = request.UserId.ToString();
        var link = await _externalImageStorage.UploadAsync(bytes.Value, filename);
        return link;
    }
    
    private async Task<ErrorOr<HtmlDocument>> GetTemplateForUserAsync(string templateName)
    {
        var templateFromCache = await _templateService.GetTemplateAsync(templateName);
        if (templateFromCache.IsError) return Error.Failure(templateFromCache.FirstError.Description);
        return templateFromCache.Value;
    }
    
    private string GenerateHtmlCard(HtmlDocument template, CreateStatisticsCardRequest request)
    {
        return _roleBasedHtmlCardBuilder
            .WithTemplate(template)
            .WithAvatar(request.UserAvatar)
            .WithLevel((int)request.Level)
            .WithNickname(request.Username)
            .WithRole(request.UserRole)
            .WithXp(request.MinLimit, request.MaxLimit, (int)request.AmountOfXp)
            .Build();
    }
}
