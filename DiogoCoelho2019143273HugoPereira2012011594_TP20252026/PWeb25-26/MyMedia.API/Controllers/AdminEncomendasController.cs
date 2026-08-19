using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities.Enum;
using MyMedia.Shared.Data.DTO.EncomendaDTO;
using MyMedia.Shared.Data.DTO.ItemEncomendaDTO;
using System.Security.Claims;

namespace MyMedia.API.Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
    [ApiController]
    [Route("api/admin/encomendas")]
    public class AdminEncomendasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminEncomendasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            EstadoEncomenda? estado,
            DateTime? desde,
            DateTime? ate)
        {
            var query = _context.Encomendas
                .Include(e => e.User)
                .Include(e => e.Itens)
                    .ThenInclude(i => i.Produto)
                .AsQueryable();

            if (estado.HasValue)
                query = query.Where(e => e.Estado == estado.Value);

            if (desde.HasValue)
                query = query.Where(e => e.DataCriacao >= desde.Value);

            if (ate.HasValue)
                query = query.Where(e => e.DataCriacao <= ate.Value);

            var encomendas = await query
                .OrderByDescending(e => e.DataCriacao)
                .ToListAsync();

            // Mapear para DTO
            var dto = encomendas.Select(e => new EncomendaAdminDTO
            {
                Id = e.Id,
                Data = e.DataCriacao,
                Estado = e.Estado.ToString(),
                EmailCliente = e.User.Email,
                Rua = e.Rua,
                Localidade1 = e.Localidade1,
                Localidade2 = e.Localidade2,
                CodigoPostal = e.CodigoPostal,
                Pais = e.Pais,
                MetodoPagamento = e.MetodoPagamento,
                Total = e.Total,
                UserId = e.UserId,
                ProcessadoPorUserId = e.ProcessadoPorUserId,
                Itens = e.Itens.Select(i => new ItemEncomendaAdminDTO
                {
                    Produto = i.Produto.Nome,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario
                }).ToList()
            }).ToList();

            return Ok(dto);
        }

        [HttpPost("{id}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            //var encomenda = await _context.Encomendas.FindAsync(id);
            var encomenda = await _context.Encomendas
                .Include(e => e.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (encomenda == null)
                return NotFound("Encomenda não encontrada");

            if (encomenda.Estado != EstadoEncomenda.Pendente)
                return BadRequest("Só encomendas pendentes podem ser confirmadas");

            // Verificar e atualizar stock
            foreach (var item in encomenda.Itens)
            {
                if (item.Produto.Stock < item.Quantidade)
                    return BadRequest($"Stock insuficiente para o produto {item.Produto.Nome}");

                item.Produto.Stock -= item.Quantidade;
            }

            encomenda.Estado = EstadoEncomenda.Confirmada;
            encomenda.DataProcessamento = DateTime.UtcNow;
            encomenda.ProcessadoPorUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Encomenda confirmada com sucesso" });
        }

        [HttpPost("{id}/rejeitar")]
        public async Task<IActionResult> Rejeitar(int id)
        {
            var encomenda = await _context.Encomendas.FindAsync(id);

            if (encomenda == null)
                return NotFound("Encomenda não encontrada");

            if (encomenda.Estado != EstadoEncomenda.Pendente)
                return BadRequest("Só encomendas pendentes podem ser rejeitadas");

            encomenda.Estado = EstadoEncomenda.Rejeitada;
            encomenda.DataProcessamento = DateTime.UtcNow;
            encomenda.ProcessadoPorUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Encomenda rejeitada" });
        }
        [HttpPost("{id}/expedir")]
        public async Task<IActionResult> Expedir(int id)
        {
            var encomenda = await _context.Encomendas.FindAsync(id);

            if (encomenda == null)
                return NotFound("Encomenda não encontrada");

            if (encomenda.Estado != EstadoEncomenda.Confirmada)
                return BadRequest("Só encomendas confirmadas podem ser expedidas");

            encomenda.Estado = EstadoEncomenda.Expedida;
            encomenda.DataProcessamento = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Encomenda expedida (simulação)" });
        }
    }
}
