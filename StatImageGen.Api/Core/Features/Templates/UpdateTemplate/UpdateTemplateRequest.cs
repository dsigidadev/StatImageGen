using ErrorOr;
using MediatR;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Features;

public record UpdateTemplateRequest(long Id, string? Description = null, bool? IsHidden = null) : IRequest<ErrorOr<string>>;

public class UpdateTemplateHandler : IRequestHandler<UpdateTemplateRequest, ErrorOr<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<Template> _templateRepository;

    public UpdateTemplateHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _templateRepository = unitOfWork.GetRepository<Template>();
    }
    
    public async Task<ErrorOr<string>> Handle(
        UpdateTemplateRequest request, CancellationToken cancellationToken)
    {
        var templateFromDb = await _templateRepository.GetFirstOrDefaultAsync(
            t => t.Id == request.Id);
        if (templateFromDb is null) return Error.Failure("Template not found");

        templateFromDb.ChangeDescription(request.Description);
        templateFromDb.Open(request.IsHidden);
        
        _templateRepository.Update(templateFromDb);
        var saveResult = await _unitOfWork.SaveAsync();
        return saveResult > 0 ? templateFromDb.Name : Error.Failure("Data not updated");
    }
}