using ErrorOr;
using MediatR;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Features;

public record DeleteTemplateRequest(long TemplateId) : IRequest<ErrorOr<string>>;

public class DeleteTemplateHandler : IRequestHandler<DeleteTemplateRequest, ErrorOr<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<Template> _templateRepository;

    public DeleteTemplateHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _templateRepository = unitOfWork.GetRepository<Template>();
    }
    
    public async Task<ErrorOr<string>> Handle(DeleteTemplateRequest request, CancellationToken cancellationToken)
    {
        var templateFromDb = await _templateRepository.GetFirstOrDefaultAsync(
            t => t.Id == request.TemplateId);
        if (templateFromDb is null) return Error.Failure("Template not found");

        _templateRepository.Remove(templateFromDb);
        var result = await _unitOfWork.SaveAsync();
        return result > 0 ? 
            templateFromDb.Name 
            : Error.Failure("Data not updated");
    }
}