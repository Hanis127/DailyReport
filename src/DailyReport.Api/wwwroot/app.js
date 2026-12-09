const monthInput = document.querySelector("#report-month");
const loadButton = document.querySelector("#load-report");
const refreshButton = document.querySelector("#refresh-report");
const previousMonthButton = document.querySelector("#previous-month");
const nextMonthButton = document.querySelector("#next-month");
const workplaceSearch = document.querySelector("#workplace-search");
const statusBox = document.querySelector("#report-status");
const rowsHead = document.querySelector("#report-head");
const rowsBody = document.querySelector("#report-rows");
const sheetTabs = document.querySelector("#sheet-tabs");
const caption = document.querySelector("#report-caption");
const visibleCount = document.querySelector("#visible-count");

let reportRows = [];
let selectedSheet = null;
let workbookYear = null;
let workbookMonth = null;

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
const dataColumns = [
  ["Date", "planDate"], ["Workplace", "unitName"], ["Shift target", "shiftsTarget"],
  ["Shifts", "shiftsCount"], ["Part No.", "partmasters"], ["MES OK pcs.", "totalOutput"],
  ["Scrap", "totalRejected"], ["Badmark", "totalBadmark"], ["Gross A", "grossA"],
  ["Net A", "netA"], ["R", "r"], ["Q", "q"], ["Gross OEE", "grossOee"], ["Net OEE", "netOee"]
];

const now = new Date();
monthInput.value = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}`;
loadButton.addEventListener("click", loadReport);
refreshButton.addEventListener("click", loadReport);
previousMonthButton.addEventListener("click", () => shiftMonth(-1));
nextMonthButton.addEventListener("click", () => shiftMonth(1));
workplaceSearch.addEventListener("input", renderRows);
monthInput.addEventListener("keydown", event => { if (event.key === "Enter") loadReport(); });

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
function dateKey(value) { return value ? String(value).slice(0, 10) : ""; }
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
  if (!/^\d{4}-\d{2}$/.test(selected)) { setStatus("Select a valid report month.", true); return; }
  [workbookYear, workbookMonth] = selected.split("-").map(Number);
  loadButton.disabled = true;
  refreshButton.disabled = true;
  setStatus("Loading MES report…");
  rowsBody.innerHTML = '<tr><td class="empty-state" colspan="17">Loading report data…</td></tr>';
  try {
    const response = await fetch(`/api/reports/${workbookYear}/${workbookMonth}`, { headers: { Accept: "application/json" } });
    if (!response.ok) {
      let detail = `Request failed (${response.status}).`;
      try { const problem = await response.json(); detail = problem.detail || problem.title || detail; } catch { }
      throw new Error(detail);
    }
    const data = await response.json();
    if (!Array.isArray(data)) throw new Error("The API returned an unexpected report format.");
    reportRows = data;
    selectedSheet = "day:" + dateForDay(1);
    renderSheetTabs();
    updateSummary();
    renderRows();
    caption.textContent = `Workbook sheets for ${monthInput.value}`;
    setStatus(`Loaded ${reportRows.length.toLocaleString()} MES records. Daily sheets include every calendar day.`);
    refreshButton.disabled = false;
  } catch (error) {
    reportRows = [];
    selectedSheet = null;
    renderSheetTabs();
    updateSummary();
    renderRows();
    setStatus(error.message || "Unable to load report.", true);
  } finally { loadButton.disabled = false; }
}
function sheetDateLabel(value) {\n  const [year, month, day] = value.split("-");\n  return `${day}.${month}.${year}`;\n}\nfunction dateForDay(day) {
  return `${workbookYear}-${String(workbookMonth).padStart(2, "0")}-${String(day).padStart(2, "0")}`;
}
function renderSheetTabs() {
  sheetTabs.replaceChildren();
  if (!workbookYear || !workbookMonth) {
    const empty = document.createElement("span"); empty.className = "muted";
    empty.textContent = "Load a month to display workbook sheets."; sheetTabs.append(empty); return;
  }
  const daysInMonth = new Date(workbookYear, workbookMonth, 0).getDate();
  for (let day = 1; day <= daysInMonth; day++) {
    const date = dateForDay(day);
    const dateObject = new Date(date + "T12:00:00");
    const weekend = dateObject.getDay() === 0 || dateObject.getDay() === 6;
    addSheetTab(date, sheetDateLabel(date), "day:" + date, weekend ? "weekend" : "");
  }
  addSheetTab("Měsíční", "Měsíční", "monthly", "special");
  addSheetTab("Ruční_zadání", "Ruční zadání", "manual", "special");
  addSheetTab("Data", "Data", "data", "special");
  addSheetTab("nové_targety", "nové targety", "targets", "special");
}
function addSheetTab(label, text, key, extraClass = "") {
  const button = document.createElement("button");
  button.type = "button";
  button.className = "sheet-tab " + extraClass + (selectedSheet === key ? " active" : "");
  button.textContent = text;
  button.setAttribute("aria-pressed", String(selectedSheet === key));
  button.addEventListener("click", () => { selectedSheet = key; renderSheetTabs(); renderRows(); });
  sheetTabs.append(button);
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
  rowsHead.replaceChildren(); rowsBody.replaceChildren();
  const query = workplaceSearch.value.trim().toLocaleLowerCase();
  if (!selectedSheet) { renderPlaceholder("Select a month and load the MES report."); return; }

  if (selectedSheet === "manual") {
    renderPlaceholder("This sheet will contain the app-owned manual entries: Target, Shifts, Produced, Scrap and Badmark. Editing will be enabled after authentication and app-database API integration. No values are written to production ACTIN.");
    visibleCount.textContent = "Manual entry · not connected";
    setHeading("Ruční zadání", "App-owned manual production entries");
    return;
  }
  if (selectedSheet === "targets") {
    renderPlaceholder("The workbook's nové_targety sheet contains workplace KPI targets. Target values are not yet imported into the application, so they are intentionally not fabricated.");
    visibleCount.textContent = "Targets · not connected";
    setHeading("nové_targety", "Workplace KPI targets");
    return;
  }

  let columns;
  let displayRows;
  if (selectedSheet === "data") {
    columns = dataColumns;
    displayRows = reportRows.filter(row => !query || String(row.unitName ?? "").toLocaleLowerCase().includes(query));
    setHeading("Data", "Read-only rows returned by the approved MES procedure");
  } else if (selectedSheet === "monthly") {
    columns = monthlyColumns;
    displayRows = getMonthlyRows().filter(row => !query || row.workplace.toLocaleLowerCase().includes(query));
    setHeading("Měsíční", "Monthly production summary");
  } else {
    columns = dailyColumns;
    const date = selectedSheet.slice(4);
    displayRows = getDailyRows(date).filter(row => !query || row.workplace.toLocaleLowerCase().includes(query));
    setHeading(dateLabel(date, { day: "numeric", month: "long", year: "numeric" }), "Daily production sheet");
  }

  const header = document.createElement("tr");
  for (const [label, key] of columns) {
    const th = document.createElement("th"); th.textContent = label;
    if (key !== "workplace" && key !== "unitName" && key !== "planDate") th.className = "numeric";
    header.append(th);
  }
  rowsHead.append(header);
  if (!displayRows.length) { renderPlaceholder(reportRows.length ? "No rows match the selected sheet or filter." : "No MES records for this date."); }
  else {
    for (const row of displayRows) {
      const tr = document.createElement("tr");
      for (const [, key] of columns) {
        const value = row[key];
        const formatted = ["scrapPercent", "yield", "grossOee", "grossQ", "grossR", "grossA", "netA", "netOee"].includes(key)
          ? formatPercent(value)
          : ["target", "difference", "targetOee", "targetQ", "targetR", "targetA"].includes(key) ? "—"
          : ["shifts", "output", "scrap", "badmark", "shiftsTarget", "shiftsCount", "totalOutput", "totalRejected", "totalBadmark"].includes(key)
            ? formatNumber(value, key.toLowerCase().includes("shift") ? 1 : 0)
            : key === "planDate" ? dateLabel(dateKey(value)) : value;
        tr.append(makeCell(formatted, ["workplace", "unitName"].includes(key) ? "workplace" : "numeric"));
      }
      rowsBody.append(tr);
    }
  }
  visibleCount.textContent = `${displayRows.length.toLocaleString()} rows`;
}
function setHeading(heading, description) {
  document.querySelector("#report-heading").textContent = heading;
  document.querySelector("#page-title").textContent = heading;
  caption.textContent = description;
}
function renderPlaceholder(message) {
  const tr = document.createElement("tr");
  const td = makeCell(message, "empty-state"); td.colSpan = 17;
  tr.append(td); rowsBody.append(tr);
  rowsHead.replaceChildren();
}
function getDailyRows(date) {
  return reportRows.filter(row => dateKey(row.planDate) === date).map(row => {
    const output = numberValue(row.totalOutput), scrap = numberValue(row.totalRejected);
    return {
      workplace: String(row.unitName ?? "Unknown"), shifts: row.shiftsCount, part: row.partmasters,
      output, scrap, scrapPercent: output === null && scrap === null ? null : (scrap ?? 0) / ((scrap ?? 0) + (output ?? 0)) || 0,
      badmark: row.totalBadmark, grossOee: row.grossOee, grossQ: row.q, grossR: row.r, grossA: row.grossA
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
    const output = sum(rows, "totalOutput"), scrap = sum(rows, "totalRejected");
    return { workplace, shifts: sum(rows, "shiftsCount"), output, scrap, badmark: sum(rows, "totalBadmark"),
      scrapPercent: output + scrap > 0 ? scrap / (output + scrap) : null, yield: null };
  });
}
