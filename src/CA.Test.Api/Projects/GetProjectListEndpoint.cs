using CA.Test.Application.Projects.GetProjectList;
using CA.Test.Domain.Abstractions;
using FastEndpoints;
using MediatR;

namespace CA.Test.Api.Projects;

public class GetProjectListEndpoint(ISender mediator) : EndpointWithoutRequest<Result<IEnumerable<ProjectListResponse>>>
{
    public override void Configure()
    {
        Options(x => x.WithTags("Projects"));
        Get("api/projects");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProjectsListQuery(), cancellationToken);
        await SendAsync(result, cancellation: cancellationToken);
    }
}