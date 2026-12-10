using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class InMemoryUserService : IUserService
{
    private readonly ConcurrentDictionary<int, UserResponse> _users = new();
    private int _nextId;

    public IReadOnlyCollection<UserResponse> GetAll(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.Values.ToArray();
    }

    public UserResponse? GetById(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.GetValueOrDefault(id);
    }

    public UserResponse Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ValidateUserData(request);

        var user = new UserResponse(
            Interlocked.Increment(ref _nextId),
            request.Name,
            request.Email);

        _users[user.Id] = user;
        return user;
    }

    public UserResponse? Update(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ValidateUserData(request);

        while (_users.TryGetValue(id, out var currentUser))
        {
            var updatedUser = new UserResponse(id, request.Name, request.Email);
            if (_users.TryUpdate(id, updatedUser, currentUser))
            {
                return updatedUser;
            }
        }

        return null;
    }

    private static void ValidateUserData(object request)
    {
        Validator.ValidateObject(
            request,
            new ValidationContext(request),
            validateAllProperties: true);
    }

    public bool Delete(int id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.TryRemove(id, out _);
    }
}
