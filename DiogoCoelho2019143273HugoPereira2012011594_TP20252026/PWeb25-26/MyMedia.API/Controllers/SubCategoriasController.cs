using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities;
using MyMedia.Shared.Data.DTO.CategoriaDTO.SubCategoria;
namespace MyMedia.API.Controllers
{
    [ApiController]
    [Route("api/subcategorias")]
    
    public class SubCategoriasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SubCategoriasController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario, Fornecedor")]
        [HttpGet("categoria/{categoriaId}")]
        public async Task<IActionResult> PorCategoria(int categoriaId)
        {
            var subs = await _context.SubCategorias
                .Where(s => s.CategoriaId == categoriaId)
                .ToListAsync();

            return Ok(subs);
        }
        //[HttpGet("categoria/{categoriaId}")]
        //public async Task<IActionResult> PorCategoria(int categoriaId)
        //{
        //    var subs = await _context.SubCategorias
        //        .Where(s => s.CategoriaId == categoriaId)
        //        .Select(s => new SubCategoriaDTO
        //        {
        //            Id = s.Id,
        //            Nome = s.Nome,
        //            Ordem = s.Ordem,
        //            CategoriaId = s.CategoriaId,
        //            Imagem = s.Imagem
        //        })
        //        .ToListAsync();

        //    return Ok(subs);
        //}
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPost]
        public async Task<IActionResult> Criar(SubCategoriaCreateDTO dto)
        {
            //var sub = new SubCategoria
            //{
            //    Nome = dto.Nome,
            //    CategoriaId = dto.CategoriaId,
            //    Ordem = dto.Ordem,
            //    Imagem = dto.Imagem
            //};

            //_context.SubCategorias.Add(sub);
            //await _context.SaveChangesAsync();

            //return Ok(sub);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool ordemExiste = await _context.SubCategorias.AnyAsync(s =>
                s.CategoriaId == dto.CategoriaId &&
                s.Ordem == dto.Ordem);

            if (ordemExiste)
                return BadRequest("Já existe uma subcategoria com essa ordem nesta categoria.");

            var sub = new SubCategoria
            {
                Nome = dto.Nome,
                CategoriaId = dto.CategoriaId,
                Ordem = dto.Ordem,
                Imagem = dto.Imagem
            };

            _context.SubCategorias.Add(sub);
            await _context.SaveChangesAsync();

            return Ok(sub);
        }
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Apagar(int id)
        {
            var sub = await _context.SubCategorias
                .Include(s => s.Produtos)  // carregar produtos
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sub == null) return NotFound();

            // apagar produtos primeiro
            _context.Produtos.RemoveRange(sub.Produtos);

            // apagar subcategoria
            _context.SubCategorias.Remove(sub);

            await _context.SaveChangesAsync();

            return NoContent();
        }
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario,Fornecedor")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sub = await _context.SubCategorias
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sub == null) return NotFound();

            var dto = new SubCategoriaDTO
            {
                Id = sub.Id,
                Nome = sub.Nome,
                CategoriaId = sub.CategoriaId,
                Ordem = sub.Ordem,
                Imagem = sub.Imagem
            };

            return Ok(dto);
        }
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SubCategoriaDTO dto)
        {
            //var sub = await _context.SubCategorias.FindAsync(id);
            //if (sub == null) return NotFound();

            //sub.Nome = dto.Nome;
            //sub.Ordem = dto.Ordem;
            //sub.Imagem = dto.Imagem;
            //sub.CategoriaId = dto.CategoriaId;

            //await _context.SaveChangesAsync();
            //return Ok(sub);
            if (id != dto.Id)
                return BadRequest();

            var sub = await _context.SubCategorias.FindAsync(id);
            if (sub == null)
                return NotFound();

            bool ordemExiste = await _context.SubCategorias.AnyAsync(s =>
                s.CategoriaId == dto.CategoriaId &&
                s.Ordem == dto.Ordem &&
                s.Id != id);

            if (ordemExiste)
                return BadRequest("Já existe outra subcategoria com essa ordem nesta categoria.");

            sub.Nome = dto.Nome;
            sub.Ordem = dto.Ordem;
            sub.Imagem = dto.Imagem;
            sub.CategoriaId = dto.CategoriaId;

            await _context.SaveChangesAsync();
            return Ok(sub);
        }
    }

}
