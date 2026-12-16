using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace _02BibliotecaLivros.Models;

public class AutorModel
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string ?Nome { get; set; }

    [StringLength(200)]
    public string ?Sobrenome { get; set; }

    // um autor pode ter criado vários livros, então para isso, é preciso criar uma lista de livros
    [JsonIgnore]
    public ICollection<LivroModel> Livros { get; set; } = [];
}
