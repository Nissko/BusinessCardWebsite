using MediatR;
using Transactions.Interfaces;

namespace Services.AuthService.Application.Application.Command
{
    public class SaveUserSettingsCommand : IRequest<Unit>, IWriteCommand<Unit>
    {
        public SaveUserSettingsCommand(Guid userId, string jsonSettings)
        {
            UserId = userId;
            JsonSettings = jsonSettings;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid UserId { get; private set; }
        /// <summary>
        /// 
        /// </summary>
        public string JsonSettings { get; private set; }
    }
}