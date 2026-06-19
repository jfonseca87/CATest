using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Tasks;

public static class TaskErrors
{
    public static Error TaskNotFound = new("Task.NotFound", "Task not found");
}