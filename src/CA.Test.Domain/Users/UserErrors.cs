using CA.Test.Domain.Abstractions;

namespace CA.Test.Domain.Users;

public static class UserErrors
{
    public static Error UserNotFound = new("User.NotFound", "User not found");
}