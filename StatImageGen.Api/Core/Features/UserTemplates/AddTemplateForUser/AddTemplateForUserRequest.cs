using ErrorOr;
using MediatR;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Features;

public record AddTemplateForUserRequest(
    long UserId, long TemplateId, bool ReplaceOld = false) : IRequest<ErrorOr<string>>;

public class AddTemplateForUserHandler : IRequestHandler<AddTemplateForUserRequest, ErrorOr<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<UserTemplates> _userTemplatesRepository;
    private readonly IRepository<Template> _templateRepository;

    public AddTemplateForUserHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _userTemplatesRepository = unitOfWork.GetRepository<UserTemplates>();
        _templateRepository = unitOfWork.GetRepository<Template>();
    }
    
    public async Task<ErrorOr<string>> Handle(
        AddTemplateForUserRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            var template = await GetTemplateByIdAsync(request.TemplateId);
            if (template is null) 
                return Error.Failure("Template not found");

            var currentTemplate = await GetUserCurrentTemplateIdAsync(request.UserId);
            var currentTemplateExsist = currentTemplate is not null;
            if (request.ReplaceOld & currentTemplateExsist)
            {
                currentTemplate.IsCurrent(false);
                _userTemplatesRepository.Update(currentTemplate);
            }

            var newTemplate = UserTemplates.Create(
                request.UserId, request.TemplateId, request.ReplaceOld);
            await _userTemplatesRepository.InsertAsync(newTemplate);
                
            var result = await _unitOfWork.SaveAsync();
            if (result <= 0) return Error.Failure("Error during data update");

            await transaction.CommitAsync(cancellationToken);
            return template.Name;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Error.Failure($"Transaction failure. {e.Message}");
        }
    }
    
    private async Task<UserTemplates> GetUserCurrentTemplateIdAsync(long userId)
        => await _userTemplatesRepository
            .GetFirstOrDefaultAsync(t => t.UserId == userId & t.Current,
                includes: i => i.Template);
    
    
    private async Task<UserTemplates> GetUpdatedTemplateAsync(long userId, long templateId)
    {
        var userTemplate = await _userTemplatesRepository.GetFirstOrDefaultAsync(
            t => t.UserId == userId && t.TemplateId == templateId,
            includes:i => i.Template);
        return userTemplate;
    }
    
    private Task<Template> GetTemplateByIdAsync(long templateId)
        =>_templateRepository
            .GetFirstOrDefaultAsync(t => t.Id == templateId);
}