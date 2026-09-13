using ByteCodePlatform.Application.Application.Repositories.Commands.Users;
using ByteCodePlatform.Application.Common.Interfaces;
using ByteCodePlatform.Application.Common.Interfaces.GrpcClients;
using ByteCodePlatform.Domain.Entities;
using ByteCodePlatform.Domain.Extensions;
using DTOs.DTO.User;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ByteCodePlatform.Application.Application.Repositories.Handlers.Users
{
    public class CreateAuthorCommandHandler : IRequestHandler<AddAuthorCommand, UserAuthorDto>
    {
        private readonly IByteCodeCoreDbContext _context;
        private readonly IAuthGrpcService _authorizationGrpcService;

        public CreateAuthorCommandHandler(IByteCodeCoreDbContext context, IAuthGrpcService authorizationGrpcService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _authorizationGrpcService = authorizationGrpcService ??
                                        throw new ArgumentNullException(nameof(authorizationGrpcService));
        }

        public async Task<UserAuthorDto> Handle(AddAuthorCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.User.FirstOrDefaultAsync(x => x.UserId == request.UserId,
                cancellationToken: cancellationToken) ?? throw new("Пользователь не найден");
        
            // Получаем обогащенную информацию о пользователе из AuthService
            var userEnricher = await _authorizationGrpcService.GetAuthorUserInfo(user.UserId);

            var newAuthorEntity = new AuthorEntity(userEnricher.Name, userEnricher.Surname, "", userEnricher.AvatarId,
                request.CreatedAt, null, null, request.UserId);
        
            // Добавляем пользователю роль автора в AuthService
            var addAuthorRole = await _authorizationGrpcService.AddAuthorRole(newAuthorEntity.UserId);
            if (!addAuthorRole) throw new Exception("Не удалось добавить роль");

            _context.Author.Add(newAuthorEntity);
            _context.User.Update(user);
        
            var response = new UserAuthorDto(newAuthorEntity.Id, user.GetUserCoreDto(),
                newAuthorEntity.Name, newAuthorEntity.Surname, newAuthorEntity.AboutUs, newAuthorEntity.AvatarId);

            return response;
        }
    }
}