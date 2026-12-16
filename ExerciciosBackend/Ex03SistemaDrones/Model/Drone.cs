using System.ComponentModel.DataAnnotations;

namespace Ex03SistemaDrones.Model;

public class Drone
{
    [Key]
    public int Id {get;set;}

    public string ?Codigo {get;set;}

    [Required]
    [MaxLength(150)]
    public string ?Modelo {get;set;}

    [Required]
    [MaxLength(40)]
    public string ?Fabricante {get;set;}

    public decimal CapacidadeCarga {get;set;}
    public int NivelBateria {get;set;}
    public string ?Status {get;set;}
    public DateTime DataCadastro {get;set;}

    public ICollection<OperacaoEntrega> ?OperacaoEntregas {get;set;}
}
