using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyMedia.API.Entities;
using MyMedia.API.Repositories.Interfaces;
using MyMedia.Shared.Data.DTO.UtilizadorDTO;

namespace MyMedia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
    public class UsersController : ControllerBase
    {
        
        private readonly IUserRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public UsersController(IUserRepository repo, UserManager<ApplicationUser> userManager, IMapper mapper)
        {
            _repo = repo;
            _userManager = userManager;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repo.GetAll();
            var dtos = users.Select(u => _mapper.Map<UserDTO>(u)).ToList();
            // preenche roles
            foreach (var dto in dtos)
            {
                var user = await _userManager.FindByIdAsync(dto.Id);
                dto.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            }
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _repo.GetById(id);
            if (user == null) return NotFound();
            var dto = _mapper.Map<UserDTO>(user);
            dto.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            return Ok(dto);
        }
        
        [HttpPut("ativar/{userId}")]
        public async Task<IActionResult> Ativar(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            user.Ativo = !user.Ativo;
            
            await _userManager.UpdateAsync(user);

            return Ok("Utilizador ativado com sucesso");
        }
        [HttpPost("{id}/roles/add")]
        public async Task<IActionResult> AddRole(string id, [FromBody] UserRoleDTO payload)
        {
            var user = await _repo.GetById(id);
            if (user == null) return NotFound();

            await _repo.AddRole(user, payload.Role);
            return Ok(new { message = "Role adicionada" });
        }

        [HttpPost("{id}/roles/remove")]
        public async Task<IActionResult> RemoveRole(string id, [FromBody] UserRoleDTO payload)
        {
            var user = await _repo.GetById(id);
            if (user == null) return NotFound();

            await _repo.RemoveRole(user, payload.Role);
            return Ok(new { message = "Role removida" });
        }
    }
}
