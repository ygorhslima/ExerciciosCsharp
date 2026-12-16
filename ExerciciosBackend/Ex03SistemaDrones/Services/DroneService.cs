using Ex03SistemaDrones.Data;
using Ex03SistemaDrones.Dtos;
using Ex03SistemaDrones.Interfaces;
using Ex03SistemaDrones.Model;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace Ex03SistemaDrones.Services;
/*
- Um drone não pode iniciar uma entrega com bateria abaixo de 20%.
- Um drone em operação não pode iniciar outra entrega.
- Cada drone possui um limite de capacidade de carga.
*/
public class DroneService : IDroneService
{
    public readonly AppDbContext _context;
    public DroneService(AppDbContext context)
    {
        _context = context;
    }


    public async Task<int> Atualizar(int Id, DronePutDTO dronePutDTO)
    {
        var drone = await _context.Drone.FindAsync(dronePutDTO.Id);

        if (drone is null)
            throw new KeyNotFoundException($"Drone com ID {dronePutDTO.Id} não encontrado.");

        drone.Codigo = dronePutDTO.Codigo;
        drone.Modelo = dronePutDTO.Modelo;
        drone.Fabricante = dronePutDTO.Fabricante;
        drone.CapacidadeCarga = dronePutDTO.CapacidadeCarga;
        drone.NivelBateria = dronePutDTO.NivelBateria;

        await _context.SaveChangesAsync();
        return drone.Id;
    }

    public async Task<DroneGetDTO> BuscarPorid(int id)
    {
        var drone = await _context.Drone
        .AsNoTracking()
        .Where(d => d.Id == id)
        .Select(d => new DroneGetDTO
        {
            Id = d.Id,
            Codigo = d.Codigo,
            Modelo = d.Modelo,
            Fabricante = d.Fabricante,
            CapacidadeCarga = d.CapacidadeCarga,
            NivelBateria = d.NivelBateria
        })
        .FirstOrDefaultAsync();

        if (drone is null)
            throw new KeyNotFoundException($"Drone com ID {id} não encontrado.");

        return drone;
    }

    public async Task<Drone> Cadastrar(DronePostDTO dronePostDTO)
    {
        var drone = new Drone()
        {
            Codigo = dronePostDTO.Codigo,
            Modelo = dronePostDTO.Modelo,
            Fabricante = dronePostDTO.Fabricante,
            CapacidadeCarga = dronePostDTO.CapacidadeCarga,
            NivelBateria = dronePostDTO.NivelBateria,
            Status = "Disponível",
            OperacaoEntregas = new List<OperacaoEntrega>()
        };

        // adicionando ao banco o drone
        await _context.AddAsync(drone);
        // salvando as alterações
        await _context.SaveChangesAsync();
        return drone;
    }

    public async Task<Drone> Excluir(int id)
    {
        var drone = _context.Drone.FirstOrDefault(drone => drone.Id == id);
        
        if(drone is null)
            throw new KeyNotFoundException($"drone com id {id} não encontrado");

        _context.Remove(drone);
        await _context.SaveChangesAsync();
        return drone;
    }

    public async Task<List<DroneGetDTO>> Listar()
    {
        return await _context.Drone
             .AsNoTracking()
             .Select(drone => new DroneGetDTO
             {
                 Id = drone.Id,
                 Codigo = drone.Codigo,
                 Modelo = drone.Modelo,
                 Fabricante = drone.Fabricante,
                 CapacidadeCarga = drone.CapacidadeCarga,
                 NivelBateria = drone.NivelBateria
             })
             .ToListAsync();

    }

    public async Task<List<Drone>> ListarDronesComBateriaBaixaService()
    {
        var dronesComBateriaBaixa = await _context.Drone
            .Where(drone => drone.NivelBateria <= 20)
            .ToListAsync();

        return dronesComBateriaBaixa;
    }

    public async Task<Drone> RecarregarBateriaService(int id)
    {
        var drone = await _context.Drone.FindAsync(id) ?? throw new KeyNotFoundException($"Drone com ID {id} não encontrado.");

        drone.NivelBateria = 100;

        await _context.SaveChangesAsync();
        return drone;
    }
}
