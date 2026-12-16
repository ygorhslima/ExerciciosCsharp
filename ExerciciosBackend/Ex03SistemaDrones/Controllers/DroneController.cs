using Ex03SistemaDrones.Dtos;
using Ex03SistemaDrones.Interfaces;
using Ex03SistemaDrones.Model;
using Microsoft.AspNetCore.Mvc;

namespace Ex03SistemaDrones.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DroneController(IDroneService droneService) : ControllerBase
{
    public readonly IDroneService _droneService = droneService;

    [HttpPost("cadastrar")]
    public async Task<ActionResult<Drone>> CadastrarDrone([FromBody] DronePostDTO dronePostDTO)
    {
        var drone = await _droneService.Cadastrar(dronePostDTO);
        return Ok(drone);
    }

    [HttpGet("listar_todos")]
    public async Task<ActionResult<List<DroneGetDTO>>> ListarDrones()
    {
        var drones = await _droneService.Listar();
        if (drones is null)
        {
            return NotFound(new { message = "Nenhum drone cadastrado no sistema " });
        }
        return Ok(drones);
    }

    [HttpGet("listar_por_id/{id}")]
    public async Task<ActionResult<DroneGetDTO>> BuscarDronePorid(int id)
    {
        var drone = await _droneService.BuscarPorid(id);
        if (drone is null)
        {
            return NotFound(new { message = $"o drone com id {id} não foi encontrado" });
        }
        return Ok(drone);
    }

    [HttpPut("atualizar_informacoes/{id}")]
    public async Task<ActionResult<int>> AtualizarInformacoes(int id, [FromBody] DronePutDTO dronePutDTO)
    {
        var idAtualizado = await _droneService.Atualizar(id, dronePutDTO);
        return Ok(idAtualizado);
    }

    [HttpDelete("excluir_drone/{id}")]
    public async Task<ActionResult<Drone>> ExcluirDrones(int id)
    {
        var drone = await _droneService.Excluir(id);
        return Ok(drone);
    }

    [HttpPut("recarregar_bateria_drone/{id}")]
    public async Task<ActionResult<Drone>> RecarregarBateria(int id)
    {
        var drone = await _droneService.RecarregarBateriaService(id);
        return Ok(drone);
    }

    [HttpGet("listar_drones_com_bateria_baixa")]
    public async Task<ActionResult<List<Drone>>> ListarDronesComBateriaBaixa()
    {
        var drone = await _droneService.ListarDronesComBateriaBaixaService();
        return Ok(drone);
    }
}
