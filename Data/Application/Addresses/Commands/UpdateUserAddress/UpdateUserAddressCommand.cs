using CltTest.Models;

namespace CltTest.Application.Addresses.Commands.UpdateUserAddress;
public record UpdateUserAddressCommand(int UserId, int AddressId, UpdateAddressRequest Request);