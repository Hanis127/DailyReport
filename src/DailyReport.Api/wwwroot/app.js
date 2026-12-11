
// UI localization (English / Czech). The selected language is stored in this browser.
const translations = {
  "MES production report": "Výrobní report MES",
  "MES · read only": "MES · pouze pro čtení",
  "PRODUCTION REPORT": "VÝROBNÍ REPORT",
  "Daily production report": "Denní výrobní report",
  "Excel-inspired layout · import your local .xlsm/.xlsx to inspect original sheets; MES remains read-only.": "Rozložení podobné Excelu · importujte místní .xlsm/.xlsx pro zobrazení původních listů; MES zůstává pouze pro čtení.",
  "Month": "Měsíc",
  "Load report": "Načíst report",
  "Monthly totals": "Měsíční součty",
  "MES OK pcs.": "MES OK ks",
  "Scrap": "Zmetky",
  "Badmark": "Badmark",
  "Workplace records": "Záznamy pracovišť",
  "Daily report": "Denní report",
  "Loading the current month…": "Načítání aktuálního měsíce…",
  "Excel file": "Soubor Excel",
  "Import workbook": "Importovat sešit",
  "Export sheet CSV": "Exportovat list CSV",
  "Download Excel": "Stáhnout Excel",
  "Find workplace": "Najít pracoviště",
  "Workplace…": "Pracoviště…",
  "Refresh": "Obnovit",
  "MES not connected – manual entry in the table": "MES není zapojen – ruční zápis do tabulky",
  "MES connected – manual entry in FieldClient": "MES zapojen – ruční zápis do FieldClient",
  "No shift scheduled in MES": "V MES není naplánována směna",
  "Line total / Workplace highlighted in orange": "Součet linek / Workplace oranžově",
  "Import an Excel workbook or load MES data.": "Importujte sešit Excel nebo načtěte data MES.",
  "0 rows": "0 řádků",
  "Imported workbook values are read-only in this preview. Uploads stay in app memory and are not committed to Git.": "Hodnoty importovaného sešitu jsou v tomto náhledu pouze pro čtení. Nahrané soubory zůstávají v paměti aplikace a neukládají se do Gitu.",
  "Data mapping note": "Poznámka k mapování dat",
  "The MES procedure provides actual production and KPI values. KPI targets are maintained in the visible nové_targety reference sheet. Target OK pcs. still requires its source value; production ACTIN remains read-only.": "Procedura MES poskytuje skutečné hodnoty výroby a KPI. Cíle KPI jsou vedeny v referenčním listu nové_targety. Cílový počet OK ks stále vyžaduje zdrojovou hodnotu; databáze ACTIN zůstává pouze pro čtení.",
  "Cell note": "Poznámka k buňce",
  "Note": "Poznámka",
  "Write a note for this cell…": "Zadejte poznámku k této buňce…",
  "Cancel": "Zrušit",
  "Delete note": "Smazat poznámku",
  "Save note": "Uložit poznámku",
  "Enter values – 100% Check": "Zadat hodnoty – 100% Check",
  "Number of shifts": "Počet směn",
  "Produced OK pcs.": "Vyrobeno OK ks",
  "Save": "Uložit",
  "Workplace": "Pracoviště",
  "Target OK pcs": "Cíl OK ks",
  "Sh.": "Sm.",
  "Part No.": "Číslo dílu",
  "Difference OK": "Plnění cíle OK",
  "Scrap %": "Zmetkovitost %",
  "Target Gross OEE": "Cíl Gross OEE",
  "Gross OEE": "Gross OEE",
  "Target Gross Q": "Cíl Gross Q",
  "Gross Q": "Gross Q",
  "Target Gross R": "Cíl Gross R",
  "Gross R": "Gross R",
  "Target Gross A": "Cíl Gross A",
  "Gross A": "Gross A",
  "Yield": "Výtěžnost",
  "Date": "Datum",
  "Shift target": "Cíl směn",
  "Shifts": "Směny",
  "Net A": "Net A",
  "R": "R",
  "Q": "Q",
  "Net OEE": "Net OEE",
  "Slitter": "Podélná řezačka",
  "Multichamfering machine 1": "Multisrážečka 1",
  "Multichamfering machine 2": "Multisrážečka 2",
  "Multichamfering machine 3": "Multisrážečka 3",
  "Line": "Linka",
  "Daily production sheet": "Denní výrobní list",
  "Monthly production summary": "Měsíční přehled výroby",
  "Read-only rows returned by the approved MES procedure": "Řádky pouze pro čtení vrácené schválenou procedurou MES",
  "No workbook has been imported. Import your original .xlsm report to inspect the Ruční_zadání sheet.": "Není importován žádný sešit. Importujte původní report .xlsm pro zobrazení listu Ruční_zadání.",
  "Import the original Excel workbook to inspect this sheet": "Importujte původní sešit Excel pro zobrazení tohoto listu",
  "Target reference values · stored separately from MES production data": "Referenční cílové hodnoty · uložené odděleně od výrobních dat MES",
  "Worksheet not found in imported workbook.": "List nebyl v importovaném sešitu nalezen.",
  "No cells match the search.": "Vyhledávání neodpovídá žádným buňkám.",
  "No rows match the selected sheet or filter.": "Vybranému listu nebo filtru neodpovídají žádné řádky.",
  "No MES records for this date.": "Pro toto datum nejsou v MES žádné záznamy.",
  "There is no visible sheet data to export.": "Nejsou k dispozici žádná viditelná data k exportu.",
  "Manual entry sheet": "List ručního zadání",
  "rows": "řádků",
  "target lines": "cílových linek",
  "Manual entry": "Ruční zadání",
  "Manual_entry": "Ruční_zadání",
  "Monthly": "Měsíční",
  "new_targets": "nové_targety",
  "Není naplánována směna v MES": "V MES není naplánována směna",
  "Language": "Jazyk",
  "Summary": "Souhrn",
  "Poznámky k tomuto dni": "Poznámky k tomuto dni",
  "Add cell note": "Přidat poznámku k buňce",
  "Open cell note": "Otevřít poznámku k buňce",
  "Saving…": "Ukládání…",
  "Deleting…": "Mazání…",
  "Enter non-negative numeric values in all fields.": "Ve všech polích zadejte nezáporné číselné hodnoty.",
  "Shift count cannot exceed 31.": "Počet směn nemůže být vyšší než 31.",
  "Saving to the DailyReport application database…": "Ukládání do aplikační databáze DailyReport…",
  "No notes have been saved for this day yet.": "Pro tento den zatím nejsou uložené žádné poznámky.",
  "Total": "Součet",
  "Manual data entry": "Ruční zápis dat",
  "Excel row and cell color legend": "Legenda barev řádků a buněk Excelu",
  "Workbook sheets": "Listy sešitu",
  "Internal application prototype": "Interní prototyp aplikace"
};
let currentLanguage = (()=>{try{return localStorage.getItem("dailyreport-language")==="en"?"en":"cs";}catch{return "cs";}})();
function tr(value) {
  const text=String(value);
  if(currentLanguage==="cs") {
    if(translations[text]) return translations[text];
    let match;
    if((match=/^Loaded ([\\d,]+) MES records\\. Production source is read-only\\.$/.exec(text))) return `Načteno ${match[1]} záznamů MES. Zdroj výroby je pouze pro čtení.`;
    if((match=/^Manual entry for 100% Check on (.+) saved in the DailyReport database\\.$/.exec(text))) return `Ruční zadání pro 100% Check dne ${match[1]} bylo uloženo do databáze DailyReport.`;
    if((match=/^Showing first ([\\d,]+) matching rows of ([\\d,]+)\\. Use search to narrow the sheet\\.$/.exec(text))) return `Zobrazeno prvních ${match[1]} z ${match[2]} odpovídajících řádků. Pro zúžení výsledků použijte vyhledávání.`;
    if((match=/^Exported visible rows from (.+) to CSV\\.$/.exec(text))) return `Viditelné řádky z ${match[1]} byly exportovány do CSV.`;
    return text;
  }
  for(const [english,czech] of Object.entries(translations)) if(czech===text) return english;
  return text;
}
function applyStaticTranslations() {
  document.documentElement.lang = currentLanguage;
  document.querySelectorAll("[data-i18n]").forEach(el => { const key=el.dataset.i18n; if(el.dataset.i18nOriginal===undefined) el.dataset.i18nOriginal=el.textContent; el.textContent=tr(el.dataset.i18nOriginal); });
  document.querySelectorAll("[data-i18n-placeholder]").forEach(el => { const key=el.dataset.i18nPlaceholder; if(el.dataset.i18nPlaceholderOriginal===undefined) el.dataset.i18nPlaceholderOriginal=el.getAttribute("placeholder")||""; el.setAttribute("placeholder",tr(el.dataset.i18nPlaceholderOriginal)); });
  document.querySelectorAll("[data-i18n-aria-label]").forEach(el => { if(el.dataset.i18nAriaOriginal===undefined) el.dataset.i18nAriaOriginal=el.getAttribute("aria-label")||""; el.setAttribute("aria-label",tr(el.dataset.i18nAriaOriginal)); });
  const picker=document.querySelector("#language-picker"); if(picker) picker.value=currentLanguage;
}
function setLanguage(language) {
  currentLanguage=language==="cs"?"cs":"en"; try{localStorage.setItem("dailyreport-language",currentLanguage);}catch{} applyStaticTranslations();
  renderSheetTabs(); renderRows(); updateSummary();
  if(selectedSheet?.startsWith("day:")) renderDayNotesSummary();
  if(statusBox.dataset.statusKey) statusBox.textContent=tr(statusBox.dataset.statusKey);
}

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
const workbookFile = document.querySelector("#workbook-file");
const importButton = document.querySelector("#import-workbook");
const exportSheetButton = document.querySelector("#export-sheet");
const exportSourceButton = document.querySelector("#export-source");

let reportRows = [];
let importedWorkbook = null;
let selectedSheet = null;
let workbookYear = null;

let cellNotes = new Map();
const manualEntries = new Map();
let activeManualDate = null;
let activeManualEntry = null;
const manualDialog = document.querySelector("#manual-entry-dialog");
const manualMeta = document.querySelector("#manual-entry-meta");
const manualError = document.querySelector("#manual-entry-error");
const manualSaveButton = document.querySelector("#manual-entry-save");
const manualCancelButton = document.querySelector("#manual-entry-cancel");
const manualInputs = Object.fromEntries(["targetOkPieces","shiftCount","producedPieces","rejects","badmark"].map(key => [key, document.querySelector(`#manual-${key}`)]));
let activeNoteAddress = null;
const noteDialog = document.querySelector("#cell-note-dialog");
const noteText = document.querySelector("#cell-note-text");
const noteMeta = document.querySelector("#cell-note-meta");
const noteError = document.querySelector("#cell-note-error");
const noteSaveButton = document.querySelector("#cell-note-save");
const noteDeleteButton = document.querySelector("#cell-note-delete");
const noteCancelButton = document.querySelector("#cell-note-cancel");
const noteFields = { target:"targetOutput", shifts:"shifts", part:"partmasters", output:"mesOutput", difference:"difference", scrap:"scrap", scrapPercent:"scrapPercent", badmark:"badmark", grossOee:"grossOee", grossQ:"grossQ", grossR:"grossR", grossA:"grossA", yield:"yield" };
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

const targetColumns = [["Line","workplace"],["Target Gross OEE","targetOee"],["Gross OEE","grossOee"],["Target Gross Q","targetQ"],["Gross Q","grossQ"],["Target Gross R","targetR"],["Gross R","grossR"],["Target Gross A","targetA"],["Gross A","grossA"]];
const targetRows = [["Slitter",0.1,0.0959,1,1,0.5,0.5434,0.2,0.1765],["Multichamfering machine 1",0.18,0.1558,1,1,0.58,0.417,0.3103,0.3736],["Multichamfering machine 2",0.38,0.3421,1,0.9998,0.8,0.8375,0.475,0.4086],["Multichamfering machine 3",0.38,0.3421,1,0.9994,0.8,0.8039,0.475,0.3961],["Press 1",0.77,0.6981,0.9972,0.9974,0.95,0.8884,0.8128,0.7878],["Press 2",0.8,0.7199,0.9972,0.9985,0.95,0.937,0.8445,0.7694],["Press 3",0.6,0.6841,0.9972,0.9984,0.95,0.9134,0.6333,0.7502],["Press 4",0.77,0.7346,0.9972,0.9973,0.95,0.9375,0.8128,0.7858],["Press 5",0.75,0.6718,0.9972,0.9989,0.95,0.9151,0.7917,0.7349],["Bihler 3C",0.5,0.4383,0.999,0.9986,0.8342,0.8409,0.6,0.552],["Bihler 4D",0.35,0.1648,0.999,0.9992,0.75,0.6897,0.4672,0.2392],["5B Line",0.4,0.3483,0.999,0.9985,0.9,0.8561,0.4449,0.4032],["8A Line",0.4,0.4228,0.999,0.9941,0.7,0.7463,0.572,0.5699],["Chamfering 1",0.5,0.2631,0.9995,1,0.95,0.9558,0.5266,0.2752],["Chamfering 2",0.5,null,0.9995,null,0.95,null,0.5266,null],["Welding",0.85,0.7448,0.9995,0.998,1,1.181,0.8504,0.632],["Assembly",0.8,0.7649,0.9999,1,0.95,1.1568,0.8422,0.6612],["Assembly 2",0.4,0.6337,0.9999,1,0.5,1.1214,0.8,0.5651],["Grooving TW",0.8,null,0.9999,null,1,null,0.8001,null],["BG Press 1",0.69,0.238,0.9999,null,0.95,0.238,0.7264,null],["BG CNC 1",0.69,0.238,0.9999,null,0.95,0.238,0.7264,null],["Line 1",0.68,0.677,0.99,0.9909,0.9,0.8836,0.7632,0.7732],["Line 2",0.7,0.6898,0.99,0.9909,0.9,0.8836,0.7856,0.7926],["Line 3",0.62,0.5243,0.99,0.9831,0.9,0.8371,0.6959,0.637],["Line 4",0.6,0.6371,0.99,0.9894,0.9,0.8341,0.6734,0.772],["Line 6",0.565,0.5274,0.99,0.9755,0.8,0.905,0.7134,0.5975],["Line 7",0.62,0.6031,0.99,0.9831,0.9,0.8371,0.6959,0.6399],["InkJet 1",0.68,0.4383,0.999,0.9986,0.9,0.841,0.7563,null],["InkJet 2",0.65,0.4383,0.999,0.9986,0.95,0.841,0.6849,null],["InkJet 3",0.65,0.4383,0.999,0.9986,0.95,0.841,0.6849,null],["InkJet 4",0.68,0.4383,0.999,0.9986,0.9,0.841,0.7563,null],["InkJet 5",0.7,0.4383,0.999,0.9986,0.95,0.841,0.7376,null],["InkJet 6",0.68,0.4383,0.999,0.9986,0.9,0.841,0.7563,null],["InkJet 7",0.68,0.4383,0.999,0.9986,0.95,0.841,0.7563,null],["Coating Line 1",0.38,null,0.98,null,0.65,null,0.5966,null],["Six-Point",0.54,null,0.999,null,0.9,null,0.6006,null],["Plating",0.7,0.4383,0.999,0.9986,1,0.841,0.7007,null],["Grading 1",0.71,0.4383,0.999,0.9986,0.9,0.8409,0.7897,null],["Grading 2",0.8,0.4383,0.999,0.9986,0.95,0.8409,0.843,null],["TFB01",0.92,0.4383,0.9993,0.9986,1,0.8409,0.9206,null],["TFB02",0.92,0.4383,0.9993,0.9986,1,0.8409,0.9206,null],["TFB03",0.92,0.4383,0.9993,0.9986,1,0.8409,0.9206,null],["TFB04",0.9,0.4383,0.9993,0.9986,1,0.8409,0.9006,null],["TFB05",0.9,0.4383,0.9993,0.9986,1,0.8409,0.9006,null],["TFB06",0.92,0.4383,0.9993,0.9986,1,0.8409,0.9206,null],["TFB07",0.9,0.4383,0.9993,0.9986,1,0.8409,0.9006,null],["TFB08",0.8,0.4383,0.9993,0.9986,1,0.8409,0.8006,null],["TFB09",0.9,0.4383,0.9993,0.9986,1,0.8409,0.9006,null],["TFB10",0.9,0.4383,0.9993,0.9986,1,0.8409,0.9006,null]].map(([workplace,targetOee,grossOee,targetQ,grossQ,targetR,grossR,targetA,grossA]) => ({workplace,targetOee,grossOee,targetQ,grossQ,targetR,grossR,targetA,grossA}));
const targetByWorkplace = new Map(targetRows.map(row => [row.workplace.toLocaleLowerCase(), row]));
const visibleWorkplaceNames = [
  "Slitter", "Multichamfering machine 1", "Multichamfering machine 3",
  "Press 1", "Press 3", "Bihler 3C", "Bihler 4D", "5B Line", "8A Line",
  "Chamfering 1", "Chamfering 2", "Welding", "Assembly", "Assembly 2",
  "BG CNC 1", "BG Press 1", "100% Check"
];
const visibleWorkplaceSet = new Set(visibleWorkplaceNames.map(name => name.toLocaleLowerCase()));
function isVisibleWorkplace(name) {
  return visibleWorkplaceSet.has(String(name ?? "").trim().toLocaleLowerCase());
}


const dataColumns = [
  ["Date", "planDate"], ["Workplace", "unitName"], ["Shift target", "shiftsTarget"],
  ["Shifts", "shiftsCount"], ["Part No.", "partmasters"], ["MES OK pcs.", "totalOutput"],
  ["Scrap", "totalRejected"], ["Badmark", "totalBadmark"], ["Gross A", "grossA"],
  ["Net A", "netA"], ["R", "r"], ["Q", "q"], ["Gross OEE", "grossOee"], ["Net OEE", "netOee"]
];

const now = new Date();
monthInput.value = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}`;
document.querySelector("#language-picker").addEventListener("change",event=>setLanguage(event.target.value));
applyStaticTranslations();
loadButton.addEventListener("click", loadReport);
refreshButton.addEventListener("click", loadReport);
previousMonthButton.addEventListener("click", () => shiftMonth(-1));
nextMonthButton.addEventListener("click", () => shiftMonth(1));
workplaceSearch.addEventListener("input", renderRows);
monthInput.addEventListener("keydown", event => { if (event.key === "Enter") loadReport(); });
importButton.addEventListener("click", importWorkbook);
workbookFile.addEventListener("change", () => {
  importButton.disabled = !workbookFile.files.length;
  if (workbookFile.files.length) setStatus(`Ready to import ${workbookFile.files[0].name}.`);
});
importButton.disabled = true;
exportSheetButton.addEventListener("click", exportCurrentSheetCsv);
exportSourceButton.addEventListener("click", () => {
  if (!workbookYear || !workbookMonth) return;
  window.location.href = `/api/reports/${workbookYear}/${workbookMonth}/export`;
});


function manualEntryKey(date, workplace="100% Check") { return `${date}|${workplace}`; }
async function loadManualEntriesForMonth(year, month) {
  const response = await fetch(`/api/manual-entries/month/${year}/${month}`, { headers: { Accept: "application/json" } });
  if (!response.ok) throw new Error(`Manual entries load failed (${response.status}).`);
  const entries = await response.json();
  manualEntries.clear();
  for (const entry of entries) manualEntries.set(manualEntryKey(String(entry.reportDate).slice(0,10)), entry);
}
async function loadManualEntryForDate(date) {
  const key=manualEntryKey(date);
  try {
    const response=await fetch(`/api/manual-entries/${encodeURIComponent(date)}/${encodeURIComponent("100% Check")}`,{headers:{Accept:"application/json"}});
    if(response.status===404) manualEntries.delete(key);
    else if(!response.ok) throw new Error(`Manual entry load failed (${response.status}).`);
    else manualEntries.set(key,await response.json());
  } catch(error) { setStatus(error.message||"Could not load manual entry.",true); }
  if(selectedSheet===`day:${date}`) renderRows();
}
function openManualEntry(date, entry) {
  activeManualDate=date; activeManualEntry=entry??null;
  for(const [key,input] of Object.entries(manualInputs)) input.value=entry?.[key]??"";
  manualMeta.textContent=entry?`Last updated by ${entry.updatedBy} · ${new Date(entry.updatedAtUtc).toLocaleString()} · revision ${entry.revision}`:"New manual entry · your Windows account will be recorded automatically.";
  manualError.textContent=""; manualSaveButton.disabled=false; manualDialog.showModal();
}
async function saveManualEntry() {
  if(!activeManualDate)return;
  const values={};
  for(const [key,input] of Object.entries(manualInputs)) {
    const raw=input.value.trim();
    if(raw===""){values[key]=null;continue;}
    const value=Number(raw);
    if(!Number.isFinite(value)||value<0){manualError.textContent=tr("Enter non-negative numeric values in all fields.");return;}
    values[key]=value;
  }
  if(values.shiftCount!==null&&values.shiftCount>31){manualError.textContent=tr("Shift count cannot exceed 31.");return;}
  manualSaveButton.disabled=true; manualError.textContent=tr("Saving to the DailyReport application database…");
  try {
    const date=activeManualDate, key=manualEntryKey(date);
    const response=await fetch(`/api/manual-entries/${encodeURIComponent(date)}/${encodeURIComponent("100% Check")}`,{method:"PUT",headers:{"Content-Type":"application/json",Accept:"application/json"},body:JSON.stringify({...values,expectedRevision:activeManualEntry?.revision??null})});
    const result=await response.json().catch(()=>({}));
    if(response.status===409&&result.current){activeManualEntry=result.current;manualEntries.set(key,result.current);for(const [field,input] of Object.entries(manualInputs))input.value=result.current[field]??"";manualMeta.textContent=`Changed by ${result.current.updatedBy} · revision ${result.current.revision}`;manualError.textContent="Another user saved this entry first. The latest values are now loaded; review them and save again if needed.";return;}
    if(!response.ok)throw new Error(result.error||result.detail||`Save failed (${response.status}).`);
    manualEntries.set(key,result); activeManualEntry=result; manualDialog.close();
    if(selectedSheet===`day:${date}`)renderRows();
    setStatus(`Manual entry for 100% Check on ${date} saved in the DailyReport database.`);
  } catch(error){manualError.textContent=error.message||"Could not save manual entry.";}
  finally{manualSaveButton.disabled=false;}
}
manualSaveButton.addEventListener("click",saveManualEntry);
manualCancelButton.addEventListener("click",()=>manualDialog.close());

function noteAddressKey(a) { return [a.reportYear,a.reportMonth,a.reportDate??"",a.workplaceKey??"",a.fieldKey,a.scopeKey??""].join("|"); }
function currentNoteAddress(date, workplace, fieldKey) { const p=date.split("-").map(Number); return {reportYear:p[0],reportMonth:p[1],reportDate:date,workplaceKey:workplace,fieldKey,scopeKey:null}; }
async function loadCellNotes(year,month) {
 const response=await fetch("/api/cell-notes/"+year+"/"+month,{headers:{Accept:"application/json"}});
 if(!response.ok) throw new Error("Could not load cell notes ("+response.status+").");
 const notes=await response.json(); cellNotes=new Map(notes.map(n=>[noteAddressKey(n.address),n]));
}

const noteFieldLabels = Object.fromEntries(Object.entries(noteFields).map(([column,field]) => [field, (dailyColumns.find(item=>item[1]===column)||monthlyColumns.find(item=>item[1]===column)||[column])[0]]));
function renderDayNotesSummary() {
 const panel=document.querySelector("#day-notes-summary");
 panel.replaceChildren();
 const isDay=selectedSheet?.startsWith("day:");
 panel.hidden=!isDay;
 if(!isDay)return;
 const date=selectedSheet.slice(4);
 const notes=[...cellNotes.values()].filter(note=>note.address.reportDate===date)
  .sort((a,b)=>String(a.address.workplaceKey??"").localeCompare(String(b.address.workplaceKey??"")) || String(a.address.fieldKey).localeCompare(String(b.address.fieldKey)));
 const heading=document.createElement("h3"); heading.textContent=currentLanguage==="cs"?"Poznámky k tomuto dni ("+notes.length+")":"Notes for this day ("+notes.length+")"; panel.append(heading);
 if(!notes.length) {
  const empty=document.createElement("p"); empty.className="day-notes-empty"; empty.textContent=currentLanguage==="cs"?"Pro tento den zatím nejsou uložené žádné poznámky.":"No notes have been saved for this day yet."; panel.append(empty); return;
 }
 const list=document.createElement("div"); list.className="day-notes-list";
 for(const note of notes) {
  const item=document.createElement("article"); item.className="day-note-item";
  const top=document.createElement("div"); top.className="day-note-heading";
  const location=document.createElement("strong"); location.textContent=(note.address.workplaceKey||tr("Summary"))+" · "+tr(noteFieldLabels[note.address.fieldKey]||note.address.fieldKey);
  const meta=document.createElement("span"); meta.textContent=note.updatedBy+" · "+new Date(note.updatedAtUtc).toLocaleString();
  const body=document.createElement("p"); body.textContent=note.text;
  top.append(location,meta); item.append(top,body); list.append(item);
 }
 panel.append(list);
}
function addCellNoteControl(cell,address) {
 const note=cellNotes.get(noteAddressKey(address));
 const button=document.createElement("button"); button.type="button"; button.className="cell-note-marker"+(note?" has-note":"");
 button.textContent=note?"▣":"＋";
 button.title=note
  ? note.text + "\n\n" + note.updatedBy + " · " + new Date(note.updatedAtUtc).toLocaleString()
  : "Add cell note";
 button.setAttribute("aria-label",note?tr("Open cell note"):tr("Add cell note"));
 button.addEventListener("click",event=>{event.stopPropagation();openCellNote(address,note);});
 cell.classList.add("cell-note-enabled"); cell.append(button);
}
function openCellNote(address,note) {
 activeNoteAddress=address; noteText.value=note?.text??"";
 noteMeta.textContent=note?"Last updated by "+note.updatedBy+" · "+new Date(note.updatedAtUtc).toLocaleString()+" · revision "+note.revision:"New note · your Windows account will be recorded automatically.";
 noteError.textContent=""; noteSaveButton.disabled=false; noteDeleteButton.hidden=!note; noteDeleteButton.disabled=false; noteDialog.showModal(); noteText.focus();
}
async function saveCellNote() {
 if(!activeNoteAddress)return;
 const key=noteAddressKey(activeNoteAddress), existing=cellNotes.get(key);
 noteSaveButton.disabled=true; noteError.textContent=tr("Saving…");
 try {
  const response=await fetch("/api/cell-notes",{method:"PUT",headers:{"Content-Type":"application/json",Accept:"application/json"},body:JSON.stringify({address:activeNoteAddress,text:noteText.value,expectedRevision:existing?.revision??null})});
  const result=await response.json().catch(()=>({}));
  if(response.status===409&&result.current) {
   cellNotes.set(key,result.current); noteText.value=result.current.text;
   noteMeta.textContent="Changed by "+result.current.updatedBy+" · "+new Date(result.current.updatedAtUtc).toLocaleString()+" · revision "+result.current.revision;
   noteError.textContent="Someone else saved this note first. The latest version is shown; review it and save again if needed."; return;
  }
  if(!response.ok)throw new Error(result.error||result.detail||"Save failed ("+response.status+").");
  cellNotes.set(key,result); noteDialog.close(); renderRows();
 } catch(error) { noteError.textContent=error.message||"Could not save the note."; }
 finally { noteSaveButton.disabled=false; }
}
noteSaveButton.addEventListener("click",saveCellNote);
async function deleteCellNote() {
 if(!activeNoteAddress)return;
 const key=noteAddressKey(activeNoteAddress), existing=cellNotes.get(key);
 if(!existing)return;
 if(!window.confirm("Opravdu chcete tuto poznámku smazat?"))return;
 noteDeleteButton.disabled=true; noteError.textContent=tr("Deleting…");
 try {
  const response=await fetch("/api/cell-notes",{method:"DELETE",headers:{"Content-Type":"application/json",Accept:"application/json"},body:JSON.stringify({address:activeNoteAddress,expectedRevision:existing.revision})});
  const result=await response.json().catch(()=>({}));
  if(response.status===409&&result.current) {
   cellNotes.set(key,result.current); noteText.value=result.current.text;
   noteMeta.textContent="Changed by "+result.current.updatedBy+" · "+new Date(result.current.updatedAtUtc).toLocaleString()+" · revision "+result.current.revision;
   noteError.textContent="Poznámka byla mezitím změněna. Zkontrolujte aktuální verzi a zkuste smazání znovu."; return;
  }
  if(!response.ok)throw new Error(result.error||"Delete failed ("+response.status+").");
  cellNotes.delete(key); noteDialog.close(); renderRows();
 } catch(error) { noteError.textContent=error.message||"Could not delete the note."; }
 finally { noteDeleteButton.disabled=false; }
}
noteDeleteButton.addEventListener("click",deleteCellNote);
noteCancelButton.addEventListener("click",()=>noteDialog.close());

function setStatus(message, isError = false) {
  statusBox.dataset.statusKey = message; statusBox.textContent = tr(message);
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
  return Number.isNaN(date.getTime()) ? String(value) : date.toLocaleDateString(currentLanguage==="cs"?"cs-CZ":"en-GB", options);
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
  try {
    const response = await fetch(`/api/reports/${workbookYear}/${workbookMonth}`, { headers: { Accept: "application/json" } });
    if (!response.ok) {
      let detail = `Request failed (${response.status}).`;
      try { const problem = await response.json(); detail = problem.detail || problem.title || problem.error || detail; } catch { }
      throw new Error(detail);
    }
    const data = await response.json();
    if (!Array.isArray(data)) throw new Error("The API returned an unexpected report format.");
    importedWorkbook = null;
    exportSourceButton.disabled = false;
    exportSheetButton.disabled = false;
    reportRows = data;
    await loadCellNotes(workbookYear, workbookMonth);
    selectedSheet = "day:" + dateForDay(1);
    await loadManualEntriesForMonth(workbookYear, workbookMonth);
    renderSheetTabs();
    updateSummary();
    renderRows();
    caption.textContent = `MES report for ${monthInput.value}`;
    setStatus(`Loaded ${reportRows.length.toLocaleString()} MES records. Production source is read-only.`);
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
async function importWorkbook() {
  const file = workbookFile.files[0];
  if (!file) { setStatus("Choose an Excel workbook first.", true); return; }
  if (file.size > 25 * 1024 * 1024) { setStatus("Maximum workbook size is 25 MB.", true); return; }
  importButton.disabled = true;
  setStatus(`Importing ${file.name}…`);
  try {
    const response = await fetch("/api/workbooks/import", {
      method: "POST",
      headers: { "Content-Type": "application/octet-stream", "X-File-Name": encodeURIComponent(file.name) },
      body: file
    });
    const result = await response.json();
    if (!response.ok) throw new Error(result.error || result.detail || "Workbook import failed.");
    const loaded = await fetch("/api/workbooks/imported");
    if (!loaded.ok) throw new Error("The imported workbook could not be loaded.");
    importedWorkbook = await loaded.json();
    exportSourceButton.disabled = false;
    exportSheetButton.disabled = false;
    reportRows = [];
    selectedSheet = importedWorkbook.sheets.length ? "workbook:" + importedWorkbook.sheets[0].name : null;
    updateSummary();
    renderSheetTabs();
    renderRows();
    const sheetSummary = result.sheets.map(sheet => `${sheet.name}: ${sheet.rowCount} rows`).join(" · ");
    caption.textContent = `${importedWorkbook.fileName} · imported locally`;
    setStatus(result.warning || `Imported ${result.sheetCount} worksheets into this running app. ${sheetSummary}`, Boolean(result.warning));
  } catch (error) {
    setStatus(error.message || "Workbook import failed.", true);
  } finally { importButton.disabled = !workbookFile.files.length; }
}
async function restoreImportedWorkbook() {
  try {
    const response = await fetch("/api/workbooks/imported");
    if (!response.ok) return;
    importedWorkbook = await response.json();
    exportSourceButton.disabled = false;
    exportSheetButton.disabled = false;
    if (!importedWorkbook?.sheets?.length) return;
    selectedSheet = "workbook:" + importedWorkbook.sheets[0].name;
    renderSheetTabs();
    renderRows();
    caption.textContent = `${importedWorkbook.fileName} · imported locally`;
    setStatus(`Restored local workbook with ${importedWorkbook.sheets.length} worksheets.`);
  } catch { /* The MES report remains usable if no local workbook was imported. */ }
}
function sheetDateLabel(value) {
  const [year, month, day] = value.split("-");
  return `${day}.${month}.${year}`;
}
function dateForDay(day) {
  return `${workbookYear}-${String(workbookMonth).padStart(2, "0")}-${String(day).padStart(2, "0")}`;
}
function renderSheetTabs() {
  sheetTabs.replaceChildren();
  if (importedWorkbook?.sheets?.length) {
    for (const sheet of importedWorkbook.sheets) {
      const match = /^(\d{2})\.(\d{2})\.(\d{4})$/.exec(sheet.name);
      const extra = match ? ([0, 6].includes(new Date(Number(match[3]), Number(match[2]) - 1, Number(match[1])).getDay()) ? "weekend" : "") : "special";
      addSheetTab(sheet.name, sheet.name, "workbook:" + sheet.name, extra);
    }
    return;
  }
  if (!workbookYear || !workbookMonth) {
    const empty = document.createElement("span"); empty.className = "muted";
    empty.textContent = "Import an Excel workbook or load MES data."; sheetTabs.append(empty); return;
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
  button.textContent = tr(text);
  button.title = label;
  button.setAttribute("aria-pressed", String(selectedSheet === key));
  button.addEventListener("click", () => { selectedSheet = key; renderSheetTabs(); renderRows(); if(key.startsWith("day:")) loadManualEntryForDate(key.slice(4)); });
  sheetTabs.append(button);
}
function updateSummary() {
  document.querySelector("#row-count").textContent = importedWorkbook ? "Excel import" : reportRows.length.toLocaleString();
  document.querySelector("#total-output").textContent = importedWorkbook ? "—" : formatNumber(sum(reportRows, "totalOutput"));
  document.querySelector("#total-rejected").textContent = importedWorkbook ? "—" : formatNumber(sum(reportRows, "totalRejected"));
  document.querySelector("#total-badmark").textContent = importedWorkbook ? "—" : formatNumber(sum(reportRows, "totalBadmark"));
}
function makeCell(value, className = "") {
  const td = document.createElement("td");
  const rawWorkplace = className.split(/\\s+/).includes("workplace");
  td.textContent = value === null || value === undefined || value === "" ? "" : rawWorkplace ? String(value) : tr(String(value));
  if (className) td.className = className;
  return td;
}
function renderManualEntrySheet(query) {
  const columns = ["Date", "Workplace", "Target OK pcs", "Shifts", "Produced OK pcs", "Scrap", "Badmark", "Updated by", "Updated at"];
  const header = document.createElement("tr");
  for (const label of columns) { const th = document.createElement("th"); th.textContent = label; header.append(th); }
  rowsHead.append(header);
  const entries = [...manualEntries.values()]
    .filter(entry => !query || String(entry.workplace).toLocaleLowerCase().includes(query) || String(entry.updatedBy).toLocaleLowerCase().includes(query))
    .sort((a,b) => String(a.reportDate).localeCompare(String(b.reportDate)));
  for (const entry of entries) {
    const row = document.createElement("tr");
    const values = [dateLabel(String(entry.reportDate).slice(0,10)), entry.workplace, entry.targetOkPieces, entry.shiftCount, entry.producedPieces, entry.rejects, entry.badmark, entry.updatedBy, new Date(entry.updatedAtUtc).toLocaleString()];
    values.forEach((value,index) => row.append(makeCell(value, index===1 ? "workplace" : index===0 ? "" : "numeric")));
    rowsBody.append(row);
  }
  if (!entries.length) renderPlaceholder("No manual entries have been saved for this month.");
  visibleCount.textContent = `${entries.length} ${tr("rows")}`;
  setHeading("Manual entry sheet", "Manual data entry");
}

function renderRows() {
  rowsHead.replaceChildren(); rowsBody.replaceChildren();
  document.querySelector("#day-notes-summary").hidden = !selectedSheet?.startsWith("day:");
  document.querySelector("#report-table").classList.toggle("imported-table", Boolean(importedWorkbook && selectedSheet?.startsWith("workbook:")));
  const query = workplaceSearch.value.trim().toLocaleLowerCase();
  exportSheetButton.disabled = !selectedSheet;
  if (!selectedSheet) { renderPlaceholder("Import an Excel workbook or load a month of MES data."); return; }

  if (selectedSheet.startsWith("workbook:")) {
    renderImportedSheet(selectedSheet.slice("workbook:".length), query);
    return;
  }
  if (selectedSheet === "manual") { renderManualEntrySheet(query); return; }
  if (selectedSheet === "targets") { renderTargetRows(query); return; }

  let columns;
  let displayRows;
  if (selectedSheet === "data") {
    columns = dataColumns;
    displayRows = reportRows.filter(row => isVisibleWorkplace(row.unitName) && (!query || String(row.unitName ?? "").toLocaleLowerCase().includes(query)));
    setHeading("Data", "Read-only rows returned by the approved MES procedure");
  } else if (selectedSheet === "monthly") {
    columns = monthlyColumns;
    displayRows = getMonthlyRows().filter(row => isVisibleWorkplace(row.workplace) && (!query || row.workplace.toLocaleLowerCase().includes(query)));
    setHeading("Měsíční", "Monthly production summary");
  } else {
    columns = dailyColumns;
    const date = selectedSheet.slice(4);
    displayRows = getDailyRows(date).filter(row => isVisibleWorkplace(row.workplace) && (!query || row.workplace.toLocaleLowerCase().includes(query)));
    setHeading(dateLabel(date, { day: "numeric", month: "long", year: "numeric" }), "Daily production sheet");
  }

  const workplaceOrder = new Map(visibleWorkplaceNames.map((name, index) => [name.toLocaleLowerCase(), index]));
  displayRows.sort((a, b) => (workplaceOrder.get(String(a.workplace ?? a.unitName ?? "").toLocaleLowerCase()) ?? 999) - (workplaceOrder.get(String(b.workplace ?? b.unitName ?? "").toLocaleLowerCase()) ?? 999));

  const header = document.createElement("tr");
  for (const [label, key] of columns) {
    const th = document.createElement("th"); th.textContent = label;
    if (key !== "workplace" && key !== "unitName" && key !== "planDate") th.className = "numeric";
    header.append(th);
  }
  rowsHead.append(header);
  if (!displayRows.length) renderPlaceholder(reportRows.length ? "No rows match the selected sheet or filter." : "No MES records for this date.");
  else for (const row of displayRows) {
    const tr = document.createElement("tr");
    if (selectedSheet.startsWith("day:")) {
      if (row.workplace === "100% Check") tr.classList.add("row-manual-mes");
      else if (row.noMesShift) tr.classList.add("row-no-mes");
      else if (row.workplace === "BG Press 1") tr.classList.add("row-fieldclient");
    }
    for (const [, key] of columns) {
      const value = row[key];
      const formatted = ["scrapPercent", "yield", "grossOee", "grossQ", "grossR", "grossA", "netA", "netOee"].includes(key)
        ? formatPercent(value)
        : ["target", "difference", "targetOee", "targetQ", "targetR", "targetA"].includes(key) ? (key === "target" ? formatNumber(value) : formatPercent(value))
        : ["shifts", "output", "scrap", "badmark", "shiftsTarget", "shiftsCount", "totalOutput", "totalRejected", "totalBadmark"].includes(key)
          ? formatNumber(value, key.toLowerCase().includes("shift") ? 1 : 0)
          : key === "planDate" ? dateLabel(dateKey(value)) : value;
      const cell = makeCell(formatted, ["workplace", "unitName"].includes(key) ? "workplace" : "numeric");
      if (selectedSheet.startsWith("day:")) {
        applyDailyConditionalFormatting(cell, key, row);
        if (key === "workplace" && row.part !== "Není naplánována směna v MES") cell.classList.add("cf-workplace-orange");
        if (key === "workplace" && row.manualEntry) {
          const edit=document.createElement("button"); edit.type="button"; edit.className="manual-entry-edit"; edit.textContent="Enter values"; edit.title="Edit manual production data";
          edit.addEventListener("click",event=>{event.stopPropagation();openManualEntry(selectedSheet.slice(4),manualEntries.get(manualEntryKey(selectedSheet.slice(4))));});
          cell.append(edit);
        }
      }
      if (noteFields[key] && (selectedSheet.startsWith("day:") || selectedSheet === "monthly")) {
        const address = selectedSheet.startsWith("day:")
          ? currentNoteAddress(selectedSheet.slice(4), row.workplace, noteFields[key])
          : { reportYear: workbookYear, reportMonth: workbookMonth, reportDate: null, workplaceKey: row.workplace, fieldKey: noteFields[key], scopeKey: "monthly" };
        addCellNoteControl(cell, address);
      }
      tr.append(cell);
    }
    rowsBody.append(tr);
  }
  if (selectedSheet.startsWith("day:") && displayRows.length) {
    const totalRow = document.createElement("tr");
    totalRow.className = "report-total-row";
    for (const [, key] of columns) {
      let value = "";
      if (key === "workplace") value = "Součet";
      else if (key === "target") value = formatNumber(sum(displayRows, "target"));
      else if (key === "output") value = formatNumber(sum(displayRows, "output"));
      totalRow.append(makeCell(value, ["workplace", "unitName"].includes(key) ? "workplace" : "numeric"));
    }
    rowsBody.append(totalRow);
  }
  visibleCount.textContent = currentLanguage==="cs" ? `${displayRows.length.toLocaleString()} řádků` : `${displayRows.length.toLocaleString()} rows`;
  renderDayNotesSummary();
}
function renderTargetRows(query) {
  setHeading("nové_targety", "Target reference values · stored separately from MES production data");
  const header = document.createElement("tr");
  for (const [label,key] of targetColumns) { const th=document.createElement("th"); th.textContent=tr(label); if(key!=="workplace") th.className="numeric"; header.append(th); }
  rowsHead.append(header);
  const filtered=targetRows.filter(row=>isVisibleWorkplace(row.workplace) && (!query || row.workplace.toLocaleLowerCase().includes(query)));
  for(const row of filtered){ const tr=document.createElement("tr"); for(const [,key] of targetColumns) tr.append(makeCell(key==="workplace"?row[key]:(row[key]==="x"?"x":formatPercent(row[key])),key==="workplace"?"workplace":"numeric")); rowsBody.append(tr); }
  visibleCount.textContent=currentLanguage==="cs"?`${filtered.length} cílových linek`:`${filtered.length} target lines`;
}
function excelPercentText(value) {
  if (value === null || value === undefined || value === "") return "";
  const n = typeof value === "number" ? value : Number(String(value).replace(",", "."));
  return Number.isFinite(n) ? `${(n * 100).toLocaleString(undefined, { maximumFractionDigits: 2 })}%` : String(value);
}
function renderImportedSheet(name, query) {
  const sheet = importedWorkbook.sheets.find(item => item.name === name);
  if (!sheet) { renderPlaceholder("Worksheet not found in imported workbook."); return; }
  const headerIndex = findHeaderRow(sheet.rows);
  const maxColumns = Math.max(1, ...sheet.rows.map(row => row.length));
  const headerValues = headerIndex >= 0 ? sheet.rows[headerIndex] : Array.from({ length: maxColumns }, (_, i) => columnName(i));
  setHeading(name, `${sheet.rows.length.toLocaleString()} rows · original Excel layout and cell formatting`);
  const header = document.createElement("tr");
  for (let column = 0; column < maxColumns; column++) {
    const th = document.createElement("th");
    th.textContent = String(headerValues[column] ?? "").trim() || columnName(column);
    applyCellStyle(th, sheet.styles?.[headerIndex]?.[column]);
    if (sheet.columnWidths?.[column]) th.style.minWidth = `${Math.max(48, Math.min(300, sheet.columnWidths[column] * 7))}px`;
    header.append(th);
  }
  rowsHead.append(header);
  const matchingRows = sheet.rows.map((cells, index) => ({ cells, index }))
    .filter(item => item.index !== headerIndex && (headerIndex < 0 || item.index > headerIndex))
    .filter(item => !query || item.cells.some(value => String(value ?? "").toLocaleLowerCase().includes(query)));
  const displayRows = matchingRows.slice(0, 1500);
  for (const item of displayRows) {
    const tr = document.createElement("tr");
    for (let column = 0; column < maxColumns; column++) {
      const rawValue = item.cells[column] ?? "";
      const percentColumns = [6, 8, 10, 11, 12, 13, 14, 15, 16, 17];
      const td = makeCell(percentColumns.includes(column + 1) ? excelPercentText(rawValue) : rawValue);
      applyCellStyle(td, sheet.styles?.[item.index]?.[column]);
      if (sheet.columnWidths?.[column]) td.style.minWidth = `${Math.max(48, Math.min(300, sheet.columnWidths[column] * 7))}px`;
      tr.append(td);
    }
    rowsBody.append(tr);
  }
  if (!displayRows.length) renderPlaceholder("No cells match the search.");
  visibleCount.textContent = `${displayRows.length.toLocaleString()} of ${matchingRows.length.toLocaleString()} matching rows`;
  exportSheetButton.disabled = displayRows.length === 0;
  if (matchingRows.length > 1500) setStatus(`Showing first 1,500 matching rows of ${matchingRows.length.toLocaleString()}. Use search to narrow the sheet.`);
}
function findHeaderRow(rows) {
  const maxScan = Math.min(rows.length, 12);
  for (let index = 0; index < maxScan; index++) {
    const values = rows[index].map(value => String(value ?? "").trim().toLocaleLowerCase());
    const joined = values.join("|");
    if (joined.includes("workplace") && (joined.includes("target") || joined.includes("mes"))) return index;
    if (joined.includes("plan_date") && joined.includes("unit_name")) return index;
    if (values.includes("index") && values.includes("datum") && values.includes("linka")) return index;
    if (values.includes("line") && joined.includes("target gross")) return index;
    if (values.includes("workplace") || values.includes("plan_date")) return index;
  }
  return -1;
}
function applyCellStyle(element, style) {
  if (!style) return;
  if (style.background && style.background !== "#FFFFFF") element.style.backgroundColor = style.background;
  if (style.foreground && style.foreground !== "#000000") element.style.color = style.foreground;
  if (style.bold) element.style.fontWeight = "700";
  if (style.italic) element.style.fontStyle = "italic";
  if (style.center) element.style.textAlign = "center";
  if (style.wrapText) element.style.whiteSpace = "normal";
}
function exportCurrentSheetCsv() {
  const table = document.querySelector("#report-table");
  const rows = [...table.querySelectorAll("tr")].map(row => [...row.cells].map(cell => cell.textContent ?? ""));
  if (!rows.length || !rows.some(row => row.length)) {
    setStatus("There is no visible sheet data to export.", true);
    return;
  }
  const csv = rows.map(row => row.map(value => `"${String(value).replaceAll('"', '""')}"`).join(";")).join("\r\n");
  const blob = new Blob(["\uFEFF", csv], { type: "text/csv;charset=utf-8" });
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement("a");
  anchor.href = url;
  const name = selectedSheet?.startsWith("workbook:")
    ? selectedSheet.slice("workbook:".length)
    : selectedSheet === "monthly" ? "Mesicni"
    : selectedSheet?.startsWith("day:") ? selectedSheet.slice(4) : selectedSheet || "DailyReport";
  anchor.download = `${name.replaceAll(/[\\\\/:*?"<>|]/g, "_")}.csv`;
  anchor.click();
  URL.revokeObjectURL(url);
  setStatus(`Exported visible rows from ${name} to CSV.`);
}
function columnName(index) {
  let name = "";
  for (let n = index + 1; n > 0; n = Math.floor((n - 1) / 26)) name = String.fromCharCode(65 + (n - 1) % 26) + name;
  return name;
}
function setHeading(heading, description) {
  document.querySelector("#report-heading").textContent = tr(heading);
  document.querySelector("#page-title").textContent = tr(heading);
  caption.textContent = tr(description);
}
function renderPlaceholder(message) {
  const tr = document.createElement("tr");
  const td = makeCell(message, "empty-state"); td.colSpan = 17;
  tr.append(td); rowsBody.append(tr);
  rowsHead.replaceChildren();
}
function applyDailyConditionalFormatting(cell, key, row) {
  if (row.noMesShift && !row.manualEntry) { cell.classList.add("cf-grey"); return; }
  const value = numberValue(row[key]);
  if (key === "difference" && value !== null) {
    if (value < 0.8) cell.classList.add("cf-red");
    else if (value < 1) cell.classList.add("cf-blue");
    else cell.classList.add("cf-green");
  } else if (key === "scrapPercent" && value !== null) {
    if (value > 0.025) cell.classList.add("cf-red");
    else if (value <= 0.015) cell.classList.add("cf-green");
    else cell.classList.add("cf-blue");
  } else if (key === "grossOee") {
    const target = numberValue(row.targetOee);
    if (value === null || target === null) return;
    if (value > target) cell.classList.add("cf-green");
    else if (value < target * 0.9) cell.classList.add("cf-red");
    else cell.classList.add("cf-blue");
  } else if ((key === "grossQ" || key === "grossR") && value !== null && value > 1) {
    cell.classList.add("cf-yellow");
  }
}
function getDailyRows(date) {
  const workplaces = [...new Set([...reportRows.map(row => String(row.unitName ?? "Unknown")), ...targetRows.map(row => row.workplace), ...visibleWorkplaceNames])].filter(isVisibleWorkplace);
  return workplaces.map(workplace => {
    const row = reportRows.find(item => dateKey(item.planDate) === date && String(item.unitName ?? "Unknown") === workplace);
    const targets = targetByWorkplace.get(workplace.toLocaleLowerCase()) ?? {};
    if (workplace === "100% Check") {
      const entry=manualEntries.get(manualEntryKey(date));
      const target=numberValue(entry?.targetOkPieces), output=numberValue(entry?.producedPieces), scrap=numberValue(entry?.rejects);
      return { workplace, target, shifts: entry?.shiftCount??null, part: "Ruční zápis dat", output,
        difference: target!==null&&target!==0&&output!==null?output/target:null, scrap,
        scrapPercent: output===null&&scrap===null?null:(scrap??0)/((scrap??0)+(output??0))||0,
        badmark: entry?.badmark??null, ...targets, grossOee:null, grossQ:null, grossR:null, grossA:null,
        noMesShift:true, manualEntry:true };
    }
    if (!row) return { workplace, target: null, shifts: null, part: "Není naplánována směna v MES", output: null, difference: null, scrap: null, scrapPercent: null, badmark: null, ...targets, grossOee: null, grossQ: null, grossR: null, grossA: null, noMesShift: true, manualEntry: false };
    const output=numberValue(row.totalOutput), scrap=numberValue(row.totalRejected), target=numberValue(row.shiftsTarget);
    return { workplace, target, shifts: row.shiftsCount, part: row.partmasters, output, difference: target !== null && target !== 0 && output !== null ? output / target : null, scrap,
      scrapPercent: output===null && scrap===null ? null : (scrap??0)/((scrap??0)+(output??0))||0,
      badmark: row.totalBadmark, ...targets, grossOee: row.grossOee, grossQ: row.q, grossR: row.r, grossA: row.grossA, noMesShift: false, manualEntry:false };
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
loadReport();
