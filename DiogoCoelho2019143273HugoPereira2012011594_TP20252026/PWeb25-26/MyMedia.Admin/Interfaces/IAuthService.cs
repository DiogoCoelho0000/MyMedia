using MyMedia.Shared.Data.DTO.AutenticacaoDTO;
namespace MyMedia.Admin.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> Login(LoginDTO loginDto);
        Task<AuthResponseDTO> Register(RegisterDTO registerDto);
        Task Logout();
    }
}
