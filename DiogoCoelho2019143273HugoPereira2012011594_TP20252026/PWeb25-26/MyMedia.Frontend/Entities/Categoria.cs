using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace MyMedia.Frontend.Entities;
public class Categoria
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O nome da categoria é obrigatorio")]
    public string? Nome { get; set; }
    [Required]
    public int? Ordem { get; set; }
    public string? UrlImagem { get; set; }
    public byte[]? Imagem { get; set; }
    [NotMapped]
    public IFormFile? ImageFile { get; set; }

    public ICollection<SubCategoria> SubCategorias { get; set; } = new List<SubCategoria>();

}

