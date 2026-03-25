using EstiMateDB.Data;
using EstiMateDB.DTOs;
using EstiMateDB.Mappers;
using EstiMateDB.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EstiMateDB.Services
{
    public class UserService
    {
        private readonly EstiMateDbContext _context;
        private readonly UserMapper _mapper;

        public UserService(EstiMateDbContext context, UserMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // CREATE: add new user (registration)
        public async Task<UserReadDto> RegisterUserAsync(UserRegisterDto userDto)
        {
            var newUser = _mapper.MapToUser(userDto);
            // for simplicity, we  check and password hashing here directly
            newUser.PasswordHash = "PlaceholderHash_from_" + userDto.Password; // Replace with actual hashing logic

            var userRole = await _context.Roles.FindAsync(newUser.RoleId);
            if (userRole == null) return null;

            newUser.Role = userRole;

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            // Fetch the created user with Role included
            //var createdUserModel = await _context.Users
            //                    .Include(u => u.Role)
            //                    .FirstOrDefaultAsync(u => u.Id == newUser.Id);
            
            return _mapper.MapToUserReadDto(newUser);
        }

        // READ: get user by ID
        public async Task<UserReadDto> GetUserByIdAsync(int id)
        {
            var userModel = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (userModel == null) return null;
            // We exclude the PasswordHash from the returned user object
            return _mapper.MapToUserReadDto(userModel);
        }

        // UPDATE: update user's full name
        public async Task<bool> UpdateUserFullNameAsync(int userId, string newFullName)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.FullName = newFullName;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}