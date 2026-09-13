using MediatR;
using Services.AuthService.Domain.Entities;

namespace Services.AuthService.Application.Application.Query;

public class GetPasswordResetValidRecordQuery : IRequest<PasswordResetEntity?>
{
    public GetPasswordResetValidRecordQuery(Guid userId, string token)
    {
        UserId = userId;
        Token = token;
    }

    /// <summary>
    /// 
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public string Token { get; private set; }
}