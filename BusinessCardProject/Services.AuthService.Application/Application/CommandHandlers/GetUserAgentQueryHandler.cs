using MediatR;
using Services.AuthService.Application.Application.Query;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class GetUserAgentQueryHandler : IRequestHandler<GetUserAgentQuery, string?>
    {
        public Task<string?> Handle(GetUserAgentQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var userAgent = request.Context.RequestHeaders
                    .FirstOrDefault(x => x.Key.Equals("user-agent", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                return Task.FromResult(string.IsNullOrEmpty(userAgent) 
                    ? null 
                    : userAgent.Length > 512 ? userAgent[..512] : userAgent);
            }
            catch (Exception exception)
            {
                return Task.FromException<string?>(exception);
            }
        }
    }
}