using MediatR;
using Microsoft.EntityFrameworkCore;
using NodaTime;
using Services.AuthService.Application.Application.Command;
using Services.AuthService.Application.Common.Interfaces;
using Services.AuthService.Application.Common.Interfaces.GrpcClients;
using Services.AuthService.Domain.Entities;
using Services.AuthService.Domain.Enums;

namespace Services.AuthService.Application.Application.CommandHandlers
{
    public class CreateNewUserCommandHandler : IRequestHandler<CreateNewUserCommand, bool>
    {
        private readonly IAuthDbContext _context;
        private readonly ICoreGrpcServiceClient _coreGrpcServiceClient;
        private readonly IAccountVerificationRepository _accVerificationRepositoryRepository;

        public CreateNewUserCommandHandler(IAuthDbContext context, ICoreGrpcServiceClient coreGrpcServiceClient,
            IAccountVerificationRepository accVerifRepository)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _coreGrpcServiceClient = coreGrpcServiceClient
                                     ?? throw new ArgumentNullException(nameof(coreGrpcServiceClient));
            _accVerificationRepositoryRepository = accVerifRepository
                                                   ?? throw new ArgumentNullException(nameof(accVerifRepository));
        }

        public async Task<bool> Handle(CreateNewUserCommand request, CancellationToken cancellationToken)
        {
            var now = SystemClock.Instance.GetCurrentInstant();

            var emailExists = await _context.User
                .AsNoTracking()
                .AnyAsync(x => x.Email == request.CreateUserRequest.Email, CancellationToken.None)
                .ConfigureAwait(false);

            if (emailExists)
                throw new Exception("Электронная почта пользователя уже существует");

            var nickNameExists = await _context.User
                .AsNoTracking()
                .AnyAsync(x => x.NickName == request.CreateUserRequest.NickName, CancellationToken.None)
                .ConfigureAwait(false);

            if (nickNameExists)
                throw new Exception("Псевдоним пользователя уже существует");

            var user = new UserEntity(
                request.CreateUserRequest.Surname,
                request.CreateUserRequest.Name,
                request.CreateUserRequest.NickName,
                request.CreateUserRequest.Email,
                BCrypt.Net.BCrypt.HashPassword(request.CreateUserRequest.Password, workFactor: 12),
                now);

            user.UserRoles.Add(new UserRolesEntity(user.Id, UserRoleEnum.User.Id));

            _context.User.Add(user);

            var addUserToCoreTask = _coreGrpcServiceClient.CreateUser(user.Id);
            var createRecordVerificationTask = _accVerificationRepositoryRepository
                .CreateRecord(new CreateAccountVerificationRecordCommand(user.Id));

            await Task.WhenAll(addUserToCoreTask, createRecordVerificationTask).ConfigureAwait(false);

            return true;
        }
    }
}