# Release Notes

## Version 1.1.1

This release improves the daily reconciliation workflow in Grid Reconcile while retaining the receipt matching and Excel export capabilities introduced in version 1.0.0.

### Improvements

- Open the selected instruction or receipt-detail workbook directly from the results screen.
- View the number of records in the results toolbar as filters are applied.
- Copy key result values from the grid with a right-click context menu, including BSP code, customer name, amount, bank name, receipt number, and entered receipt details.
- Skip `MASTER` and `GL` worksheets when reading instruction workbooks.
- Display clear warnings when a selected workbook has been removed or deleted before it can be read.
- Use a revised Grid Reconcile application icon.
- Include updated usage and project documentation in the repository.

### Existing capabilities

- Import receipt-instruction and receipt-detail workbooks in `.xlsx` or `.xlsm` format.
- Read data across worksheets, skip blank rows and instruction header rows, and report when the selected workbook appears to be the wrong input type.
- Match records by reference number without regard to letter case or surrounding whitespace.
- Compare amounts and deposited-bank names, and identify discrepancies, missing receipts, and duplicate receipt entries.
- Review reconciliation results in a grid, filter to error rows or show all rows, and choose the default or full set of result columns.
- Export the displayed rows and visible columns to a formatted `.xlsx` workbook, with error highlighting, filters, and a frozen header row. The app offers to open the exported workbook after saving.
- Start a new reconciliation from the results screen and view application information through the About dialog.

### Result details

The results include source worksheet and row information, instruction and receipt-detail values, and a reconciliation status. Depending on the records, statuses include receipt not found, wrong receipting, duplicated receipting, amount or bank discrepancies, or no reported error.

### Requirements

- Windows desktop environment.
- .NET 10 for Windows (`net10.0-windows`).
