import { droneService } from "./core/services.js";
import { renderizarDrones } from "./components/renderizarDrones.js";
import { API_ENDPOINT } from "./core/endpoints.js";

// obtendo todos os ids do formulário
const form = document.querySelector("#form-drone");
const codigoInput = document.querySelector("#codigo");
const modeloInput = document.querySelector("#modelo");
const fabricanteInput = document.querySelector("#fabricante");
const capacidadeCargaInput = document.querySelector("#capacidadeCarga");
const nivelBateriaInput = document.querySelector("#nivelBateria");
const tbody = document.querySelector("#dados-drone-tabela");

function montarPayload() {
  return {
    Codigo: codigoInput.value.trim(),
    Modelo: modeloInput.value.trim(),
    Fabricante: fabricanteInput.value.trim(),
    CapacidadeCarga: Number(capacidadeCargaInput.value),
    NivelBateria: Number(nivelBateriaInput.value),
  };
}

async function carregarTabelas() {
  const drone = await droneService.listarTodos();
  renderizarDrones(drone);
}

// criando um novo drone
form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const payload = montarPayload();
  try {
    const droneCriado = await droneService.cadastrar(payload);
    window.alert(
      `Drone ${droneCriado.Codigo ?? payload.Codigo} foi criado com sucesso`,
    );
    form.reset();
    await carregarTabelas();
  } catch (error) {
    window.alert("Erro ao cadastrar");
    console.log(error.message);
  }
});

tbody.addEventListener("click", async (event) => {
  const botao = event.target.closest("button[data-acao]");
  if (!botao) return;


  const { acao, id } = botao.dataset;
  if (!id) return;
  try {
    if (acao === "recarregar") {
      
      const confirmacao = window.confirm("Tem certeza que deseja carregar?");
      if(!confirmacao) return;

      await droneService.recarregarBateria(id);
      await carregarTabelas();
    } else if (acao === "excluir") {
      
      const confirmacao = window.confirm("Tem certeza que deseja excluir?");
      if(!confirmacao) return;
      
      await droneService.excluir(id);
      await carregarTabelas();
    }
  } catch (error) {
    window.alert(`Erro ao executar ação "${acao}".`);
    console.error(error.message);
  }
});

document.addEventListener("DOMContentLoaded", carregarTabelas);
