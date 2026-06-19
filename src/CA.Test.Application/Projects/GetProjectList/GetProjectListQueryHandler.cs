using CA.Test.Domain.Abstractions;
using CA.Test.Domain.Projects;
using MediatR;

namespace CA.Test.Application.Projects.GetProjectList;

public class GetProjectsListQueryHandler(IProjectRepository projectRepository) 
    : IRequestHandler<GetProjectsListQuery, Result<IEnumerable<ProjectListResponse>>>
{
    private readonly IProjectRepository _projectRepository = projectRepository;

    public async Task<Result<IEnumerable<ProjectListResponse>>> Handle(GetProjectsListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _projectRepository.GetAllAsync(cancellationToken);
            return Result<IEnumerable<ProjectListResponse>>.Success(
            response.ToList()
                    .Select(
                    project => new ProjectListResponse
                    (
                        project.Id,
                        project.Name
                    )
                )
            );
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<ProjectListResponse>>.Failure(ProjectErrors.SystemError);
        }
    }
}