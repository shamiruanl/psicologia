document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll("[data-jefatura-action]").forEach((button) => {
    button.addEventListener("click", () => handleJefaturaAction(button));
  });
});

function handleJefaturaAction(button) {
  const action = button.dataset.jefaturaAction;
  const row = button.closest("tr");

  switch (action) {
    case "toggle-supervisor":
    case "toggle-alumno":
      toggleStatus(button, row);
      break;
    case "expediente":
      showRowDetails("Expediente del alumno", row);
      break;
    case "consultar-supervisores":
      openPanel("seccion-supervisores");
      break;
    case "consultar-programa":
      showRowDetails("Programa", row);
      break;
    case "consultar-incidencia":
      showRowDetails("Incidencia", row);
      break;
    case "resolver-incidencia":
      resolveIncident(button, row);
      break;
    case "consultar-aviso":
      showRowDetails("Aviso", row);
      break;
    case "baja-aviso":
      removeAnnouncement(button, row);
      break;
    case "alta-alumno":
      addStudent();
      break;
    case "alta-aviso":
      addAnnouncement();
      break;
    case "generar-reporte":
      generateReport(button);
      break;
    case "alta-supervisor":
    case "alta-grupo":
      window.alert("Esta alta quedara disponible al conectar el formulario con el backend.");
      break;
  }
}

function toggleStatus(button, row) {
  if (!row) return;

  const badge = row.querySelector(".badge");
  if (!badge) return;

  const blocked = badge.textContent.trim().toLowerCase() === "bloqueado";
  const nextStatus = blocked ? "Activo" : "Bloqueado";
  badge.textContent = nextStatus;
  badge.className = `badge badge--${blocked ? "ok" : "danger"}`;
  button.textContent = blocked ? "Bloquear" : "Desbloquear";
}

function resolveIncident(button, row) {
  const badge = row?.querySelector(".badge");
  if (!badge) return;

  badge.textContent = "Resuelta";
  badge.className = "badge badge--ok";
  button.disabled = true;
  button.textContent = "Resuelta";
}

function removeAnnouncement(button, row) {
  if (!row || !window.confirm("Dar de baja este aviso?")) return;

  row.remove();
  const panel = button.closest(".panel");
  const count = panel?.querySelector(".panel__count");
  if (count) count.textContent = panel.querySelectorAll("tbody tr").length;
}

function showRowDetails(title, row) {
  if (!row) return;

  const values = Array.from(row.querySelectorAll("td"))
    .slice(0, -1)
    .map((cell) => cell.textContent.trim())
    .join(" | ");
  window.alert(`${title}: ${values}`);
}

function openPanel(id) {
  const panel = document.getElementById(id);
  if (panel) panel.classList.add("is-open");
  panel?.scrollIntoView({ behavior: "smooth", block: "start" });
}

function addStudent() {
  const matricula = window.prompt("Matricula:");
  const nombre = window.prompt("Nombre completo:");
  if (!matricula || !nombre) return;

  const table = document.querySelector("#seccion-alumnos tbody");
  const row = table.insertRow();
  row.innerHTML = `<td>${escapeHtml(matricula)}</td><td>${escapeHtml(nombre)}</td><td>Sin asignar</td><td>Sin asignar</td><td><span class="badge badge--ok">Activo</span></td><td><button class="btn btn--ghost" data-jefatura-action="expediente">Expediente</button> <button class="btn btn--danger-ghost" data-jefatura-action="toggle-alumno">Bloquear</button></td>`;
  row.querySelectorAll("[data-jefatura-action]").forEach((button) => button.addEventListener("click", () => handleJefaturaAction(button)));
  updatePanelCount("seccion-alumnos");
}

function addAnnouncement() {
  const title = window.prompt("Titulo del aviso:");
  const scope = window.prompt("Alcance:");
  if (!title || !scope) return;

  const table = document.querySelector("#seccion-avisos tbody");
  const row = table.insertRow();
  row.innerHTML = `<td>${escapeHtml(title)}</td><td>${new Date().toISOString().slice(0, 10)}</td><td>${escapeHtml(scope)}</td><td><button class="btn btn--ghost" data-jefatura-action="consultar-aviso">Consultar</button> <button class="btn btn--danger-ghost" data-jefatura-action="baja-aviso">Dar de baja</button></td>`;
  row.querySelectorAll("[data-jefatura-action]").forEach((button) => button.addEventListener("click", () => handleJefaturaAction(button)));
  updatePanelCount("seccion-avisos");
}

function updatePanelCount(panelId) {
  const panel = document.getElementById(panelId);
  const count = panel?.querySelector(".panel__count");
  if (count) count.textContent = panel.querySelectorAll("tbody tr").length;
}

function generateReport(button) {
  const panel = button.closest(".panel");
  const rows = Array.from(document.querySelectorAll("table.data-table tbody tr"));
  const report = [
    `Reporte: ${button.textContent.trim()}`,
    `Fecha: ${new Date().toISOString().slice(0, 10)}`,
    `Registros visibles: ${rows.length}`,
    "",
    ...rows.map((row) => Array.from(row.children).map((cell) => cell.textContent.trim()).join(","))
  ].join("\n");
  const link = document.createElement("a");
  link.href = URL.createObjectURL(new Blob([report], { type: "text/plain;charset=utf-8" }));
  link.download = "reporte-jefatura.txt";
  link.click();
  URL.revokeObjectURL(link.href);
  panel?.classList.add("is-open");
}

function escapeHtml(value) {
  const element = document.createElement("span");
  element.textContent = value;
  return element.innerHTML;
}
