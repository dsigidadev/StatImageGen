namespace StatImageGen.Api.Core;

public interface IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app);
}