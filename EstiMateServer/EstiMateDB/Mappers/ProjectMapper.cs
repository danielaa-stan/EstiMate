using EstiMateDB.DTOs;
using EstiMateDB.Models;
using Riok.Mapperly.Abstractions;

namespace EstiMateDB.Mappers
{
    //mark the interface with the [Mapper] attribute
    [Mapper]
    public partial class ProjectMapper
    {
        public ProjectMapper(BidMapper bidMapper, UserMapper userMapper)
        {
            BidMapper = bidMapper;
            UserMapper = userMapper;
        }
        //mapping for CREATE: DTO -> Domain Model
        public partial Project MapToProject(ProjectCreateDto dto);

        // mapping for READ: Domain Model -> DTO
        [MapperIgnoreSource(nameof(Project.Stages))]
        public partial ProjectReadDto MapToProjectReadDto(Project project); // Метод має бути partial

        // mapping for collection of Projects
        public partial List<ProjectReadDto> MapToProjectReadDtoList(List<Project> projects);

        // Using BidMapper for nested Bid mappings
        [UseMapper]
        public BidMapper BidMapper { get; }
        // Using UserMapper for nested User mappings
        [UseMapper]
        public UserMapper UserMapper { get; }
    }
}