using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StatImageGen.Api.Core.Domain;
using StatImageGen.Api.Core.Domain.Utils;
using StatImageGen.Api.Core.Features.Responses;

namespace StatImageGen.Api.Core.Features;

public record GetPagedUserTemplatesRequest(long UserId, int PageSize = 5, int PageNumber = 1) : IRequest<ErrorOr<UserTemplatesResponse>>;

public class GetUserTemplatesHandler : 
    IRequestHandler<GetPagedUserTemplatesRequest, ErrorOr<UserTemplatesResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<UserTemplates> _userTemplatesRepository;

    public GetUserTemplatesHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _userTemplatesRepository = unitOfWork.GetRepository<UserTemplates>();
    }
    
    public async Task<ErrorOr<UserTemplatesResponse>> Handle(
        GetPagedUserTemplatesRequest request, CancellationToken cancellationToken)
    {
        var userTemplates = await _userTemplatesRepository
            .GetPagedAsync(request.PageNumber, request.PageSize,t
                => t.UserId == request.UserId & t.Template.Hidden == false,
            include: i => i.Include(t => t.Template));

        var currentTemplate = userTemplates.Values
            .Where(t => t.Current).FirstOrDefault();

        var response = userTemplates?.Values.Select(t => new TemplateResponse(
            t.TemplateId,
            t.Template.Name,
            t.Template.Description)) ?? Enumerable.Empty<TemplateResponse>();
        UserTemplatesResponse userTemplatesResponse = new()
        {
            UserId = currentTemplate?.UserId ?? 0,
            Current = currentTemplate is not null ? 
                new TemplateResponse(
                    currentTemplate.TemplateId, 
                    currentTemplate.Template.Name,
                    currentTemplate.Template.Description) : null,
            Templates = new PagedList<TemplateResponse>(
                response, 
                userTemplates.TotalCount, 
                userTemplates.CurrentPage, 
                userTemplates.PageSize)
        };

        return userTemplatesResponse;
    }
}
