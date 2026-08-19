using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMedia.API.Entities;
using MyMedia.API.Entities.Enum;
using MyMedia.API.Repositories.Interfaces;
using MyMedia.Shared.Data.DTO.EncomendaDTO;
using MyMedia.Shared.Data.DTO.ItemEncomendaDTO;
using System.Security.Claims;

namespace MyMedia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EncomendasController : ControllerBase
    {
        private readonly IEncomendaRepository _repo;
        private readonly IProdutoRepository _produtoRepo;
        private readonly IMapper _mapper;

        public EncomendasController(IEncomendaRepository repo, IProdutoRepository produtoRepo, IMapper mapper)
        {
            _repo = repo;
            _produtoRepo = produtoRepo;
            _mapper = mapper;
        }

        // Cliente cria encomenda
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Cliente")]
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] EncomendaCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Console.WriteLine("userid " + userId);
            if (userId == null)
                return Unauthorized();

            var encomenda = new Encomenda
            {
                UserId = userId,
                DataCriacao = DateTime.UtcNow,
                Estado = EstadoEncomenda.Pendente,
                MetodoPagamento = dto.MetodoPagamento,
                Rua = dto.Rua,
                Localidade1 = dto.Localidade1,
                Localidade2 = dto.Localidade2,
                CodigoPostal = dto.CodigoPostal,
                Pais = dto.Pais
            };

            foreach (var itemDto in dto.Itens)
            {
                var produto = await _produtoRepo.GetById(itemDto.ProdutoId);
                if (produto == null)
                    return BadRequest("Produto inválido");

                var item = new ItemEncomenda
                {
                    ProdutoId = produto.Id,
                    Quantidade = itemDto.Quantidade,
                    PrecoUnitario = (decimal)produto.PrecoFinal,
                };

                encomenda.Itens.Add(item);
                encomenda.Total += item.PrecoUnitario * item.Quantidade;

                // Atualizar stock
                //produto.Stock -= item.Quantidade;
                //if (produto.Stock < 0)
                //    return BadRequest("Stock insuficiente");
            }

            await _repo.Add(encomenda);

            return Ok(_mapper.Map<EncomendaDTO>(encomenda));
        }

        // Cliente vê as suas encomendas
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Cliente")]
        [HttpGet("minhas")]
        public async Task<IActionResult> Minhas()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var all = await _repo.GetAll();
            var minhas = all.Where(e => e.UserId == userId);
            return Ok(_mapper.Map<IEnumerable<EncomendaDTO>>(minhas));
        }
        //[Authorize(AuthenticationSchemes = "Bearer", Roles = "Cliente")]
        //[HttpGet("minhas")]
        //public async Task<IActionResult> Minhas()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    var encomendas = await _repo.GetByUser(userId);

        //    return Ok(_mapper.Map<IEnumerable<EncomendaDTO>>(encomendas));
        //}
        // Admin vê todas
        //[Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        //[HttpGet]
        //public async Task<IActionResult> Todas()
        //{
        //    var all = await _repo.GetAll();
        //    return Ok(_mapper.Map<IEnumerable<EncomendaDTO>>(all));
        //}

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> AlterarEstado(int id, [FromBody] dynamic payload)
        {
            // payload.NovoEstado ou similar; aqui simplifico a alteração
            var encomenda = await _repo.GetById(id);
            if (encomenda == null) return NotFound();

            // se tiveres um campo Estado, aplicavas aqui
            // encomenda.Estado = payload.NovoEstado;

            await _repo.Update(encomenda);
            return Ok(new { message = "Estado atualizado" });
        }

        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPut("{id}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            var encomenda = await _repo.GetById(id);
            if (encomenda == null) return NotFound();

            encomenda.Estado = EstadoEncomenda.Confirmada;
            await _repo.Update(encomenda);

            return Ok();
        }
    }
}
