# Grid Reconcile

Grid Reconcile is a Windows desktop application that compares receipt instructions with recorded receipt details in Excel workbooks. It presents matches and discrepancies in a results grid and can export the displayed results to Excel.

## Features

- Load instruction and receipt-detail workbooks in `.xlsx` or `.xlsm` format.
- Read populated worksheets and skip blank rows; detect when an instruction workbook is selected as receipt details or vice versa.
- Compare entries using reference number, amount, and deposited-bank name, and identify missing, duplicate, or incorrectly receipted entries.
- Filter the results to entries with a reconciliation status, show all entries, and customize which result columns are displayed.
- Export the displayed rows and visible columns to a formatted `.xlsx` workbook.

## Input workbook layout

The application reads columns by position, so keep the following order in each worksheet. The header labels are for clarity; the reader does not use them to map each field.

### Receipt instructions

| Column | Field |
| --- | --- |
| A | Email Date |
| B | Reference number (Facility / BSP No.) |
| C | Customer name or GL narration |
| D | Amount |
| E | Payment method |
| F | Bank realized date |
| G | Deposited bank |

Instruction sheets can contain repeated header rows; rows with `Email Date` in column A are skipped. Dates are expected as `dd/MM/yyyy` where supplied. Amounts should be numeric; commas are removed before parsing.

### Receipt details

| Column | Field |
| --- | --- |
| A | Block type |
| B | Transaction number |
| C | Reference number |
| D | Account name |
| E | Account amount |
| F | Narration |
| G | User name |

The first row is treated as the header, and data reading starts at row 2. Blank rows are skipped. Use a separate workbook for each input type.

## Using the application

1. Open Grid Reconcile on Windows.
2. Select the receipt-instruction workbook and the receipt-detail workbook using their respective **Open Excel File** buttons.
3. Click **Start** to compare the data.
4. Review the results. Use **Errors** to show rows with a non-empty reconciliation status, or **All** to show every result. The column buttons switch between the default result fields and all fields.
5. Click **Export** to save the currently displayed rows and visible columns as an Excel workbook. The exported workbook includes formatting and an autofilter; the application offers to open it after saving.
6. Click **New** to clear the current inputs and start another reconciliation.

Reference numbers are compared without regard to letter case and with surrounding whitespace removed. Bank names are compared without regard to letter case and with spaces removed. Amounts are compared as decimal values.

## Requirements

- Windows
- .NET 10 SDK (Windows desktop workload/targeting pack)

## Build and run

From the repository root in a terminal:

```powershell
dotnet build "Grid Reconcile\Grid Reconcile.csproj"
dotnet run --project "Grid Reconcile\Grid Reconcile.csproj"
```

The project uses Windows Forms and EPPlus for Excel workbook processing and export. The current EPPlus license setup declares non-commercial personal use. Confirm that the applicable EPPlus license is appropriate for your use, especially for commercial distribution.

## Project structure

- `Grid Reconcile\MainForm.cs` — application workflow, reconciliation, results filtering, and export.
- `Grid Reconcile\Services\InstructionReader.cs` — reads instruction workbooks.
- `Grid Reconcile\Services\SummaryReader.cs` — reads receipt-detail workbooks.
- `Grid Reconcile\Models\` — input and result data models.
- `Grid Reconcile\GRUI\` — custom rounded button control.
- `RELEASE_NOTES.md` — release notes for version 1.0.0.
