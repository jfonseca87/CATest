using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Projects;

public static class ProjectErrors
{
    public static Error ProjectNotFound = new("Project.NotFound", "Project not found");
    public static Error SystemError = new("Project.SystemError", "An error occurred while fetching projects");
}