
using Ex03SistemaDrones.Dtos;
using Ex03SistemaDrones.Model;

namespace Ex03SistemaDrones.Interfaces;

public interface IDroneService
{
    Task<Drone> Cadastrar(DronePostDTO dronePostDTO);
    Task<List<DroneGetDTO>> Listar();
    Task<DroneGetDTO> BuscarPorid(int id);
    Task<int> Atualizar(int id, DronePutDTO dronePutDTO);
    Task<Drone> Excluir(int id);
    Task<Drone> RecarregarBateriaService(int id);
    Task<List<Drone>> ListarDronesComBateriaBaixaService();
}
