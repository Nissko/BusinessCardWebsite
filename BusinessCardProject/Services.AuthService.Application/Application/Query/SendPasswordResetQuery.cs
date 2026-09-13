using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public record SendPasswordResetQuery(string Email) : IRequest<bool>;
}