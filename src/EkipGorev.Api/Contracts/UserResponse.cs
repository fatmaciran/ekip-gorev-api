using EkipGorev.Api.Domain;

namespace EkipGorev.Api.Contracts;

public record UserResponse(int Id, string Name, UserRole Role);
