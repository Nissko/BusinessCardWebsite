using Grpc.Core;
using MediatR;

namespace Services.AuthService.Application.Application.Query
{
    public class GetUserAgentQuery : IRequest<string?>
    {
        public GetUserAgentQuery(ServerCallContext context)
        {
            Context = context;
        }

        public ServerCallContext Context { get; private set; }
    }
}