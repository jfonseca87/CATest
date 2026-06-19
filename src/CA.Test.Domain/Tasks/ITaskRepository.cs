using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Tasks;

public interface ITaskRepository : IGenericRepository<Task, int>
{}