using CltTest.Models;

namespace CltTest.Application.Users.Commands.UpdateUser;

public record UpdateUserCommand(int Id, UpdateUserRequest Request);