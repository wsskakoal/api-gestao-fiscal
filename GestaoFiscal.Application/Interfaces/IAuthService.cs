using GestaoFiscal.Application.DTOs;

namespace GestaoFiscal.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> AuthenticateAsync(UserLoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(UserRegisterDto registerDto);
}
