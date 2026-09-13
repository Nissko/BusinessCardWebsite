using MediatR;
using RequestModels.User;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class UpdateUserCommand : IRequest<bool>, IWriteCommand<bool>
    {
        public UpdateUserCommand(UpdateUserRequest updateUserRequest)
        {
            UpdateUserRequest = updateUserRequest;
        }

        /// <summary>
        /// 
        /// </summary>
        public UpdateUserRequest UpdateUserRequest { get; private set; }
    }
}