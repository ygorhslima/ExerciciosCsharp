export function renderizarDrones(drones) {
  const tbody = document.querySelector("#dados-drone-tabela");
  if (!tbody) return;
  const lista = typeof drones === "string" ? JSON.parse(drones) : drones;

  if (!Array.isArray(lista) || lista.length === 0) {
    tbody.innerHTML = /*html*/ `
      <tr>
        <td colspan="6">Nenhum drone cadastrado.</td>
      </tr>
    `;
    return;
  }

  tbody.innerHTML = lista.map((drone) => {
      const id = escapeHtml(drone.id ?? drone.Id ?? "");
      return /*html*/ `
      <tr>
        <td>${id}</td>
        <td>${escapeHtml(drone.codigo ?? drone.Codigo ?? "")}</td>
        <td>${escapeHtml(drone.modelo ?? drone.Modelo ?? "")}</td>
        <td>${escapeHtml(drone.fabricante ?? drone.Fabricante ?? "")}</td>
        <td>${escapeHtml(drone.capacidadeCarga ?? drone.CapacidadeCarga ?? "")}</td>
        <td>${escapeHtml(drone.nivelBateria ?? drone.NivelBateria ?? "")}%</td>
        <td>
          <button 
            type="button" 
            data-acao="recarregar" 
            data-id="${id}"
          >Recarregar</button>
        </td>

        <td>
          <button 
            type="button" 
            data-acao="excluir" 
            data-id="${id}"
          >Excluir</button>
        </td>
        
      </tr>
    `;
    })
    .join("");
}

function escapeHtml(valor) {
  return String(valor)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#39;");
}
