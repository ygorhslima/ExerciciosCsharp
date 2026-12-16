import { API_ENDPOINT } from "./endpoints.js";

// criar uma função auxiliar assíncrona que lê a resposta do fetch, tenta converter para JSON
// e lança um erro legível se o status HTTP indicar falha (fora de 200-299).

async function parseResponse(response) {
  // Lê o corpo da resposta como texto bruto (evita quebrar se vier vazio em um 204 No Content).
  const rawText = response.text();
  let data = null;
  if (rawText) {
    try {
      // converte a string JSON em ojeto ou array JS
      data = JSON.parse(rawText);
    } catch (error) {
      data = rawText;
    }
  }

  if (!response.ok) {
    // Tenta extrair a mensagem de erro mais útil possível:
    // 1) `title` ou `message` se `data` for objeto (ex.: ProblemDetails do ASP.NET Core);
    // 2) o próprio texto se `data` for string;
    // 3) `response.statusText` padrão do HTTP;
    // 4) uma mensagem genérica de fallback.
    const message =
      (typeof data === "object" &&
        data !== null &&
        (data.title || data.message)) ||
      (typeof data === "string" && data) ||
      response.statusText ||
      "Erro na requisição";

    const error = new Error(`HTTP ${response.status}: ${message}`);

    error.status = response.status;
    error.data = data;
    throw data;
  }
  return data;
}

export const droneService = {
  async cadastrar(drone) {
    const response = await fetch(API_ENDPOINT.DRONE.CADASTRAR, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(drone),
    });
    return parseResponse(response);
  },
  
  async listarTodos() {
    const response = await fetch(API_ENDPOINT.DRONE.LISTAR_TODOS);
    return parseResponse(response);
  },

  async listarPorId(id) {
    const response = await fetch(API_ENDPOINT.DRONE.LISTAR_POR_ID(id));
    return parseResponse(response);
  },

  async atualizarInformacoes(id, droneAtualizado){
    const response = await fetch(API_ENDPOINT.DRONE.ATUALIZAR_INFORMACOES(id),{
      method: "PUT",
      headers: {"Content-Type": "application/json"},
      body: JSON.stringify(droneAtualizado)
    });
    return parseResponse(response);
  },

  async excluir(id){
    const response = await fetch(API_ENDPOINT.DRONE.EXCLUIR_DRONE(id), {
      method: "DELETE"
    });

    return parseResponse(response);
  },

  async recarregarBateria(id){
    const response = await fetch(API_ENDPOINT.DRONE.RECARREGAR_BATERIA_DRONE(id), {
      method: "PUT"
    })

    return parseResponse(response);
  },

  async listarBateriaBaixa(){
    const response = await fetch(API_ENDPOINT.DRONE.LISTAR_DRONES_COM_BATERIA_BAIXA);
    return parseResponse(response);
  }
};
