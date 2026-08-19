using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMedia.API.Data;
using MyMedia.API.Entities;
using MyMedia.API.Entities.Enum;
using MyMedia.API.Repositories.Interfaces;
using MyMedia.Shared.Data.DTO.ProdutoDTO;
using System.Security.Claims;

namespace MyMedia.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoRepository _repo;
        private readonly IMapper _mapper;

        public ProdutosController(IProdutoRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetAll()
        {
            var produtos = await _repo.GetAll();
            return Ok(_mapper.Map<IEnumerable<ProdutoDTO>>(produtos));
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<ProdutoDTO>> GetById(int id)
        {
            var produto = await _repo.GetById(id);
            if (produto == null) return NotFound();
            return Ok(_mapper.Map<ProdutoDTO>(produto));
        }

        [HttpGet("categoria/{categoriaId}")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetByCategoria(int categoriaId)
        {
            var produtos = await _repo.GetByCategoria(categoriaId);
            return Ok(_mapper.Map<IEnumerable<ProdutoDTO>>(produtos));
        }

        // Listar produtos de um fornecedor
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Fornecedor")]
        [HttpGet("fornecedor/meus")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosDoFornecedor()
        {
            // Obter o userId do token do fornecedor
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // Buscar produtos do fornecedor no repositório
            var produtos = await _repo.GetByFornecedor(userId);

            // Mapear para DTO
            var produtosDto = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDto);
        }


        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProdutoCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var produto = _mapper.Map<Produto>(dto);
            await _repo.Add(produto);

            var produtoDto = _mapper.Map<ProdutoDTO>(produto);
            return Ok(produtoDto);
        }

        // Criar produto como fornecedor (ficar pendente de aprovação)
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Fornecedor")]
        [HttpPost("fornecedor")]
        public async Task<IActionResult> CriarProdutoFornecedor(ProdutoCreateDTO dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                PrecoBase = dto.PrecoBase,
                Stock = dto.Stock,
                CategoriaId = dto.CategoriaId,
                SubCategoriaId = dto.SubCategoriaId,
                FornecedorId = userId,
                Imagem = dto.Imagem,

                Estado = EstadoProduto.Pendente,
                Ativo = false
            };

            await _repo.Add(produto);
            //await _repo.SaveChangesAsync();

            return Ok(produto);
        }

        // Aprovar produto e definir preço final
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPut("{id}/aprovar")]
        public async Task<IActionResult> AprovarOuAtivarProduto(int id, [FromBody] AprovarProdutoDTO dto)
        {
            var produto = await _repo.GetById(id);
            if (produto == null) return NotFound();

            // Apenas atualiza PrecoFinal se ainda não estiver Visível
            if (produto.Estado != EstadoProduto.Visivel)
                produto.PrecoFinal = produto.PrecoBase * (1 + dto.MargemPercentual / 100);

            // Estado sempre Visível quando aprovado ou reativado
            produto.Estado = EstadoProduto.Visivel;
            produto.Ativo = true;

            await _repo.Update(produto);
            return NoContent();
        }

        // Tornar produto invisível (desativar)
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPut("{id}/invisivel")]
        public async Task<IActionResult> TornarInvisivel(int id)
        {
            var produto = await _repo.GetById(id);
            if (produto == null) return NotFound();

            produto.Ativo = false;
            produto.Estado = EstadoProduto.Invisivel;

            await _repo.Update(produto);
            return NoContent();
        }

        // Ativar ou desativar produto
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario")]
        [HttpPost("toggleativo/{id}")]
        public async Task<IActionResult> ToggleAtivo(int id)
        {
            var produto = await _repo.GetById(id);
            if (produto == null) return NotFound();


            produto.Ativo = !produto.Ativo;
            await _repo.Update(produto);

            return Ok(new { message = $"Produto {(produto.Ativo ? "ativado" : "desativado")}" });
        }

        // Atualizar produto
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario,Fornecedor")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProdutoCreateDTO dto)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing);
            await _repo.Update(existing);

            return Ok(new { message = "Produto atualizado" });
        }

        //Apagar produto apenas se não tiver sido vendido
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin,Funcionario, Fornecedor")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Apagar(int id)
        {
            //var produto = await _repo.GetById(id);
            var produto = await _repo.GetWithItensEncomendaById(id);
            //var produto = await _repo.Produtos
            //    .Include(p => p.ItensEncomenda)
            //    .FirstOrDefaultAsync(p => p.Id == id);

            if (produto == null)
                return NotFound();

            if (produto.ItensEncomenda.Any())
                return BadRequest("Produto já foi vendido");

            await _repo.Delete(produto);


            return NoContent();
        }

        [HttpGet("destaque/{categoriaId}")]
        public async Task<IActionResult> GetProdutoDestaque(int categoriaId)
        {
            var produto = await _repo.GetProdutoDestaquePorCategoria(categoriaId);
            if (produto == null)
                return NoContent(); // sem produto destaque
            return Ok(produto);
        }


    }
}
