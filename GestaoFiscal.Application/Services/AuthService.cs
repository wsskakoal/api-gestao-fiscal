using BCrypt.Net;
using GestaoFiscal.Application.DTOs;
using GestaoFiscal.Application.Interfaces;
using GestaoFiscal.Domain.Entities;
using GestaoFiscal.Domain.Interfaces;

namespace GestaoFiscal.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> AuthenticateAsync(UserLoginDto loginDto)
    {
        var user = await _userRepository.GetUserByEmailAsync(loginDto.Email);
        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("Credenciais inválidas ou usuário inativo.");

        bool isValidPassword = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
        if (!isValidPassword)
            throw new UnauthorizedAccessException("Credenciais inválidas.");

        var role = await _roleRepository.GetRoleByIdAsync(user.RoleId);
        if (role == null)
            throw new InvalidOperationException("Role do usuário não encontrada.");

        var token = _tokenService.GenerateToken(user, role);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Token = token,
            RoleName = role.Name
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(UserRegisterDto registerDto)
    {
        var existingUser = await _userRepository.GetUserByEmailAsync(registerDto.Email);
        if (existingUser != null)
            throw new InvalidOperationException("Email já está em uso.");

        var role = await _roleRepository.GetRoleByIdAsync(registerDto.RoleId);
        if (role == null)
            throw new InvalidOperationException("Role selecionada é inválida.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = registerDto.Name,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            RoleId = role.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.CreateUserAsync(user);

        var token = _tokenService.GenerateToken(user, role);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Token = token,
            RoleName = role.Name
        };
    }
}
