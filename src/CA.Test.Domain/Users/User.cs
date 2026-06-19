using CA.Test.Domain.Abstractions;
using CA.Test.Domain.Timesheets;

namespace CA.Test.Domain.Users;

public sealed class User(string name) : Entity<int>
{
    public string Name { get; private set; } = name;

    public ICollection<Timesheet> Timesheets { get; set; } = [];
}