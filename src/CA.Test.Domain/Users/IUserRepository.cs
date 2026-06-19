using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Users;

public interface IUserRepository: IGenericRepository<User, int>
{}