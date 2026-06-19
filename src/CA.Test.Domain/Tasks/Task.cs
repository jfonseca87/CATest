using CA.Test.Domain.Abstractions;
using CA.Test.Domain.Projects;
using CA.Test.Domain.Timesheets;

namespace CA.Test.Domain.Tasks;

public sealed class Task(string name, int projectId) : Entity<int>
{
    public string Name { get; private set; } = name;
    public int ProjectId { get; private set; } = projectId;

    public Project Project { get; set; } = default!;
    public ICollection<Timesheet> Timesheets { get; set; } = [];
}