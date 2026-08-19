using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities;
using MyMedia.API.Repositories.Interfaces;
using MyMedia.Shared.Data.DTO;
using MyMedia.Shared.Data.DTO.CategoriaDTO;

namespace MyMedia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _repo;
        private readonly IMapper _mapper;

        public CategoriasController(ICategoriaRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetAll()
        {
            var cats = await _repo.GetAll();
            return Ok(_mapper.Map<IEnumerable<CategoriaDTO>>(cats));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDTO>> GetById(int id)
        {
            var cat = await _repo.GetById(id);
            if (cat == null) return NotFound();
            return Ok(_mapper.Map<CategoriaDTO>(cat));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriaCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var cat = _mapper.Map<Categoria>(dto);
            await _repo.Add(cat);
            return Ok(_mapper.Map<CategoriaDTO>(cat));
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoriaCreateDTO dto)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return NotFound();
            _mapper.Map(dto, existing);
            await _repo.Update(existing);
            return Ok(new { message = "Categoria atualizada" });
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return NotFound();
            await _repo.Delete(existing);
            return Ok(new { message = "Categoria eliminada" });
        }
    }
}
