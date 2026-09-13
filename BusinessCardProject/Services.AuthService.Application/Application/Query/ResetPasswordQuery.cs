using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Query
{
    public record ResetPasswordQuery(
        Guid UserId,
        string ResetToken,
        string NewPassword)
        : IRequest<bool>, IWriteCommand<bool>;
}