using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ex03SistemaDrones.Model;

public class OperacaoEntrega
{
    [Key]
    public int Id {get;set;}

    public int DroneId {get;set;}

    [Required]
    [MaxLength(200)]
    public string ?Destino {get;set;}
    
    [Column(TypeName = "decimal(10,2)")]
    public decimal PesoCarga {get;set;}

    public DateTime DataInicio {get;set;}
    public DateTime DataConclusao {get;set;}
    public string ?Status {get;set;}

    [ForeignKey(nameof(DroneId))]
    public Drone ?Drone {get;set;}
}