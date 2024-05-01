using System.Linq.Expressions;
using ErrorOr;
using MediatR;
using StatImageGen.Api.Core.Domain.Utils;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Features;

public record GetPagedTemplatesRequest(int PageSize = 5, int PageNumber = 1, bool WithHidden = true)
    : IRequest<ErrorOr<PagedList<Template>>>;


public class GetPagedTemplatesHandler 
    : IRequestHandler<GetPagedTemplatesRequest, ErrorOr<PagedList<Template>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<Template> _templateRepository;

    public GetPagedTemplatesHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _templateRepository = _unitOfWork.GetRepository<Template>();
    }
    
    public async Task<ErrorOr<PagedList<Template>>> Handle(
        GetPagedTemplatesRequest request, 
        CancellationToken cancellationToken)
    {
        var withHiddenPredicate = WithHiddenExpression(request.WithHidden);
            
        var result = await _templateRepository.GetPagedAsync(
            request.PageNumber, request.PageSize,
            withHiddenPredicate,
            orderBy: q => q.OrderBy(t => t.Name),
            disableTracking: true);

        return result;
    }
    
    private Expression<Func<Template, bool>> WithHiddenExpression(bool withHidden)
        => withHidden ? null : (Template t) => t.Hidden == false;
}