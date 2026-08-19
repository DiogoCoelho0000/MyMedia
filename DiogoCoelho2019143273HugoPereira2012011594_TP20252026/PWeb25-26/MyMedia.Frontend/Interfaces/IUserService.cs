using MyMedia.Shared.Data.DTO.UtilizadorDTO;

namespace MyMedia.Frontend.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDTO>> GetAll(string token);
        Task<UserDTO?> GetById(string id);

        Task<bool> AtivarUser(string userID, string token);
        Task<bool> AddRole(string userId, string role, string token);
        Task<bool> RemoveRole(string userId, string role, string token);
    }
}
