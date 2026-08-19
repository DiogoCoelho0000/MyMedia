using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyMedia.API.Entities;
using MyMedia.Shared.Data.DTO.PerfilDTO;

namespace MyMedia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContaController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ContaController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Obter perfil
        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet("perfil")]
        public async Task<IActionResult> GetPerfil()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            return Ok(new PerfilDTO
            {
                Email = user.Email,
                Nome = user.Nome,
                Apelido = user.Apelido,
                NIF = user.NIF,
                Rua = user.Rua,
                Localidade1 = user.Localidade1,
                Localidade2 = user.Localidade2,
                CodigoPostal = user.CodigoPostal,
                Pais = user.Pais
            });
        }

        // Atualizar perfil ALTERAR
        [Authorize(AuthenticationSchemes = "Bearer")]
        [HttpPut("perfil")]
        public async Task<IActionResult> UpdatePerfil([FromBody] PerfilUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            user.Email = dto.Email;
            user.Nome = dto.Nome;
            user.Apelido = dto.Apelido;
            user.NIF = dto.NIF;
            user.Rua = dto.Rua;
            user.Localidade1 = dto.Localidade1;
            user.Localidade2 = dto.Localidade2;
            user.CodigoPostal = dto.CodigoPostal;
            user.Pais = dto.Pais;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Perfil atualizado com sucesso" });
        }
    }
    
}
