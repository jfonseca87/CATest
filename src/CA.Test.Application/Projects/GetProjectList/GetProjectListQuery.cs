using CA.Test.Domain.Abstractions;
using MediatR;

namespace CA.Test.Application.Projects.GetProjectList;

public record GetProjectsListQuery() : IRequest<Result<IEnumerable<ProjectListResponse>>>;
