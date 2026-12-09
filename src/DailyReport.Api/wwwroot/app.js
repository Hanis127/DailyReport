const monthInput = document.querySelector("#report-month");
const loadButton = document.querySelector("#load-report");
const refreshButton = document.querySelector("#refresh-report");
const previousMonthButton = document.querySelector("#previous-month");
const nextMonthButton = document.querySelector("#next-month");
const workplaceSearch = document.querySelector("#workplace-search");
const dayFilter = document.querySelector("#day-filter");
const statusBox = document.querySelector("#report-status");
const rowsBody = document.querySelector("#report-rows");
const caption = document.querySelector("#report-caption");
const visibleCount = document.querySelector("#visible-count");
let reportRows = [];

const now = new Date();
monthInput.value = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}`;
loadButton.addEventListener("click", loadReport);
refreshButton.addEventListener("click", loadReport);
dayFilter.addEventListener("change", renderRows);
workplaceSearch.addEventListener("input", renderRows);
previousMonthButton.addEventListener("click", () => shiftMonth(-1));
nextMonthButton.addEventListener("click", () => shiftMonth(1));
monthInput.addEventListener("keydown", event => {
  if (event.key === "Enter") loadReport();
});

function setStatus(message, isError = false) {
  statusBox.textContent = message;
  statusBox.classList.toggle("error", isError);
}

function numberValue(value) {
  if (value === null || value === undefined || value === "") return null;
  const number = Number(value);
  return Number.isFinite(number) ? number : null;
}

function formatNumber(value, decimals = 2) {
  const number = numberValue(value);
  return number === null ? "—" : number.toLocaleString(undefined, { maximumFractionDigits: decimals });
}

function formatDate(value) {
  if (!value) return "—";
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? String(value) : date.toLocaleDateString();
}

function dateKey(value) {
  return value ? String(value).slice(0, 10) : "";
}

function shiftMonth(delta) {
  if (!/^\d{4}-\d{2}$/.test(monthInput.value)) return;
  const [year, month] = monthInput.value.split("-").map(Number);
  const next = new Date(year, month - 1 + delta, 1);
  monthInput.value = `${next.getFullYear()}-${String(next.getMonth() + 1).padStart(2, "0")}`;
  loadReport();
}

async function loadReport() {
  const selected = monthInput.value;
  if (!/^\d{4}-\d{2}$/.test(selected)) {
    setStatus("Select a valid report month.", true);
    return;
  }
  const [year, month] = selected.split("-").map(Number);
  loadButton.disabled = true;
  refreshButton.disabled = true;
  setStatus("Loading MES report…");
  rowsBody.innerHTML = '<tr><td class="empty-state" colspan="14">Loading report data…</td></tr>';
  try {
    const response = await fetch(`/api/reports/${year}/${month}`, {
      headers: { Accept: "application/json" }
    });
    if (!response.ok) {
      let detail = `Request failed (${response.status}).`;
      try {
        const problem = await response.json();
        if (problem.detail) detail = problem.detail;
        else if (problem.title) detail = problem.title;
      } catch { /* Response may not contain JSON. */ }
      throw new Error(detail);
    }
    const data = await response.json();
    if (!Array.isArray(data)) throw new Error("The API returned an unexpected report format.");
    reportRows = data;
    populateDayFilter();
    updateSummary();
    renderRows();
    caption.textContent = `MES data for ${monthInput.value}`;
    setStatus(`Loaded ${reportRows.length.toLocaleString()} MES records.`);
    refreshButton.disabled = false;
  } catch (error) {
    reportRows = [];
    resetSummary();
    rowsBody.innerHTML = '<tr><td class="empty-state" colspan="14">Report could not be loaded. Check API configuration or try again.</td></tr>';
    visibleCount.textContent = "0 rows";
    setStatus(error.message || "Unable to load report.", true);
  } finally {
    loadButton.disabled = false;
  }
}

function populateDayFilter() {
  const current = dayFilter.value;
  const dates = [...new Set(reportRows.map(row => dateKey(row.planDate)).filter(Boolean))].sort();
  dayFilter.innerHTML = '<option value="all">All days</option>';
  for (const date of dates) {
    const option = document.createElement("option");
    option.value = date;
    option.textContent = new Date(date + "T12:00:00").toLocaleDateString();
    dayFilter.append(option);
  }
  if (dates.includes(current)) dayFilter.value = current;
}

function updateSummary() {
  const sum = key => reportRows.reduce((total, row) => total + (numberValue(row[key]) ?? 0), 0);
  document.querySelector("#row-count").textContent = reportRows.length.toLocaleString();
  document.querySelector("#total-output").textContent = formatNumber(sum("totalOutput"), 0);
  document.querySelector("#total-rejected").textContent = formatNumber(sum("totalRejected"), 0);
  document.querySelector("#total-badmark").textContent = formatNumber(sum("totalBadmark"), 0);
}

function resetSummary() {
  for (const id of ["row-count", "total-output", "total-rejected", "total-badmark"]) {
    document.querySelector("#" + id).textContent = "—";
  }
}

function cell(value, className = "") {
  const td = document.createElement("td");
  td.textContent = value === null || value === undefined || value === "" ? "—" : String(value);
  if (className) td.className = className;
  return td;
}

function renderRows() {
  const selectedDay = dayFilter.value;
  const query = workplaceSearch.value.trim().toLocaleLowerCase();
  const filtered = reportRows.filter(row =>
    (selectedDay === "all" || dateKey(row.planDate) === selectedDay) &&
    (!query || String(row.unitName ?? "").toLocaleLowerCase().includes(query))
  );
  rowsBody.replaceChildren();
  if (!filtered.length) {
    rowsBody.innerHTML = '<tr><td class="empty-state" colspan="14">No rows match the selected filters.</td></tr>';
  } else {
    for (const row of filtered) {
      const tr = document.createElement("tr");
      tr.append(
        cell(formatDate(row.planDate)),
        cell(row.unitName, "workplace"),
        cell(formatNumber(row.shiftsTarget, 0), "numeric"),
        cell(formatNumber(row.shiftsCount, 2), "numeric"),
        cell(row.partmasters),
        cell(formatNumber(row.totalOutput, 0), "numeric"),
        cell(formatNumber(row.totalRejected, 0), "numeric"),
        cell(formatNumber(row.totalBadmark, 0), "numeric"),
        cell(formatNumber(row.grossA), "numeric"),
        cell(formatNumber(row.netA), "numeric"),
        cell(formatNumber(row.r), "numeric"),
        cell(formatNumber(row.q), "numeric"),
        cell(formatNumber(row.grossOee), "numeric"),
        cell(formatNumber(row.netOee), "numeric")
      );
      rowsBody.append(tr);
    }
  }
  visibleCount.textContent = `${filtered.length.toLocaleString()} of ${reportRows.length.toLocaleString()} rows`;
}
