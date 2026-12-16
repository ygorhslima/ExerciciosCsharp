namespace Ex03SistemaDrones.Dtos
{
    public class DronePostDTO
    {
        public string? Codigo {get;set;}
        public string? Modelo { get; set; }
        public string? Fabricante { get; set; }
        public decimal CapacidadeCarga { get; set; }
        public int NivelBateria { get; set; }
    }

    public class DroneGetDTO
    {
        public int Id {get;set;}
        public string? Codigo { get; set; }
        public string? Modelo { get; set; }
        public string? Fabricante { get; set; }
        public decimal CapacidadeCarga { get; set; }
        public int NivelBateria { get; set; }
    }

    public class DronePutDTO
    {
        public int Id {get;set;}
        public string? Codigo { get; set; }
        public string? Modelo { get; set; }
        public string? Fabricante { get; set; }
        public decimal CapacidadeCarga { get; set; }
        public int NivelBateria { get; set; }
    }
}