/* ============================================================
   Grid Reconcile - Web Edition (v1.1.1 + date matching)
   Port of the C# WinForms application logic
   ============================================================ */

/* ---------- Models (mirror C# classes) ---------- */

class InstructionRow {
  constructor() {
    this.SheetName = "";
    this.RowNumber = 0;
    this.EmailDate = "";
    this.RefNo = "";                 // Facility / BSP No (or NARRATION for GL)
    this.CustomerOrGlNarration = ""; // Customer Name or GL Narration
    this.Amount = 0;
    this.PaymentMethod = "";
    this.BankRealizedDate = null;
    this.DepositedBank = "";
  }
}

class SummaryRow {
  constructor() {
    this.RowNumber = 0;
    this.BlockType = "";
    this.TxnNo = "";
    this.RefNo = "";
    this.AccName = "";
    this.AccAmount = 0;
    this.Narration = "";
    this.UserName = "";
  }
}

/* ReconcileResults columns: property names + display headers (as in C#)
   Default visible columns now include BankRealizedDate and EnteredNarration. */
const RESULT_COLUMNS = [
  { prop: "SheetName",             header: "Sheet Name",                 def: true  },
  { prop: "RowNumber",             header: "Row Number",                 def: true  },
  { prop: "EmailDate",             header: "Email Date",                 def: false },
  { prop: "RefNo",                 header: "Facility / BSP No",          def: true  },
  { prop: "CustomerOrGlNarration", header: "Customer Name",              def: true  },
  { prop: "Amount",                header: "Amount (RS)",                def: true  },
  { prop: "PaymentMethod",         header: "Payment Method",             def: false },
  { prop: "BankRealizedDate",      header: "Bank Realized Date",         def: true  },
  { prop: "DepositedBank",         header: "Deposited Bank",             def: true  },
  { prop: "SummeryRowNumber",      header: "Receipt Details Row Number", def: true  },
  { prop: "EnteredBlockType",      header: "Receipted Block Type",       def: false },
  { prop: "EnteredTxnNo",          header: "Receipt Number",             def: true  },
  { prop: "EnteredRefNo",          header: "Receipted BSP No",           def: true  },
  { prop: "EnteredAccName",        header: "Receipted Bank Name",        def: true  },
  { prop: "EnteredAccAmount",      header: "Receipted Amount",           def: true  },
  { prop: "EnteredNarration",      header: "Narration",                  def: true  },
  { prop: "EnteredUserName",       header: "Entered User Name",          def: false },
  { prop: "Error",                 header: "Reconcile Result",           def: true  },
];

function makeResult(instruction, summary, error) {
  return {
    SheetName: instruction ? instruction.SheetName : "",
    RowNumber: instruction ? instruction.RowNumber : 0,
    EmailDate: instruction ? instruction.EmailDate : "",
    RefNo: instruction ? instruction.RefNo : (summary ? summary.RefNo : ""),
    CustomerOrGlNarration: instruction ? instruction.CustomerOrGlNarration : "",
    Amount: instruction ? instruction.Amount : 0,
    PaymentMethod: instruction ? instruction.PaymentMethod : "",
    BankRealizedDate: instruction ? instruction.BankRealizedDate : null,
    DepositedBank: instruction ? instruction.DepositedBank : "",
    SummeryRowNumber: summary ? summary.RowNumber : 0,
    EnteredBlockType: summary ? summary.BlockType : "",
    EnteredTxnNo: summary ? summary.TxnNo : "",
    EnteredRefNo: summary ? summary.RefNo : "",
    EnteredAccName: summary ? summary.AccName : "",
    EnteredAccAmount: summary ? summary.AccAmount : 0,
    EnteredNarration: summary ? summary.Narration : "",
    EnteredUserName: summary ? summary.UserName : "",
    Error: error || ""
  };
}

/* ---------- Helpers ---------- */

function parseDecimal(s) {
  if (s === null || s === undefined) return 0;
  if (typeof s === "number") return s;
  s = String(s).replace(/,/g, "").trim();
  if (!s) return 0;
  const v = parseFloat(s);
  return isNaN(v) ? 0 : v;
}

function parseDate(s) {
  if (s === null || s === undefined) return null;
  if (s instanceof Date) return s;
  s = String(s).trim();
  if (!s) return null;

  // dd/MM/yyyy (instruction files use this format)
  let m = s.match(/^(\d{1,2})\/(\d{1,2})\/(\d{4})$/);
  if (m) {
    const d = new Date(+m[3], +m[2] - 1, +m[1]);
    return isNaN(d.getTime()) ? null : d;
  }
  // yyyy-MM-dd
  m = s.match(/^(\d{4})-(\d{1,2})-(\d{1,2})$/);
  if (m) {
    const d = new Date(+m[1], +m[2] - 1, +m[3]);
    return isNaN(d.getTime()) ? null : d;
  }
  const d = new Date(s);
  return isNaN(d.getTime()) ? null : d;
}

function formatDate(d) {
  if (!d) return "";
  if (!(d instanceof Date)) return String(d);
  if (isNaN(d.getTime())) return "";
  const yyyy = d.getFullYear();
  const mm = String(d.getMonth() + 1).padStart(2, "0");
  const dd = String(d.getDate()).padStart(2, "0");
  return `${yyyy}-${mm}-${dd}`;
}

function cellText(ws, r, c) {
  const cell = ws[XLSX.utils.encode_cell({ r, c })];
  if (!cell) return "";
  // Prefer formatted text; for dates use the raw date value
  if (cell.t === "d" || (cell.t === "n" && cell.z && XLSX.SSF.is_date(cell.z))) {
    const d = XLSX.SSF.parse_date_code(cell.v);
    if (d) return `${String(d.d).padStart(2,"0")}/${String(d.m).padStart(2,"0")}/${d.y}`;
  }
  return (cell.w !== undefined ? cell.w : cell.v !== undefined ? String(cell.v) : "").toString().trim();
}

function areBanksMatch(instructionBank, summaryBank) {
  if (!instructionBank || !summaryBank) return false;
  if (!instructionBank.trim() || !summaryBank.trim()) return false;
  const a = instructionBank.replace(/\s+/g, "").toLowerCase();
  const b = summaryBank.replace(/\s+/g, "").toLowerCase();
  return a === b;
}

/* Mirrors C# areDatesMatch:
   Extracts a yyyy.MM.dd token from the narration and compares it to
   the instruction's BankRealizedDate (date-only comparison). */
const NARRATION_DATE_REGEX = /\b(\d{4}\.\d{2}\.\d{2})\b/;

function areDatesMatch(bankRealizedDate, narration) {
  if (!bankRealizedDate || !narration) return false;
  if (!(bankRealizedDate instanceof Date)) return false;
  if (isNaN(bankRealizedDate.getTime())) return false;

  const m = NARRATION_DATE_REGEX.exec(narration);
  if (!m) return false;

  const parts = m[1].split(".");
  const y = +parts[0], mo = +parts[1], d = +parts[2];
  if (!y || !mo || !d) return false;
  const narrationDate = new Date(y, mo - 1, d);
  if (isNaN(narrationDate.getTime())) return false;

  return (
    bankRealizedDate.getFullYear() === narrationDate.getFullYear() &&
    bankRealizedDate.getMonth() === narrationDate.getMonth() &&
    bankRealizedDate.getDate() === narrationDate.getDate()
  );
}

/* ---------- Readers ---------- */

async function readWorkbook(file) {
  const data = await file.arrayBuffer();
  return XLSX.read(data, { type: "array", cellDates: false, cellNF: true });
}

async function readInstructions(file) {
  const wb = await readWorkbook(file);
  const rows = [];

  for (const sheetName of wb.SheetNames) {
    const upper = sheetName.trim().toUpperCase();
    if (upper === "MASTER" || upper === "GL") continue; // skip unwanted sheets

    const ws = wb.Sheets[sheetName];
    if (!ws || !ws["!ref"]) continue; // empty sheet

    const range = XLSX.utils.decode_range(ws["!ref"]);
    const lastRow = range.e.r;

    // File-format sanity check (mirrors C#)
    const checkFile = cellText(ws, 0, 0);
    if (checkFile.toLowerCase() === "blocktype") {
      throw new Error(
        `File '${file.name}' appears to be a Receipts Details file, not an Instruction file. Please select the correct file`
      );
    }

    if (lastRow < 1) continue; // header only / empty

    for (let r = 0; r <= lastRow; r++) {
      const c1 = cellText(ws, r, 0);
      const c2 = cellText(ws, r, 1);
      const c3 = cellText(ws, r, 2);
      const c4 = cellText(ws, r, 3);
      const c5 = cellText(ws, r, 4);
      const c6 = cellText(ws, r, 5);
      const c7 = cellText(ws, r, 6);

      if (c1.toLowerCase() === "email date") continue; // skip header rows
      if (!c1 && !c2 && !c3 && !c4) continue;        // skip blank rows

      const row = new InstructionRow();
      row.SheetName = sheetName;
      row.RowNumber = r + 1;
      row.EmailDate = c1;
      row.RefNo = c2;
      row.CustomerOrGlNarration = c3;
      row.Amount = parseDecimal(c4);
      row.PaymentMethod = c5;
      row.BankRealizedDate = parseDate(c6);
      row.DepositedBank = c7;
      rows.push(row);
    }
  }
  return rows;
}

async function readSummary(file) {
  const wb = await readWorkbook(file);
  const rows = [];

  for (const sheetName of wb.SheetNames) {
    const ws = wb.Sheets[sheetName];
    if (!ws || !ws["!ref"]) continue;

    const range = XLSX.utils.decode_range(ws["!ref"]);
    const lastRow = range.e.r;

    const checkFile = cellText(ws, 0, 0);
    if (checkFile.toLowerCase() === "email date") {
      throw new Error(
        `File '${file.name}' appears to be an Instruction file, not a Receipts Details file. Please select the correct file`
      );
    }

    if (lastRow < 1) continue;

    for (let r = 1; r <= lastRow; r++) { // start at row 2 (index 1)
      const c1 = cellText(ws, r, 0);
      const c2 = cellText(ws, r, 1);
      const c3 = cellText(ws, r, 2);
      const c4 = cellText(ws, r, 3);
      const c5 = cellText(ws, r, 4);
      const c6 = cellText(ws, r, 5);
      const c7 = cellText(ws, r, 6);

      if (!c1 && !c2 && !c3 && !c4) continue; // skip blank rows

      const row = new SummaryRow();
      row.RowNumber = r + 1;
      row.BlockType = c1;
      row.TxnNo = c2;
      row.RefNo = c3;
      row.AccName = c4;
      row.AccAmount = parseDecimal(c5);
      row.Narration = c6;
      row.UserName = c7;
      rows.push(row);
    }
  }
  return rows;
}

/* ---------- Reconciliation engine (port of butStart_Click) ---------- */

function groupByRefNo(rows) {
  const map = new Map();
  for (const row of rows) {
    const key = (row.RefNo || "").trim();
    if (!key) continue;
    if (!map.has(key)) map.set(key, []);
    map.get(key).push(row);
  }
  return map;
}

function reconcile(instructionRows, summaryRows) {
  const results = [];
  const summaryByRefno = groupByRefNo(summaryRows);
  const instructionByRefno = groupByRefNo(instructionRows);

  for (const [refNo, instList] of instructionByRefno) {
    if (!instList || instList.length === 0) continue;

    const sums = summaryByRefno.has(refNo)
      ? [...summaryByRefno.get(refNo)]
      : [];
    const insts = [...instList];

    if (insts.length > 1) {
      /* ---- Multiple instructions for the same RefNo ---- */
      if (sums.length === 0) {
        for (const ins of insts) {
          results.push(makeResult(ins, null, "Receipt not found"));
        }
        continue;
      }

      // Exact matches first — now requires Amount + Bank + Date
      let i = 0;
      while (i < insts.length) {
        const ins = insts[i];
        const sIdx = sums.findIndex(s =>
          ins.Amount === s.AccAmount &&
          areBanksMatch(ins.DepositedBank, s.AccName) &&
          areDatesMatch(ins.BankRealizedDate, s.Narration)
        );
        if (sIdx < 0) { i++; continue; }
        results.push(makeResult(ins, sums[sIdx], ""));
        sums.splice(sIdx, 1);
        insts.splice(i, 1);
      }

      if (insts.length === sums.length) {
        for (let x = 0; x < insts.length; x++) {
          results.push(makeResult(insts[x], sums[x], "Invalid receipting"));
        }
      } else if (insts.length > sums.length) {
        if (sums.length === 0) {
          for (const ins of insts) results.push(makeResult(ins, null, "Receipt not found"));
        } else {
          for (let x = 0; x < insts.length; x++) {
            if (x < sums.length) results.push(makeResult(insts[x], sums[x], "Invalid receipting"));
            else results.push(makeResult(insts[x], null, "Receipt not found"));
          }
        }
      } else { // insts.length < sums.length
        if (insts.length === 0) {
          for (const s of sums) results.push(makeResult(null, s, "Duplicate receipt"));
        } else {
          for (let x = 0; x < sums.length; x++) {
            if (x < insts.length) results.push(makeResult(insts[x], sums[x], "Invalid receipting"));
            else results.push(makeResult(null, sums[x], "Duplicate receipt"));
          }
        }
      }
    } else {
      /* ---- Single instruction for this RefNo ---- */
      const ins = insts[0];
      if (sums.length === 0) {
        results.push(makeResult(ins, null, "Receipt not found"));
        continue;
      }
      if (sums.length === 1) {
        const s = sums[0];
        let err = "";
        const amountOk = ins.Amount === s.AccAmount;
        const bankOk = areBanksMatch(ins.DepositedBank, s.AccName);

        if (!amountOk && !bankOk) err = "Amount and Bank are wrong";
        else if (!amountOk && bankOk) err = "Amount is wrong";
        else if (amountOk && !bankOk) err = "Bank is wrong";

        if (!areDatesMatch(ins.BankRealizedDate, s.Narration)) {
          err = err === "" ? "Date is wrong" : err + " and Date is wrong";
        }

        results.push(makeResult(ins, s, err));
        continue;
      }
      // sums.length > 1
      for (const s of sums) {
        let err = "Duplicated - ";
        const amountOk = ins.Amount === s.AccAmount;
        const bankOk = areBanksMatch(ins.DepositedBank, s.AccName);

        if (!amountOk && !bankOk) err += "Amount and Bank are wrong";
        else if (!amountOk && bankOk) err += "Amount is wrong";
        else if (amountOk && !bankOk) err += "Bank is wrong";

        if (!areDatesMatch(ins.BankRealizedDate, s.Narration)) {
          err += (err === "Duplicated - ") ? "Date is wrong" : " and Date is wrong";
        }

        results.push(makeResult(ins, s, err));
      }
    }
  }

  return results;
}

/* ---------- Application state ---------- */

const state = {
  instructionRows: [],
  summaryRows: [],
  instructionFile: null,
  summaryFile: null,
  instructionFileName: "",
  summaryFileName: "",
  results: [],          // full result set
  filteredResults: [],  // currently displayed
  filterOnlyErrors: false,
  visibleColumns: new Set(RESULT_COLUMNS.filter(c => c.def).map(c => c.prop)),
  contextRowIndex: -1,
};

/* ---------- DOM refs ---------- */

const $ = id => document.getElementById(id);

const uploadScreen = $("uploadScreen");
const resultsScreen = $("resultsScreen");
const btnOpenInst = $("btnOpenInst");
const btnOpenData = $("btnOpenData");
const btnStart = $("btnStart");
const fileInst = $("fileInst");
const fileData = $("fileData");
const labInst = $("labInst");
const labData = $("labData");

const resultsTable = $("resultsTable");
const labStatus = $("labStatus");
const contextMenu = $("contextMenu");

/* ---------- UI: file upload ---------- */

function setLabel(el, text, state) {
  // state: "loaded" | "loading" | ""
  el.textContent = text;
  el.classList.remove("loaded", "loading");
  if (state) el.classList.add(state);
}

function shortFileName(name) {
  if (name.length > 45) {
    return name.substring(0, 45) + "..." + name.substring(name.length - 5);
  }
  return name;
}

btnOpenInst.addEventListener("click", () => fileInst.click());
btnOpenData.addEventListener("click", () => fileData.click());

fileInst.addEventListener("change", async e => {
  const file = e.target.files[0];
  if (!file) return;
  setLabel(labInst, shortFileName(file.name), "loading");
  state.instructionRows = [];
  state.instructionFileName = "";
  try {
    state.instructionRows = await readInstructions(file);
    state.instructionFileName = file.name;
    state.instructionFile = file;
    setLabel(labInst, shortFileName(file.name), "loaded");
  } catch (err) {
    setLabel(labInst, shortFileName(file.name), "");
    alert(err.message || String(err));
  }
});

fileData.addEventListener("change", async e => {
  const file = e.target.files[0];
  if (!file) return;
  setLabel(labData, shortFileName(file.name), "loading");
  state.summaryRows = [];
  state.summaryFileName = "";
  try {
    state.summaryRows = await readSummary(file);
    state.summaryFileName = file.name;
    state.summaryFile = file;
    setLabel(labData, shortFileName(file.name), "loaded");
  } catch (err) {
    setLabel(labData, shortFileName(file.name), "");
    alert(err.message || String(err));
  }
});

/* ---------- UI: start reconciliation ---------- */

btnStart.addEventListener("click", () => {
  if (!state.instructionRows || state.instructionRows.length === 0) {
    alert("Upload receipt instructions excel file first / No receipt instructions found");
    return;
  }
  if (!state.summaryRows || state.summaryRows.length === 0) {
    alert("Upload receipt details excel file first / No receipt details found");
    return;
  }

  state.results = reconcile(state.instructionRows, state.summaryRows);
  if (state.results.length === 0) {
    alert("No reconciliation results were produced.");
    return;
  }

  state.filterOnlyErrors = false;
  state.filteredResults = state.results;
  state.visibleColumns = new Set(RESULT_COLUMNS.filter(c => c.def).map(c => c.prop));

  uploadScreen.classList.add("hidden");
  resultsScreen.classList.remove("hidden");

  renderTable();
  updateStatus();
  updateToolbarButtons();
});

/* ---------- UI: table rendering ---------- */

function renderTable() {
  const thead = resultsTable.querySelector("thead");
  const tbody = resultsTable.querySelector("tbody");
  thead.innerHTML = "";
  tbody.innerHTML = "";

  const visibleCols = RESULT_COLUMNS.filter(c => state.visibleColumns.has(c.prop));

  // Header
  const tr = document.createElement("tr");
  for (const col of visibleCols) {
    const th = document.createElement("th");
    th.textContent = col.header;
    tr.appendChild(th);
  }
  thead.appendChild(tr);

  // Body
  for (const row of state.filteredResults) {
    const tr = document.createElement("tr");
    if (row.Error && row.Error.trim() !== "") tr.classList.add("row-error");

    for (const col of visibleCols) {
      const td = document.createElement("td");
      let val = row[col.prop];

      if (col.prop === "BankRealizedDate") {
        val = formatDate(val);
        td.classList.add("center");
      } else if (col.prop === "Amount" || col.prop === "EnteredAccAmount") {
        val = (typeof val === "number") ? val.toFixed(2) : val;
        td.classList.add("num");
      } else if (col.prop === "RowNumber" || col.prop === "SummeryRowNumber") {
        td.classList.add("center");
      } else if (col.prop === "Error") {
        td.classList.add("error-cell");
      }

      td.textContent = (val === null || val === undefined) ? "" : String(val);
      tr.appendChild(td);
    }
    tbody.appendChild(tr);
  }
}

function updateStatus() {
  labStatus.textContent = `${state.filteredResults.length} records found`;
}

function updateToolbarButtons() {
  $("btnShowDefault").classList.toggle("active", isDefaultColumnSet());
  $("btnShowAll").classList.toggle("active", !isDefaultColumnSet());

  $("btnNoFilter").classList.toggle("active", !state.filterOnlyErrors);
  $("btnFilterErrors").classList.toggle("active", state.filterOnlyErrors);
}

function isDefaultColumnSet() {
  const def = RESULT_COLUMNS.filter(c => c.def).map(c => c.prop);
  if (def.length !== state.visibleColumns.size) return false;
  return def.every(p => state.visibleColumns.has(p));
}

/* ---------- UI: column visibility ---------- */

$("btnShowAll").addEventListener("click", () => {
  state.visibleColumns = new Set(RESULT_COLUMNS.map(c => c.prop));
  renderTable();
  updateToolbarButtons();
});

$("btnShowDefault").addEventListener("click", () => {
  state.visibleColumns = new Set(RESULT_COLUMNS.filter(c => c.def).map(c => c.prop));
  renderTable();
  updateToolbarButtons();
});

/* ---------- UI: filtering ---------- */

function applyErrorFilter(onlyErrors) {
  state.filterOnlyErrors = onlyErrors;
  state.filteredResults = onlyErrors
    ? state.results.filter(r => r.Error && r.Error.trim() !== "")
    : state.results;
  renderTable();
  updateStatus();
  updateToolbarButtons();
}

$("btnNoFilter").addEventListener("click", () => applyErrorFilter(false));
$("btnFilterErrors").addEventListener("click", () => applyErrorFilter(true));

/* ---------- UI: new / reset ---------- */

$("btnNew").addEventListener("click", () => {
  state.instructionRows = [];
  state.summaryRows = [];
  state.results = [];
  state.filteredResults = [];
  state.instructionFile = null;
  state.summaryFile = null;
  state.instructionFileName = "";
  state.summaryFileName = "";
  state.filterOnlyErrors = false;
  state.visibleColumns = new Set(RESULT_COLUMNS.filter(c => c.def).map(c => c.prop));

  setLabel(labInst, "\u00A0", "");
  setLabel(labData, "\u00A0", "");
  labStatus.textContent = "";
  fileInst.value = "";
  fileData.value = "";

  resultsScreen.classList.add("hidden");
  uploadScreen.classList.remove("hidden");
});

/* ---------- UI: open source files in new tab ---------- */

$("btnOpenInstructions").addEventListener("click", () => {
  if (!state.instructionFile) {
    alert("No instruction file loaded.");
    return;
  }
  const url = URL.createObjectURL(state.instructionFile);
  window.open(url, "_blank");
  setTimeout(() => URL.revokeObjectURL(url), 60000);
});

$("btnOpenReceiptDetails").addEventListener("click", () => {
  if (!state.summaryFile) {
    alert("No receipt-details file loaded.");
    return;
  }
  const url = URL.createObjectURL(state.summaryFile);
  window.open(url, "_blank");
  setTimeout(() => URL.revokeObjectURL(url), 60000);
});

/* ---------- UI: about ---------- */

$("btnAbout").addEventListener("click", () => $("aboutDialog").classList.remove("hidden"));
$("btnCloseAbout").addEventListener("click", () => $("aboutDialog").classList.add("hidden"));

/* ---------- Context menu (right-click on grid) ---------- */

const CONTEXT_ITEMS = [
  { key: "RefNo",                label: "Copy BSP Code" },
  { key: "CustomerOrGlNarration",label: "Copy Customer Name" },
  { key: "Amount",               label: "Copy Amount" },
  { key: "DepositedBank",        label: "Copy Bank Name" },
  { sep: true },
  { key: "EnteredTxnNo",         label: "Copy Receipt Number" },
  { key: "EnteredRefNo",         label: "Copy Entered BSP Code" },
  { key: "EnteredAccAmount",     label: "Copy Entered Amount" },
  { key: "EnteredAccName",       label: "Copy Entered Bank" },
];

resultsTable.addEventListener("contextmenu", e => {
  const tr = e.target.closest("tbody tr");
  if (!tr) return;
  e.preventDefault();

  const tbody = resultsTable.querySelector("tbody");
  const rowIndex = Array.from(tbody.children).indexOf(tr);
  if (rowIndex < 0) return;
  state.contextRowIndex = rowIndex;

  contextMenu.innerHTML = "";
  const rowData = state.filteredResults[rowIndex];

  for (const item of CONTEXT_ITEMS) {
    if (item.sep) {
      const sep = document.createElement("div");
      sep.className = "cm-sep";
      contextMenu.appendChild(sep);
      continue;
    }
    const div = document.createElement("div");
    div.className = "cm-item";
    div.textContent = item.label;
    div.addEventListener("click", () => {
      copyValue(rowData[item.key]);
      hideContextMenu();
    });
    contextMenu.appendChild(div);
  }

  contextMenu.style.left = e.pageX + "px";
  contextMenu.style.top = e.pageY + "px";
  contextMenu.classList.remove("hidden");
});

function hideContextMenu() {
  contextMenu.classList.add("hidden");
  state.contextRowIndex = -1;
}

document.addEventListener("click", e => {
  if (!contextMenu.contains(e.target)) hideContextMenu();
});
document.addEventListener("keydown", e => {
  if (e.key === "Escape") hideContextMenu();
});

async function copyValue(val) {
  if (val === null || val === undefined) return;
  let text = String(val);
  if (val instanceof Date) text = formatDate(val);
  if (text === "") return;
  try {
    await navigator.clipboard.writeText(text);
  } catch {
    // Fallback for older browsers / insecure contexts
    const ta = document.createElement("textarea");
    ta.value = text;
    ta.style.position = "fixed";
    ta.style.opacity = "0";
    document.body.appendChild(ta);
    ta.select();
    try { document.execCommand("copy"); } catch {}
    document.body.removeChild(ta);
  }
}

/* ---------- UI: export to Excel (mirrors butExport_Click) ---------- */

$("btnExport").addEventListener("click", () => {
  try {
    const visibleCols = RESULT_COLUMNS.filter(c => state.visibleColumns.has(c.prop));

    // Build AOA (array of arrays)
    const aoa = [];
    aoa.push(visibleCols.map(c => c.header)); // Header

    for (const row of state.filteredResults) {
      const line = [];
      for (const col of visibleCols) {
        let v = row[col.prop];
        if (col.prop === "BankRealizedDate") v = formatDate(v);
        if (v === null || v === undefined) v = "";
        line.push(v);
      }
      aoa.push(line);
    }

    const ws = XLSX.utils.aoa_to_sheet(aoa);

    // Column widths (approximate auto-fit with min/max 10..50)
    const colWidths = visibleCols.map(col => {
      let maxLen = col.header.length;
      for (const row of state.filteredResults) {
        let v = row[col.prop];
        if (col.prop === "BankRealizedDate") v = formatDate(v);
        if (v === null || v === undefined) v = "";
        const len = String(v).length;
        if (len > maxLen) maxLen = len;
      }
      return { wch: Math.min(Math.max(maxLen + 2, 10), 50) };
    });
    ws["!cols"] = colWidths;

    // Freeze header row + first column (equivalent to EPPlus FreezePanes(2, 1))
    ws["!freeze"] = { xSplit: 1, ySplit: 1 };

    // Auto-filter over header row
    const lastCol = XLSX.utils.encode_col(visibleCols.length - 1);
    const lastRow = state.filteredResults.length + 1;
    ws["!autofilter"] = { ref: `A1:${lastCol}${lastRow}` };

    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Results");

    const filename = "ReconcileResults.xlsx";
    XLSX.writeFile(wb, filename);

    setTimeout(() => {
      const open = confirm(
        `Successfully Exported as "${filename}".\n\n` +
        `The file has been downloaded to your browser's Downloads folder.\n` +
        `Would you like to open it now?`
      );
      if (open) {
        const out = XLSX.write(wb, { bookType: "xlsx", type: "array" });
        const blob = new Blob([out], {
          type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        });
        const url = URL.createObjectURL(blob);
        window.open(url, "_blank");
        setTimeout(() => URL.revokeObjectURL(url), 60000);
      }
    }, 300);

  } catch (err) {
    alert("Export failed: " + (err.message || String(err)));
  }
});

/* ---------- Initial state ---------- */

setLabel(labInst, "\u00A0", "");
setLabel(labData, "\u00A0", "");