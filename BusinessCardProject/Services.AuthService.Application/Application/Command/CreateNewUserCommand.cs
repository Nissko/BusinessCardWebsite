using MediatR;
using RequestModels.User;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class CreateNewUserCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public CreateNewUserCommand(CreateUserRequest createUserRequest)
        {
            CreateUserRequest = createUserRequest;
        }

        /// <summary>
        /// 
        /// </summary>
        public CreateUserRequest  CreateUserRequest { get; private set; }
    }
}