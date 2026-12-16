const API_BASE_URL = "/api";
const DRONE_BASE = `${API_BASE_URL}/drone`;

export const API_ENDPOINT = {
    DRONE: {
        CADASTRAR: `${DRONE_BASE}/cadastrar`,
        LISTAR_TODOS: `${DRONE_BASE}/listar_todos`,
        LISTAR_POR_ID: (id) => `${DRONE_BASE}/listar_por_id/${id}`,
        ATUALIZAR_INFORMACOES: (id) => `${DRONE_BASE}/atualizar_informacoes/${id}`,
        EXCLUIR_DRONE: (id) => `${DRONE_BASE}/excluir_drone/${id}`,
        RECARREGAR_BATERIA_DRONE: (id) => `${DRONE_BASE}/recarregar_bateria_drone/${id}`,
        LISTAR_DRONES_COM_BATERIA_BAIXA: `${DRONE_BASE}/listar_drones_com_bateria_baixa`,
    },
};