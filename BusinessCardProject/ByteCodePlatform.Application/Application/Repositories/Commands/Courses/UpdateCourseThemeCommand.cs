using DTOs.DTO.Course.Theme;
using MediatR;
using Transactions.Interfaces;

namespace ByteCodePlatform.Application.Application.Repositories.Commands.Courses
{
    public class UpdateCourseThemeCommand : IRequest<CourseThemeDto>, IWriteCommand<CourseThemeDto>
    {
        public UpdateCourseThemeCommand(Guid courseThemeId, string? name, string? description, string? avatarUrl,
            double? price, double? oldPrice, Guid? programmingLanguageId, bool? isShow, int? displayOrder, bool? isFree,
            bool? isDiscount)
        {
            CourseThemeId = courseThemeId;
            Name = name;
            Description = description;
            AvatarUrl = avatarUrl;
            Price = price;
            OldPrice = oldPrice;
            ProgrammingLanguageId = programmingLanguageId;
            IsShow = isShow;
            DisplayOrder = displayOrder;
            IsFree = isFree;
            IsDiscount = isDiscount;
        }

        /// <summary>
        /// 
        /// </summary>
        public Guid CourseThemeId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Name { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? Description { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public string? AvatarUrl { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public double? Price { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public double? OldPrice { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public Guid? ProgrammingLanguageId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? IsShow { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public int? DisplayOrder { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? IsFree { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public bool? IsDiscount { get; private set; }
    }
}