using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Projects;

public sealed class Project(string name) : Entity<int>
{
    public string Name { get; private set; } = name;
    public ICollection<Tasks.Task> Tasks { get; set; } = [];
}