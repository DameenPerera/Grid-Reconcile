# Release Notes

## Version 1.0.0

This release provides a Windows desktop tool for reconciling receipt instructions against receipt details stored in custom Excel workbooks.

### Features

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

### Notes

These notes describe the features present in the 1.0.0 project configuration. No earlier release history was available in the repository.
