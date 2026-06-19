using CA.Test.Domain.Abstractions;
using CA.Test.Domain.Users;

namespace CA.Test.Domain.Timesheets;

public sealed class Timesheet(int userId, int taskId, DateTime entryDate, decimal hours) : Entity<int>
{
    public int UserId { get; private set; } = userId;
    public int TaskId { get; private set; } = taskId;
    public DateTime EntryDate { get; private set; } = entryDate;
    public decimal Hours { get; private set; } = hours;

    public User User { get; set; } = default!;
    public Tasks.Task Task { get; set; } = default!;
}