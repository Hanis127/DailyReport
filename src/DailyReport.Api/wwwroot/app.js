const monthInput = document.querySelector("#report-month");
const loadButton = document.querySelector("#load-report");
const refreshButton = document.querySelector("#refresh-report");
const previousMonthButton = document.querySelector("#previous-month");
const nextMonthButton = document.querySelector("#next-month");
const workplaceSearch = document.querySelector("#workplace-search");
const statusBox = document.querySelector("#report-status");
const rowsHead = document.querySelector("#report-head");
const rowsBody = document.querySelector("#report-rows");
const dayTabs = document.querySelector("#day-tabs");
const caption = document.querySelector("#report-caption");
const visibleCount = document.querySelector("#visible-count");
const dailyViewButton = document.querySelector("#daily-view");
const monthlyViewButton = document.querySelector("#monthly-view");

let reportRows = [];
let selectedDay = null;
let currentView = "daily";

const dailyColumns = [
  ["Workplace", "workplace"], ["Target OK pcs", "target"], ["Sh.", "shifts"],
  ["Part No.", "part"], ["MES OK pcs.", "output"], ["Difference OK", "difference"],
  ["Scrap", "scrap"], ["Scrap %", "scrapPercent"], ["Badmark", "badmark"],
  ["Target Gross OEE", "targetOee"], ["Gross OEE", "grossOee"],
  ["Target Gross Q", "targetQ"], ["Gross Q", "grossQ"],
  ["Target Gross R", "targetR"], ["Gross R", "grossR"],
  ["Target Gross A", "targetA"], ["Gross A", "grossA"]
];
const monthlyColumns = [
  ["Workplace", "workplace"], ["Target OK pcs", "target"], ["Sh.", "shifts"],
  ["MES OK pcs.", "output"], ["Difference OK", "difference"], ["Scrap", "scrap"],
  ["Scrap %", "scrapPercent"], ["Badmark", "badmark"], ["Yield", "yield"]
];

const now = new Date();
monthInput.value = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}`;
loadButton.addEventListener("click", loadReport);
refreshButton.addEventListener("click", loadReport);
previousMonthButton.addEventListener("click", () => shiftMonth(-1));
nextMonthButton.addEventListener("click", () => shiftMonth(1));
workplaceSearch.addEventListener("input", renderRows);
dailyViewButton.addEventListener("click", () => setView("daily"));
monthlyViewButton.addEventListener("click", () => setView("monthly"));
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
function sum(rows, key) {
  return rows.reduce((total, row) => total + (numberValue(row[key]) ?? 0), 0);
}
function formatNumber(value, decimals = 0) {
  const number = numberValue(value);
  return number === null ? "—" : number.toLocaleString(undefined, { maximumFractionDigits: decimals });
}
function formatPercent(value) {
  const number = numberValue(value);
  return number === null ? "—" : `${(number * 100).toLocaleString(undefined, { maximumFractionDigits: 1 })}%`;
}
function dateKey(value) {
  return value ? String(value).slice(0, 10) : "";
}
function dateLabel(value, options = { day: "2-digit", month: "2-digit" }) {
  if (!value) return "—";
  const date = new Date(value + (String(value).length === 10 ? "T12:00:00" : ""));
  return Number.isNaN(date.getTime()) ? String(value) : date.toLocaleDateString(undefined, options);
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
  rowsBody.innerHTML = '<tr><td class="empty-state" colspan="17">Loading report data…</td></tr>';
  try {
    const response = await fetch(`/api/reports/${year}/${month}`, { headers: { Accept: "application/json" } });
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
    const days = [...new Set(reportRows.map(row => dateKey(row.planDate)).filter(Boolean))].sort();
    selectedDay = days[0] ?? null;
    renderDayTabs(days);
    updateSummary();
    renderRows();
    caption.textContent = `MES data for ${monthInput.value}`;
    setStatus(`Loaded ${reportRows.length.toLocaleString()} MES records across ${days.length} production days.`);
    refreshButton.disabled = false;
  } catch (error) {
    reportRows = [];
    selectedDay = null;
    renderDayTabs([]);
    updateSummary();
    rowsBody.innerHTML = '<tr><td class="empty-state" colspan="17">Report could not be loaded. Check API configuration or try again.</td></tr>';
    visibleCount.textContent = "0 rows";
    setStatus(error.message || "Unable to load report.", true);
  } finally {
    loadButton.disabled = false;
  }
}
function renderDayTabs(days) {
  dayTabs.replaceChildren();
  if (!days.length) {
    const empty = document.createElement("span");
    empty.className = "muted";
    empty.textContent = "No daily sheets available.";
    dayTabs.append(empty);
    return;
  }
  for (const day of days) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "day-tab" + (day === selectedDay ? " active" : "");
    button.textContent = dateLabel(day);
    button.setAttribute("aria-pressed", String(day === selectedDay));
    button.addEventListener("click", () => {
      selectedDay = day;
      renderDayTabs(days);
      renderRows();
    });
    dayTabs.append(button);
  }
}
function setView(view) {
  currentView = view;
  const isDaily = view === "daily";
  dailyViewButton.classList.toggle("active", isDaily);
  monthlyViewButton.classList.toggle("active", !isDaily);
  dailyViewButton.setAttribute("aria-pressed", String(isDaily));
  monthlyViewButton.setAttribute("aria-pressed", String(!isDaily));
  dayTabs.hidden = !isDaily;
  document.querySelector("#report-heading").textContent = isDaily ? "Daily report" : "Měsíční · Monthly summary";
  document.querySelector("#page-title").textContent = isDaily ? "Daily production report" : "Monthly production summary";
  renderRows();
}
function updateSummary() {
  document.querySelector("#row-count").textContent = reportRows.length.toLocaleString();
  document.querySelector("#total-output").textContent = formatNumber(sum(reportRows, "totalOutput"));
  document.querySelector("#total-rejected").textContent = formatNumber(sum(reportRows, "totalRejected"));
  document.querySelector("#total-badmark").textContent = formatNumber(sum(reportRows, "totalBadmark"));
}
function makeCell(value, className = "") {
  const td = document.createElement("td");
  td.textContent = value === null || value === undefined || value === "" ? "—" : String(value);
  if (className) td.className = className;
  return td;
}
function renderRows() {
  const query = workplaceSearch.value.trim().toLocaleLowerCase();
  const columns = currentView === "daily" ? dailyColumns : monthlyColumns;
  rowsHead.replaceChildren();
  const headerRow = document.createElement("tr");
  for (const [label, key] of columns) {
    const th = document.createElement("th");
    th.textContent = label;
    if (key !== "workplace") th.className = "numeric";
    headerRow.append(th);
  }
  rowsHead.append(headerRow);

  let displayRows = currentView === "daily" ? getDailyRows() : getMonthlyRows();
  displayRows = displayRows.filter(row => !query || row.workplace.toLocaleLowerCase().includes(query));
  rowsBody.replaceChildren();
  if (!displayRows.length) {
    const tr = document.createElement("tr");
    const td = makeCell(reportRows.length ? "No rows match the selected view or filter." : "Select a month and load the MES report.", "empty-state");
    td.colSpan = columns.length;
    tr.append(td);
    rowsBody.append(tr);
  } else {
    for (const row of displayRows) {
      const tr = document.createElement("tr");
      for (const [, key] of columns) {
        const value = row[key];
        const formatted = key === "scrapPercent" || key === "yield" || ["grossOee", "grossQ", "grossR", "grossA"].includes(key)
          ? formatPercent(value)
          : ["target", "difference", "targetOee", "targetQ", "targetR", "targetA"].includes(key) ? "—"
          : ["shifts", "part", "output", "scrap", "badmark"].includes(key) ? formatNumber(value, key === "shifts" ? 1 : 0)
          : value;
        tr.append(makeCell(formatted, key === "workplace" ? "workplace" : "numeric"));
      }
      rowsBody.append(tr);
    }
  }
  visibleCount.textContent = `${displayRows.length.toLocaleString()} rows${currentView === "daily" && selectedDay ? ` · ${dateLabel(selectedDay, { day: "numeric", month: "long", year: "numeric" })}` : ""}`;
}
function getDailyRows() {
  return reportRows
    .filter(row => dateKey(row.planDate) === selectedDay)
    .map(row => {
      const output = numberValue(row.totalOutput);
      const scrap = numberValue(row.totalRejected);
      return {
        workplace: String(row.unitName ?? "Unknown"),
        shifts: row.shiftsCount,
        part: row.partmasters,
        output,
        scrap,
        scrapPercent: output === null && scrap === null ? null : (scrap ?? 0) / ((scrap ?? 0) + (output ?? 0)) || 0,
        badmark: row.totalBadmark,
        grossOee: row.grossOee,
        grossQ: row.q,
        grossR: row.r,
        grossA: row.grossA
      };
    });
}
function getMonthlyRows() {
  const groups = new Map();
  for (const row of reportRows) {
    const workplace = String(row.unitName ?? "Unknown");
    if (!groups.has(workplace)) groups.set(workplace, []);
    groups.get(workplace).push(row);
  }
  return [...groups.entries()].map(([workplace, rows]) => {
    const output = sum(rows, "totalOutput");
    const scrap = sum(rows, "totalRejected");
    return {
      workplace,
      shifts: sum(rows, "shiftsCount"),
      output,
      scrap,
      badmark: sum(rows, "totalBadmark"),
      scrapPercent: output + scrap > 0 ? scrap / (output + scrap) : null,
      yield: output + scrap > 0 ? output / (output + scrap) : null
    };
  }).sort((a, b) => a.workplace.localeCompare(b.workplace));
}
