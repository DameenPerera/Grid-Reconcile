using Grid_Reconcile.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Grid_Reconcile
{
    public partial class MainForm : Form
    {
        List<InstructionRow> instructionRows = new List<InstructionRow>();
        List<SummaryRow> summaryRows = new List<SummaryRow>();

        List<ReconcileResults> reconcileResults = new List<ReconcileResults>();
        public MainForm()
        {
            InitializeComponent();
            menuDGV.IsThemeDark = false;
            menuDGV.MenuItemTextColor = Color.Black;
            menuDGV.PrimaryColor = Color.DodgerBlue;
        }

        string instructionFilePath = string.Empty;

        private void butOpenInst_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "Excel Files (*.xlsx;*.xlsm)|*.xlsx;*.xlsm;|Excel Macro-Enabled Workbook (*.xlsm)|*.xlsm;|Excel Workbook (*.xlsx)|*.xlsx;";
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    setLabel(labInst, openDialog.SafeFileName, false);
                    instructionRows.Clear();
                    instructionFilePath = string.Empty;

                    try
                    {
                        instructionRows = Services.InstructionReader.ReadInstructions(openDialog.FileName);
                        instructionFilePath = openDialog.FileName;
                    }
                    catch (FileFormatException ex)
                    {
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        setLabel(labInst, openDialog.SafeFileName, false);
                        return;
                    }
                    catch (FileNotFoundException ex)
                    {
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        setLabel(labInst, openDialog.SafeFileName, false);
                        return;
                    }
                    catch (Exception ex)
                    {
                        instructionRows.Clear();
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        setLabel(labInst, openDialog.SafeFileName, false);
                        return;
                    }

                    setLabel(labInst, openDialog.SafeFileName, true);
                }
            }
        }

        string summaryFilePath = string.Empty;

        private void butOpenData_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "Excel Files (*.xlsx;*.xlsm)|*.xlsx;*.xlsm;|Excel Workbook (*.xlsx)|*.xlsx;|Excel Macro-Enabled Workbook (*.xlsm)|*.xlsm;";
                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    setLabel(labData, openDialog.SafeFileName, false);
                    summaryRows.Clear();
                    summaryFilePath = string.Empty;

                    try
                    {
                        summaryRows = Services.SummaryReader.ReadSummary(openDialog.FileName);
                        summaryFilePath = openDialog.FileName;
                    }
                    catch (FileFormatException ex)
                    {
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        setLabel(labData, openDialog.SafeFileName, false);
                        return;
                    }
                    catch (FileNotFoundException ex)
                    {
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        setLabel(labData, openDialog.SafeFileName, false);
                        return;
                    }
                    catch (Exception ex)
                    {
                        summaryRows.Clear();
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        setLabel(labData, openDialog.SafeFileName, false);
                        return;
                    }

                    setLabel(labData, openDialog.SafeFileName, true);
                }
            }
        }

        private void setLabel(Label label, string text, bool loadingDone)
        {
            if (loadingDone)
            {
                label.ForeColor = Color.LightSeaGreen;
                label.Text = setFileNameLength(text);
            }
            else
            {
                label.ForeColor = Color.DarkOrange;
                label.Text = setFileNameLength(text);
            }
        }

        private string setFileNameLength(string fileName)
        {
            if (fileName.Length > 45)
            {
                return fileName.Substring(0, 45) + "..." + fileName.Substring(fileName.Length - 5);
            }
            else
            {
                return fileName;
            }
        }

        private void butStart_Click(object sender, EventArgs e)
        {
            if (instructionRows == null)
            {
                MessageBox.Show("Upload receipt instructions excel file first", "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (summaryRows == null)
            {
                MessageBox.Show("Upload receipt details excel file first", "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (instructionRows.Count == 0)
            {
                MessageBox.Show("No receipt instructions found", "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (summaryRows.Count == 0)
            {
                MessageBox.Show("No receipt details found", "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            panResults.Visible = true;
            reconcileResults.Clear();
            _results.RaiseListChangedEvents = false;
            _results.Clear();

            var summaryByRefno = new Dictionary<string, List<SummaryRow>>(StringComparer.OrdinalIgnoreCase);

            foreach (var summary in summaryRows)
            {
                string key = summary.RefNo.Trim();
                if (string.IsNullOrEmpty(key)) continue;

                if (!summaryByRefno.TryGetValue(key, out var list))
                {
                    list = new List<SummaryRow>();
                    summaryByRefno[key] = list;
                }
                list.Add(summary);
            }

            var instructionByRefno = new Dictionary<string, List<InstructionRow>>(StringComparer.OrdinalIgnoreCase);

            foreach (var insturction in instructionRows)
            {
                string key = insturction.RefNo.Trim();
                if (string.IsNullOrEmpty(key)) continue;

                if (!instructionByRefno.TryGetValue(key, out var list))
                {
                    list = new List<InstructionRow>();
                    instructionByRefno[key] = list;
                }
                list.Add(insturction);
            }

            foreach (var instuctionWithKey in instructionByRefno)
            {
                List<InstructionRow> instutionOneByOne = new List<InstructionRow>();
                instutionOneByOne = instuctionWithKey.Value;

                if (instutionOneByOne == null || instutionOneByOne.Count == 0)
                    continue;

                if (instutionOneByOne.Count > 1)
                {
                    List<InstructionRow> instrutionWithSameRefNo = new List<InstructionRow>();
                    instrutionWithSameRefNo.AddRange(instutionOneByOne);
                    List<SummaryRow> summaryWithSameRefNo = summaryByRefno.TryGetValue(instuctionWithKey.Key, out var summariesForRefNo)
                        ? new List<SummaryRow>(summariesForRefNo)
                        : new List<SummaryRow>();
                    if (summaryWithSameRefNo.Count == 0)
                    {
                        foreach (var instruction in instrutionWithSameRefNo)
                        {
                            ReconcileResults result = new ReconcileResults
                            {
                                SheetName = instruction.SheetName,
                                RowNumber = instruction.RowNumber,
                                EmailDate = instruction.EmailDate,
                                RefNo = instruction.RefNo,
                                CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                Amount = instruction.Amount,
                                PaymentMethod = instruction.PaymentMethod,
                                BankRealizedDate = instruction.BankRealizedDate,
                                DepositedBank = instruction.DepositedBank,
                                SummeryRowNumber = 0,
                                EnteredBlockType = "",
                                EnteredTxnNo = "",
                                EnteredRefNo = "",
                                EnteredAccName = "",
                                EnteredAccAmount = 0,
                                EnteredNarration = "",
                                EnteredUserName = "",
                                Error = "Receipt not found"
                            };
                            reconcileResults?.Add(result);
                        }
                    }
                    else
                    {
                        int instructionIndex = 0;
                        while (instructionIndex < instrutionWithSameRefNo.Count)
                        {
                            InstructionRow instruction = instrutionWithSameRefNo[instructionIndex];
                            int summaryIndex = summaryWithSameRefNo.FindIndex(summary =>
                                instruction.Amount == summary.AccAmount &&
                                areBanksMatch(instruction.DepositedBank, summary.AccName) && areDatesMatch(instruction.BankRealizedDate, summary.Narration));

                            if (summaryIndex < 0)
                            {
                                instructionIndex++;
                                continue;
                            }

                            SummaryRow summary = summaryWithSameRefNo[summaryIndex];
                            ReconcileResults result = new ReconcileResults
                            {
                                SheetName = instruction.SheetName,
                                RowNumber = instruction.RowNumber,
                                EmailDate = instruction.EmailDate,
                                RefNo = instruction.RefNo,
                                CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                Amount = instruction.Amount,
                                PaymentMethod = instruction.PaymentMethod,
                                BankRealizedDate = instruction.BankRealizedDate,
                                DepositedBank = instruction.DepositedBank,
                                SummeryRowNumber = summary.RowNumber,
                                EnteredBlockType = summary.BlockType,
                                EnteredTxnNo = summary.TxnNo,
                                EnteredRefNo = summary.RefNo,
                                EnteredAccName = summary.AccName,
                                EnteredAccAmount = summary.AccAmount,
                                EnteredNarration = summary.Narration,
                                EnteredUserName = summary.UserName,
                                Error = ""
                            };
                            reconcileResults?.Add(result);
                            summaryWithSameRefNo.RemoveAt(summaryIndex);
                            instrutionWithSameRefNo.RemoveAt(instructionIndex);
                        }

                        if (instrutionWithSameRefNo.Count == summaryWithSameRefNo.Count)
                        {
                            for (int x = 0; x < instrutionWithSameRefNo.Count; x++)
                            {
                                InstructionRow instruction = instrutionWithSameRefNo[x];
                                SummaryRow summary = summaryWithSameRefNo[x];
                                ReconcileResults result = new ReconcileResults
                                {
                                    SheetName = instruction.SheetName,
                                    RowNumber = instruction.RowNumber,
                                    EmailDate = instruction.EmailDate,
                                    RefNo = instruction.RefNo,
                                    CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                    Amount = instruction.Amount,
                                    PaymentMethod = instruction.PaymentMethod,
                                    BankRealizedDate = instruction.BankRealizedDate,
                                    DepositedBank = instruction.DepositedBank,
                                    SummeryRowNumber = summary.RowNumber,
                                    EnteredBlockType = summary.BlockType,
                                    EnteredTxnNo = summary.TxnNo,
                                    EnteredRefNo = summary.RefNo,
                                    EnteredAccName = summary.AccName,
                                    EnteredAccAmount = summary.AccAmount,
                                    EnteredNarration = summary.Narration,
                                    EnteredUserName = summary.UserName,
                                    Error = "Invalid receipting"
                                };
                                reconcileResults?.Add(result);
                            }
                        }
                        else if (instrutionWithSameRefNo.Count > summaryWithSameRefNo.Count)
                        {
                            if (summaryWithSameRefNo.Count == 0)
                            {
                                foreach (var instruction in instrutionWithSameRefNo)
                                {
                                    ReconcileResults result = new ReconcileResults
                                    {
                                        SheetName = instruction.SheetName,
                                        RowNumber = instruction.RowNumber,
                                        EmailDate = instruction.EmailDate,
                                        RefNo = instruction.RefNo,
                                        CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                        Amount = instruction.Amount,
                                        PaymentMethod = instruction.PaymentMethod,
                                        BankRealizedDate = instruction.BankRealizedDate,
                                        DepositedBank = instruction.DepositedBank,
                                        SummeryRowNumber = 0,
                                        EnteredBlockType = "",
                                        EnteredTxnNo = "",
                                        EnteredRefNo = "",
                                        EnteredAccName = "",
                                        EnteredAccAmount = 0,
                                        EnteredNarration = "",
                                        EnteredUserName = "",
                                        Error = "Receipt not found"
                                    };
                                    reconcileResults?.Add(result);
                                }
                            }
                            else
                            {
                                for (int x = 0; x < instrutionWithSameRefNo.Count; x++)
                                {
                                    InstructionRow instruction = instrutionWithSameRefNo[x];
                                    try
                                    {
                                        SummaryRow summary = summaryWithSameRefNo[x];
                                        ReconcileResults result = new ReconcileResults
                                        {
                                            SheetName = instruction.SheetName,
                                            RowNumber = instruction.RowNumber,
                                            EmailDate = instruction.EmailDate,
                                            RefNo = instruction.RefNo,
                                            CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                            Amount = instruction.Amount,
                                            PaymentMethod = instruction.PaymentMethod,
                                            BankRealizedDate = instruction.BankRealizedDate,
                                            DepositedBank = instruction.DepositedBank,
                                            SummeryRowNumber = summary.RowNumber,
                                            EnteredBlockType = summary.BlockType,
                                            EnteredTxnNo = summary.TxnNo,
                                            EnteredRefNo = summary.RefNo,
                                            EnteredAccName = summary.AccName,
                                            EnteredAccAmount = summary.AccAmount,
                                            EnteredNarration = summary.Narration,
                                            EnteredUserName = summary.UserName,
                                            Error = "Invalid receipting"
                                        };
                                        reconcileResults?.Add(result);
                                    }
                                    catch
                                    {
                                        ReconcileResults result = new ReconcileResults
                                        {
                                            SheetName = instruction.SheetName,
                                            RowNumber = instruction.RowNumber,
                                            EmailDate = instruction.EmailDate,
                                            RefNo = instruction.RefNo,
                                            CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                            Amount = instruction.Amount,
                                            PaymentMethod = instruction.PaymentMethod,
                                            BankRealizedDate = instruction.BankRealizedDate,
                                            DepositedBank = instruction.DepositedBank,
                                            SummeryRowNumber = 0,
                                            EnteredBlockType = "",
                                            EnteredTxnNo = "",
                                            EnteredRefNo = "",
                                            EnteredAccName = "",
                                            EnteredAccAmount = 0,
                                            EnteredNarration = "",
                                            EnteredUserName = "",
                                            Error = "Receipt not found"
                                        };
                                        reconcileResults?.Add(result);
                                    }
                                }
                            }
                        }
                        else if (instrutionWithSameRefNo.Count < summaryWithSameRefNo.Count)
                        {
                            if (instrutionWithSameRefNo.Count == 0)
                            {
                                foreach (var summary in summaryWithSameRefNo)
                                {
                                    ReconcileResults result = new ReconcileResults
                                    {
                                        SheetName = "",
                                        RowNumber = 0,
                                        EmailDate = "",
                                        RefNo = "",
                                        CustomerOrGlNarration = "",
                                        Amount = 0,
                                        PaymentMethod = "",
                                        BankRealizedDate = null,
                                        DepositedBank = "",
                                        SummeryRowNumber = summary.RowNumber,
                                        EnteredBlockType = summary.BlockType,
                                        EnteredTxnNo = summary.TxnNo,
                                        EnteredRefNo = summary.RefNo,
                                        EnteredAccName = summary.AccName,
                                        EnteredAccAmount = summary.AccAmount,
                                        EnteredNarration = summary.Narration,
                                        EnteredUserName = summary.UserName,
                                        Error = "Duplicate receipt"
                                    };
                                    reconcileResults?.Add(result);
                                }
                            }
                            else
                            {
                                for (int x = 0; x < summaryWithSameRefNo.Count; x++)
                                {
                                    SummaryRow summary = summaryWithSameRefNo[x];
                                    try
                                    {
                                        InstructionRow instruction = instrutionWithSameRefNo[x];
                                        ReconcileResults result = new ReconcileResults
                                        {
                                            SheetName = instruction.SheetName,
                                            RowNumber = instruction.RowNumber,
                                            EmailDate = instruction.EmailDate,
                                            RefNo = instruction.RefNo,
                                            CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                            Amount = instruction.Amount,
                                            PaymentMethod = instruction.PaymentMethod,
                                            BankRealizedDate = instruction.BankRealizedDate,
                                            DepositedBank = instruction.DepositedBank,
                                            SummeryRowNumber = summary.RowNumber,
                                            EnteredBlockType = summary.BlockType,
                                            EnteredTxnNo = summary.TxnNo,
                                            EnteredRefNo = summary.RefNo,
                                            EnteredAccName = summary.AccName,
                                            EnteredAccAmount = summary.AccAmount,
                                            EnteredNarration = summary.Narration,
                                            EnteredUserName = summary.UserName,
                                            Error = "Invalid receipting"
                                        };
                                        reconcileResults?.Add(result);
                                    }
                                    catch
                                    {
                                        ReconcileResults result = new ReconcileResults
                                        {
                                            SheetName = "",
                                            RowNumber = 0,
                                            EmailDate = "",
                                            RefNo = "",
                                            CustomerOrGlNarration = "",
                                            Amount = 0,
                                            PaymentMethod = "",
                                            BankRealizedDate = null,
                                            DepositedBank = "",
                                            SummeryRowNumber = summary.RowNumber,
                                            EnteredBlockType = summary.BlockType,
                                            EnteredTxnNo = summary.TxnNo,
                                            EnteredRefNo = summary.RefNo,
                                            EnteredAccName = summary.AccName,
                                            EnteredAccAmount = summary.AccAmount,
                                            EnteredNarration = summary.Narration,
                                            EnteredUserName = summary.UserName,
                                            Error = "Duplicate receipt"
                                        };
                                        reconcileResults?.Add(result);
                                    }
                                }
                            }
                        }
                    }
                }
                else if (instutionOneByOne.Count == 1)
                {
                    InstructionRow instruction = new InstructionRow();
                    instruction = instutionOneByOne[0];
                    string key = instruction.RefNo;
                    List<SummaryRow>? matches = new List<SummaryRow>();
                    if (!string.IsNullOrEmpty(key))
                        summaryByRefno.TryGetValue(key, out matches);

                    if (matches == null || matches.Count == 0)
                    {
                        ReconcileResults result = new ReconcileResults
                        {
                            SheetName = instruction.SheetName,
                            RowNumber = instruction.RowNumber,
                            EmailDate = instruction.EmailDate,
                            RefNo = instruction.RefNo,
                            CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                            Amount = instruction.Amount,
                            PaymentMethod = instruction.PaymentMethod,
                            BankRealizedDate = instruction.BankRealizedDate,
                            DepositedBank = instruction.DepositedBank,
                            SummeryRowNumber = 0,
                            EnteredBlockType = "",
                            EnteredTxnNo = "",
                            EnteredRefNo = "",
                            EnteredAccName = "",
                            EnteredAccAmount = 0,
                            EnteredNarration = "",
                            EnteredUserName = "",
                            Error = "Receipt not found"
                        };
                        reconcileResults?.Add(result);
                        continue;
                    }
                    if (matches.Count == 1)
                    {
                        SummaryRow summary = new SummaryRow();
                        summary = matches[0];
                        string error = "";

                        if (instruction.Amount != summary.AccAmount && !areBanksMatch(instruction.DepositedBank, summary.AccName))
                        {
                            error = "Amount and Bank are wrong";
                        }
                        else if (instruction.Amount != summary.AccAmount && areBanksMatch(instruction.DepositedBank, summary.AccName))
                        {
                            error = "Amount is wrong";
                        }
                        else if (instruction.Amount == summary.AccAmount && !areBanksMatch(instruction.DepositedBank, summary.AccName))
                        {
                            error = "Bank is wrong";
                        }

                        if (!areDatesMatch(instruction.BankRealizedDate, summary.Narration))
                        {
                            error = string.IsNullOrEmpty(error) ? "Date is wrong" : error + " and Date is wrong";
                        }

                        ReconcileResults result = new ReconcileResults
                        {
                            SheetName = instruction.SheetName,
                            RowNumber = instruction.RowNumber,
                            EmailDate = instruction.EmailDate,
                            RefNo = instruction.RefNo,
                            CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                            Amount = instruction.Amount,
                            PaymentMethod = instruction.PaymentMethod,
                            BankRealizedDate = instruction.BankRealizedDate,
                            DepositedBank = instruction.DepositedBank,
                            SummeryRowNumber = summary.RowNumber,
                            EnteredBlockType = summary.BlockType,
                            EnteredTxnNo = summary.TxnNo,
                            EnteredRefNo = summary.RefNo,
                            EnteredAccName = summary.AccName,
                            EnteredAccAmount = summary.AccAmount,
                            EnteredNarration = summary.Narration,
                            EnteredUserName = summary.UserName,
                            Error = error
                        };
                        reconcileResults?.Add(result);
                        continue;
                    }
                    if (matches.Count > 1)
                    {
                        foreach (var summary in matches)
                        {
                            string error = "Duplicated - ";

                            if (instruction.Amount != summary.AccAmount && !areBanksMatch(instruction.DepositedBank, summary.AccName))
                            {
                                error += "Amount and Bank are wrong";
                            }
                            else if (instruction.Amount != summary.AccAmount && areBanksMatch(instruction.DepositedBank, summary.AccName))
                            {
                                error += "Amount is wrong";
                            }
                            else if (instruction.Amount == summary.AccAmount && !areBanksMatch(instruction.DepositedBank, summary.AccName))
                            {
                                error += "Bank is wrong";
                            }

                            if (!areDatesMatch(instruction.BankRealizedDate, summary.Narration))
                            {
                                error += error == "Duplicated - " ? "Date is wrong" : " and Date is wrong";
                            }

                            ReconcileResults result = new ReconcileResults
                            {
                                SheetName = instruction.SheetName,
                                RowNumber = instruction.RowNumber,
                                EmailDate = instruction.EmailDate,
                                RefNo = instruction.RefNo,
                                CustomerOrGlNarration = instruction.CustomerOrGlNarration,
                                Amount = instruction.Amount,
                                PaymentMethod = instruction.PaymentMethod,
                                BankRealizedDate = instruction.BankRealizedDate,
                                DepositedBank = instruction.DepositedBank,
                                SummeryRowNumber = summary.RowNumber,
                                EnteredBlockType = summary.BlockType,
                                EnteredTxnNo = summary.TxnNo,
                                EnteredRefNo = summary.RefNo,
                                EnteredAccName = summary.AccName,
                                EnteredAccAmount = summary.AccAmount,
                                EnteredNarration = summary.Narration,
                                EnteredUserName = summary.UserName,
                                Error = error
                            };
                            reconcileResults?.Add(result);
                        }
                    }
                }
            }

            if (reconcileResults == null || reconcileResults.Count == 0)
            {
                return;
            }

            ConfigureGrid();

            _resultsBindingSource.DataSource = _results;
            dgvResults.DataSource = _resultsBindingSource;

            _results.RaiseListChangedEvents = false;
            foreach (var row in reconcileResults)
                _results.Add(row);
            _results.RaiseListChangedEvents = true;
            _results.ResetBindings();

            showDefaultColumn();

            labStatus.Text = dgvResults.RowCount.ToString() + " records found";

            panResults.Visible = true;
            dgvResults.Visible = true;
            this.MaximizeBox = true;
        }

        private bool areBanksMatch(string instrcuionBank, string summaryBank)
        {
            if (string.IsNullOrWhiteSpace(instrcuionBank) || string.IsNullOrWhiteSpace(summaryBank))
                return false;

            instrcuionBank = instrcuionBank.Replace(" ", "").ToLowerInvariant();//Avoiding including more space then another
            summaryBank = summaryBank.Replace(" ", "").ToLowerInvariant();//and upper case problem

            return instrcuionBank == summaryBank;
        }

        static readonly Regex NarrationDateRegex =
    new Regex(@"\b(\d{4}\.\d{2}\.\d{2})\b", RegexOptions.Compiled);

        static bool areDatesMatch(DateTime? bankRealizedDate, string narration)
        {
            if (bankRealizedDate == null || string.IsNullOrWhiteSpace(narration))
                return false;

            var m = NarrationDateRegex.Match(narration);
            if (!m.Success)
                return false;

            if (!DateTime.TryParseExact(
                    m.Groups[1].Value,
                    "yyyy.MM.dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime narrationDate))
                return false;

            return bankRealizedDate.Value.Date == narrationDate.Date;
        }

        private readonly BindingList<ReconcileResults> _results = new();
        private readonly BindingSource _resultsBindingSource = new();

        private void ConfigureGrid()
        {
            dgvResults.AutoGenerateColumns = true;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.ReadOnly = true;
            dgvResults.AllowUserToAddRows = false;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.RowHeadersVisible = false;
        }

        private static readonly HashSet<string> DefaultVisibleColumns = new()
        {
            nameof(ReconcileResults.SheetName),
            nameof(ReconcileResults.RowNumber),
            nameof(ReconcileResults.RefNo),
            nameof(ReconcileResults.CustomerOrGlNarration),
            nameof(ReconcileResults.Amount),
            nameof(ReconcileResults.BankRealizedDate),
            nameof(ReconcileResults.DepositedBank),

            nameof(ReconcileResults.SummeryRowNumber),
            nameof(ReconcileResults.EnteredTxnNo),
            nameof(ReconcileResults.EnteredRefNo),
            nameof(ReconcileResults.EnteredAccName),
            nameof(ReconcileResults.EnteredAccAmount),
            nameof(ReconcileResults.EnteredNarration),

            nameof(ReconcileResults.Error)
        };

        private void showAllColumn()
        {
            disableShowButtons();
            foreach (DataGridViewColumn column in dgvResults.Columns)
            {
                column.Visible = true;
            }
            enableShowButtons();
        }

        private void showDefaultColumn()
        {
            disableShowButtons();
            foreach (DataGridViewColumn column in dgvResults.Columns)
            {
                column.Visible = DefaultVisibleColumns.Contains(column.Name);
            }
            enableShowButtons();
        }

        private void disableShowButtons()
        {
            butShowAll.Enabled = false;
            butShowDefault.Enabled = false;
        }

        private void enableShowButtons()
        {
            butShowAll.Enabled = true;
            butShowDefault.Enabled = true;
        }

        private void goBack()
        {
            this.MaximizeBox = false;
            this.WindowState = FormWindowState.Normal;
            panResults.Visible = false;
            instructionRows.Clear();
            summaryRows.Clear();
            reconcileResults.Clear();
            _results.Clear();
            labInst.Text = labData.Text = string.Empty;
            butShowDefault.BackColor = Color.FromArgb(225, 225, 225);
            butShowAll.BackColor = Color.WhiteSmoke;
            butNoFilter.BackColor = Color.FromArgb(225, 225, 225);
            butFilterErrors.BackColor = Color.WhiteSmoke;
            labStatus.Text = string.Empty;
            instructionFilePath = string.Empty;
            summaryFilePath = string.Empty;
        }

        private void butNew_Click(object sender, EventArgs e)
        {
            goBack();
        }

        private void butShowAll_Click(object sender, EventArgs e)
        {
            showAllColumn();
            butShowAll.BackColor = Color.FromArgb(225, 225, 225);
            butShowDefault.BackColor = Color.WhiteSmoke;
        }

        private void butShowDefault_Click(object sender, EventArgs e)
        {
            showDefaultColumn();
            butShowDefault.BackColor = Color.FromArgb(225, 225, 225);
            butShowAll.BackColor = Color.WhiteSmoke;
        }

        private void applyErrorFilter(bool onlyErrors)
        {
            _resultsBindingSource.DataSource = onlyErrors
                ? new BindingList<ReconcileResults>(_results
                    .Where(item => !string.IsNullOrWhiteSpace(item.Error))
                    .ToList())
                : _results;
            labStatus.Text = dgvResults.RowCount.ToString() + " records found";
        }

        private void butNoFilter_Click(object sender, EventArgs e)
        {
            disableFilterButtons();
            applyErrorFilter(false);
            butNoFilter.BackColor = Color.FromArgb(225, 225, 225);
            butFilterErrors.BackColor = Color.WhiteSmoke;
            enableFilterButtons();
        }

        private void butFilterErrors_Click(object sender, EventArgs e)
        {
            disableFilterButtons();
            applyErrorFilter(true);
            butFilterErrors.BackColor = Color.FromArgb(225, 225, 225);
            butNoFilter.BackColor = Color.WhiteSmoke;
            enableFilterButtons();
        }

        private void disableFilterButtons()
        {
            butNoFilter.Enabled = false;
            butFilterErrors.Enabled = false;
        }

        private void enableFilterButtons()
        {
            butNoFilter.Enabled = true;
            butFilterErrors.Enabled = true;
        }

        private void butExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveDialog.FileName = "ReconcileResults.xlsx";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        //Create the Excel package
                        using (ExcelPackage package = new ExcelPackage())
                        {
                            ExcelWorksheet ws = package.Workbook.Worksheets.Add("Results");

                            int colIndex = 1;

                            //Header
                            foreach (DataGridViewColumn col in dgvResults.Columns)
                            {
                                if (!col.Visible) continue;

                                var cell = ws.Cells[1, colIndex];
                                cell.Value = col.HeaderText;

                                //Header style
                                cell.Style.Font.Bold = true;
                                cell.Style.Font.Size = 11;
                                cell.Style.Font.Color.SetColor(Color.White);
                                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(31, 78, 121)); //Dark blue
                                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                                //Borders
                                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.FromArgb(21, 54, 84));

                                colIndex++;
                            }

                            //Header row height
                            ws.Row(1).Height = 24;

                            //Results
                            int rowIndex = 2;
                            var visibleColumns = new List<DataGridViewColumn>();
                            foreach (DataGridViewColumn col in dgvResults.Columns)
                                if (col.Visible) visibleColumns.Add(col);

                            foreach (DataGridViewRow row in dgvResults.Rows)
                            {
                                if (row.IsNewRow || !row.Visible) continue;

                                bool rowHasError = false;
                                var item = row.DataBoundItem as ReconcileResults;
                                if (item != null && !string.IsNullOrWhiteSpace(item.Error))
                                    rowHasError = true;

                                colIndex = 1;
                                foreach (var col in visibleColumns)
                                {
                                    var cell = ws.Cells[rowIndex, colIndex];
                                    var value = row.Cells[col.Index].Value;

                                    //Type-aware value assignment
                                    if (value is DateTime dt)
                                        cell.Value = dt;
                                    else if (value is decimal dec)
                                        cell.Value = dec;
                                    else if (value is int i)
                                        cell.Value = i;
                                    else
                                        cell.Value = value ?? "";

                                    //Zebra striping
                                    if (rowIndex % 2 == 0)
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(242, 242, 242));
                                    }

                                    //If row has error, tint it light red
                                    if (rowHasError)
                                    {
                                        cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                                        cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(255, 235, 235));
                                    }

                                    //Borders
                                    cell.Style.Border.BorderAround(ExcelBorderStyle.Thin, Color.FromArgb(200, 200, 200));

                                    colIndex++;
                                }
                                rowIndex++;
                            }

                            //Columns specific formatting
                            //Apply format per column based on DataPropertyName
                            colIndex = 1;
                            foreach (var col in visibleColumns)
                            {
                                string prop = col.DataPropertyName;

                                if (prop == nameof(ReconcileResults.Amount) ||
                                    prop == nameof(ReconcileResults.EnteredAccAmount))
                                {
                                    //Right-align and format as currency-style number
                                    ws.Column(colIndex).Style.Numberformat.Format = "#,##0.00";
                                    ws.Column(colIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                }
                                else if (prop == nameof(ReconcileResults.BankRealizedDate))
                                {
                                    ws.Column(colIndex).Style.Numberformat.Format = "yyyy-MM-dd";
                                    ws.Column(colIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }
                                else if (prop == nameof(ReconcileResults.RowNumber) ||
                                         prop == nameof(ReconcileResults.SummeryRowNumber))
                                {
                                    ws.Column(colIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                }
                                //else if (prop == nameof(ReconcileResults.Error))
                                //{
                                //    //Red and Bold text for the Error column
                                //    ws.Column(colIndex).Style.Font.Color.SetColor(Color.DarkRed);
                                //    ws.Column(colIndex).Style.Font.Bold = true;
                                //}

                                colIndex++;
                            }

                            //Layout finishing
                            if (ws.Dimension != null)
                            {
                                //Auto-fit but with min/max constraints
                                ws.Cells[ws.Dimension.Address].AutoFitColumns(10, 50);

                                //Freeze header row
                                ws.View.FreezePanes(2, 1);

                                //Auto-filter
                                ws.Cells[1, 1, 1, visibleColumns.Count].AutoFilter = true;

                                //Add a title row above? — optional; if you add one, shift everything down.
                            }

                            //Saving
                            FileInfo file = new FileInfo(saveDialog.FileName);
                            package.SaveAs(file);
                            //Open the file after saving
                            if (MessageBox.Show($"Successfully Exported. Do you want to open the exported file?", "Grid Reconcile", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                            {
                                try
                                {
                                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                                    {
                                        FileName = saveDialog.FileName,
                                        UseShellExecute = true
                                    });
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void butAbout_Click(object sender, EventArgs e)
        {
            AboutBox about = new AboutBox();
            about.ShowDialog();
        }

        private void butOpenInstructions_Click(object sender, EventArgs e)
        {
            if (instructionFilePath != null || instructionFilePath != string.Empty)
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = instructionFilePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void butOpenReceiptDetails_Click(object sender, EventArgs e)
        {
            if (summaryFilePath != null || summaryFilePath != string.Empty)
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                    {
                        FileName = summaryFilePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Grid Reconcile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void menuDGV_Opening(object sender, CancelEventArgs e)
        {
            // Convert the current mouse position to the control's client coordinates
            Point clientPoint = dgvResults.PointToClient(Control.MousePosition);

            // Perform hit testing
            DataGridView.HitTestInfo hit = dgvResults.HitTest(clientPoint.X, clientPoint.Y);

            // If the click location is a column header, cancel the menu popup
            if (hit.Type == DataGridViewHitTestType.ColumnHeader)
            {
                e.Cancel = true;
            }
        }

        private void copyValue(DataGridViewCell targetedCell)
        {
            try
            {
                if (targetedCell != null && targetedCell.Value != null)
                {
                    if (targetedCell.Value.ToString() != string.Empty)
                    {
                        Clipboard.SetText(targetedCell.Value.ToString());
                    }
                }
            }
            catch
            { }
        }

        private void copyBSPCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[3]);
        }

        private void copyCustomerNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[4]);
        }

        private void copyAmountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[5]);
        }

        private void copyBankNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[8]);
        }

        private void copyReceiptNumberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[11]);
        }

        private void copyEnteredAmountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[14]);
        }

        private void copyEnteredBankToolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[13]);
        }

        private void CopyEnteredBSPCodetoolStripMenuItem_Click(object sender, EventArgs e)
        {
            copyValue(dgvResults.SelectedRows[0].Cells[12]);
        }
    }
}
