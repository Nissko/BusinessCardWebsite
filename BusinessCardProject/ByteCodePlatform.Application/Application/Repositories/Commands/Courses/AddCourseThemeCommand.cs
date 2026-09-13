using DTOs.DTO.Course.Theme;
using MediatR;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Courses
{
    public class AddCourseThemeCommand : IRequest<CourseThemeDto>, IWriteCommand<CourseThemeDto>
    {
        public AddCourseThemeCommand(Guid programmingLanguageId, Guid authorId, string name, string description,
            string avatarUrl, double price, double? oldPrice = null)
        {
            ProgrammingLanguageId = programmingLanguageId;
            AuthorId = authorId;
            Name = name;
            Description = description;
            AvatarUrl = avatarUrl;
            Price = price;
            OldPrice = oldPrice;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid ProgrammingLanguageId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public Guid AuthorId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string AvatarUrl { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public double Price { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public double? OldPrice { get; private set; }
    }
}