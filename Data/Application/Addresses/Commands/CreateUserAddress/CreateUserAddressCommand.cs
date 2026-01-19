using CltTest.Models;

namespace CltTest.Application.Addresses.Commands.CreateUserAddress;
public record CreateUserAddressCommand(int UserId, CreateAddressRequest Request);