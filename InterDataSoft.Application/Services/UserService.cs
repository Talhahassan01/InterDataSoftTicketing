namespace InterDataSoft.Application.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InterDataSoft.Application.DTOs;
using InterDataSoft.Application.Interfaces;
using InterDataSoft.Domain.Entities;
using InterDataSoft.Domain.Interfaces;
using BCrypt.Net;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(MapToResponseDto);
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user == null ? null : MapToResponseDto(user);
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto)
    {
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            CompanyId = dto.CompanyId,
            IsActive = true
        };

        var created = await _userRepository.AddAsync(user);
        var refreshed = await _userRepository.GetByIdAsync(created.IdUser);
        return MapToResponseDto(refreshed ?? created);
    }

    public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Email = dto.Email;
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        user.CompanyId = dto.CompanyId;

        await _userRepository.UpdateAsync(user);
        return true;
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return false;

        await _userRepository.DeleteAsync(id);
        return true;
    }

    private static UserResponseDto MapToResponseDto(User u) => new(
        u.IdUser,
        u.FirstName,
        u.LastName,
        u.Email,
        u.Role.ToString(),
        u.IsActive,
        u.CompanyId,
        u.Company?.Name
    );
}