using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IReadOnlyCollection<UserResponse> GetAll(CancellationToken cancellationToken);
    UserResponse? GetById(int id, CancellationToken cancellationToken);
    UserResponse Create(CreateUserRequest request, CancellationToken cancellationToken);
    UserResponse? Update(int id, UpdateUserRequest request, CancellationToken cancellationToken);
    bool Delete(int id, CancellationToken cancellationToken);
}
