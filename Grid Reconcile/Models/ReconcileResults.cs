using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Grid_Reconcile.Models
{
    public class ReconcileResults
    {
        //Instruction
        [DisplayName("Sheet Name")]
        public string SheetName { get; set; } = "";
        [DisplayName("Row Number")]
        public int RowNumber { get; set; }
        [DisplayName("Email Date")]
        public string EmailDate { get; set; } = "";
        [DisplayName("Facility / BSP No")]
        public string RefNo { get; set; } = ""; // Facility / BSP No  (or NARRATION for GL)
        [DisplayName("Customer Name")]
        public string CustomerOrGlNarration { get; set; } = ""; // Customer Name or GL Narration
        [DisplayName("Amount (RS)")]
        public decimal Amount { get; set; }
        [DisplayName("Payment Method")]
        public string PaymentMethod { get; set; } = "";
        [DisplayName("Bank Realized Date")]
        public DateTime? BankRealizedDate { get; set; }
        [DisplayName("Deposited Bank")]
        public string DepositedBank { get; set; } = "";

        //Summery

        [DisplayName("Receipt Details Row Number")]
        public int SummeryRowNumber { get; set; }
        [DisplayName("Receipted Block Type")]
        public string EnteredBlockType { get; set; } = "";
        [DisplayName("Receipt Number")]
        public string EnteredTxnNo { get; set; } = "";
        [DisplayName("Receipted BSP No")]
        public string EnteredRefNo { get; set; } = "";
        [DisplayName("Receipted Bank Name")]
        public string EnteredAccName { get; set; } = "";
        [DisplayName("Receipted Amount")]
        public decimal EnteredAccAmount { get; set; }
        [DisplayName("Narration")]
        public string EnteredNarration { get; set; } = "";
        [DisplayName("Entered User Name")]
        public string EnteredUserName { get; set; } = "";

        //For Corrections

        [DisplayName("Reconcile Result")]
        public string Error { get; set; } = "";
    }
}
