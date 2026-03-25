using EstiMateDB.DTOs;
using EstiMateDB.Models;
using Riok.Mapperly.Abstractions;
using Riok.Mapperly.Abstractions.ReferenceHandling;

namespace EstiMateDB.Mappers
{
    [Mapper]
    public partial class UserMapper
    {
        // Для реєстрації (Input: DTO -> Domain Model)
        // Ignored members: PasswordHash, Id (встановлюються сервером)
        //[MapProperty(nameof(User.Role.Name), nameof(UserReadDto.RoleName))]
        public partial User MapToUser(UserRegisterDto dto);

        // Для читання (Output: Domain Model -> DTO)
        // Для читання (Output: Domain Model -> DTO)
        [MapperIgnoreSource(nameof(User.Bids))]
        [MapperIgnoreSource(nameof(User.Projects))]
        [MapperIgnoreTarget(nameof(UserReadDto.Rating))]
        [MapProperty(nameof(User.Role.Name), nameof(UserReadDto.RoleName))]
        public partial UserReadDto MapToUserReadDto(User user);

        // Add a custom mapping method for RoleName that handles nulls
        private string MapRoleName(User user)
        {
            return user?.Role?.Name ?? "Unknown";
        }
    }
}