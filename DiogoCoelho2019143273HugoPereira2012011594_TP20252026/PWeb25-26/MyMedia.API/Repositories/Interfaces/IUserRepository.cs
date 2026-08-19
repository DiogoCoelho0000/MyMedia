using MyMedia.API.Entities;

namespace MyMedia.API.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<ApplicationUser>> GetAll();
        Task<ApplicationUser?> GetById(string id);
        Task<List<string>> GetRoles(ApplicationUser user);
        Task AddRole(ApplicationUser user, string role);
        Task RemoveRole(ApplicationUser user, string role);
    }
}
