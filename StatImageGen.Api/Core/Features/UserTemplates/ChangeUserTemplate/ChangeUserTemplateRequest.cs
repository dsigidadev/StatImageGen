using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StatImageGen.Api.Core.Domain;
using StatImageGen.Api.Core.Features.Responses;

namespace StatImageGen.Api.Core.Features;

public record ChangeUserTemplateRequest(long UserId, long TemplateId) : IRequest<ErrorOr<ChangeTemplateResponse>>;

public class ChangeUserTemplateHandler : 
    IRequestHandler<ChangeUserTemplateRequest, ErrorOr<ChangeTemplateResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<UserTemplates> _userTemplatesRepository;
    private readonly IRepository<Template> _templateRepository;

    public ChangeUserTemplateHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _userTemplatesRepository = unitOfWork.GetRepository<UserTemplates>();
        _templateRepository = unitOfWork.GetRepository<Template>();
    }
    
    public async Task<ErrorOr<ChangeTemplateResponse>> Handle(
        ChangeUserTemplateRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            var template = GetTemplateByIdAsync(request.TemplateId);
            if (template is null) 
                return Error.Failure("Template not found");

            var updatedUserTemplate = await GetUpdatedTemplateAsync(request.UserId, request.TemplateId);
            if(updatedUserTemplate is null) 
                return Error.Failure("The user does not have a template");

            var currentTemplate = await GetUserCurrentTemplateIdAsync(request.UserId);
            if (currentTemplate is not null)
            {
                currentTemplate.IsCurrent(false);
                _userTemplatesRepository.Update(currentTemplate);
            }
            
            updatedUserTemplate.IsCurrent(true);
            _userTemplatesRepository.Update(updatedUserTemplate);

            var result = await _unitOfWork.SaveAsync();
            if (result <= 0) return Error.Failure("Error during data update");

            await transaction.CommitAsync(cancellationToken);
            return new ChangeTemplateResponse(
                currentTemplate.Template.Name,
                updatedUserTemplate.Template.Name);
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