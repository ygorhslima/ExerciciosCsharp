using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _02BibliotecaLivros.Models;

public class LivroModel
{
    [Key]
    public int Id { get; set; }
    [StringLength(200)]
    public string ?Titulo { get; set; }

    public int? AutorId {get;set;}
    
    // um livro pode ser um autor em específico
    [ForeignKey(nameof(AutorId))]
    public AutorModel ?Autor {get;set;}
}
