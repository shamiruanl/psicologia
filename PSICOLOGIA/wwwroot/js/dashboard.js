/* ==========================================================================
   dashboard.js — comportamiento compartido por todos los dashboards de rol.
   No depende de backend: opera sobre el DOM ya renderizado por Razor y sobre
   JSON estático servido desde /mock-data/*.json.
   ========================================================================== */

document.addEventListener("DOMContentLoaded", () => {
  initPanels();
  initSortableTables();
  initTableSearch();
});

/* -------- Acordeón de secciones (.panel) -------- */
function initPanels() {
  document.querySelectorAll(".panel__header").forEach((header) => {
    header.addEventListener("click", () => {
      header.closest(".panel").classList.toggle("is-open");
    });
  });

  // Abre el primer panel por default para que la página no cargue vacía.
  const firstPanel = document.querySelector(".panel");
  if (firstPanel) firstPanel.classList.add("is-open");
}

/* -------- Orden de tablas por columna (click en <th data-sort>) -------- */
function initSortableTables() {
  document.querySelectorAll("table.data-table").forEach((table) => {
    const headers = table.querySelectorAll("th[data-sort]");
    headers.forEach((th, colIndex) => {
      th.addEventListener("click", () => {
        const tbody = table.querySelector("tbody");
        const rows = Array.from(tbody.querySelectorAll("tr"));
        const ascending = th.dataset.sortDir !== "asc";

        rows.sort((a, b) => {
          const aVal = a.children[colIndex].innerText.trim();
          const bVal = b.children[colIndex].innerText.trim();
          const aNum = parseFloat(aVal);
          const bNum = parseFloat(bVal);
          const bothNumeric = !isNaN(aNum) && !isNaN(bNum);

          const result = bothNumeric
            ? aNum - bNum
            : aVal.localeCompare(bVal, "es");

          return ascending ? result : -result;
        });

        rows.forEach((row) => tbody.appendChild(row));

        headers.forEach((h) => delete h.dataset.sortDir);
        th.dataset.sortDir = ascending ? "asc" : "desc";
      });
    });
  });
}

/* -------- Búsqueda local en tabla (input[type=search] dentro de .data-table-toolbar) -------- */
function initTableSearch() {
  document.querySelectorAll(".data-table-toolbar input[type='search']").forEach((input) => {
    const wrap = input.closest(".data-table-wrap");
    const rows = wrap.querySelectorAll("table.data-table tbody tr");
    const emptyState = wrap.querySelector(".data-table-empty");

    input.addEventListener("input", () => {
      const term = input.value.trim().toLowerCase();
      let visibleCount = 0;

      rows.forEach((row) => {
        const matches = row.innerText.toLowerCase().includes(term);
        row.style.display = matches ? "" : "none";
        if (matches) visibleCount++;
      });

      if (emptyState) {
        emptyState.style.display = visibleCount === 0 ? "block" : "none";
      }
    });
  });
}

/* -------- Carga de datos mock --------
   Cada dashboard llama loadMockData("/mock-data/coordinador-academico.json")
   y renderiza con la función de render propia de esa vista. Al conectar
   backend, se reemplaza la URL por el endpoint real de la API — el resto
   del código de render no cambia.
*/
async function loadMockData(url) {
  try {
    const response = await fetch(url);
    if (!response.ok) throw new Error(`No se pudo cargar ${url}: ${response.status}`);
    return await response.json();
  } catch (err) {
    console.error(err);
    return null;
  }
}
