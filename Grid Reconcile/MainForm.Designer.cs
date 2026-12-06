namespace Grid_Reconcile
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            label1 = new Label();
            panInstr = new Panel();
            panOpen = new Panel();
            label2 = new Label();
            butOpenInst = new Grid_Reconcile.GRUI.GRButton();
            labInst = new Label();
            labData = new Label();
            butOpenData = new Grid_Reconcile.GRUI.GRButton();
            panel2 = new Panel();
            label3 = new Label();
            butStart = new Grid_Reconcile.GRUI.GRButton();
            panResults = new Panel();
            dgvResults = new DataGridView();
            menuDGV = new Grid_Reconcile.GRUI.FEMenu(components);
            copyBSPCodeToolStripMenuItem = new ToolStripMenuItem();
            copyCustomerNameToolStripMenuItem = new ToolStripMenuItem();
            copyAmountToolStripMenuItem = new ToolStripMenuItem();
            copyBankNameToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            copyReceiptNumberToolStripMenuItem = new ToolStripMenuItem();
            copyEnteredAmountToolStripMenuItem = new ToolStripMenuItem();
            copyEnteredBankToolStripMenuItem = new ToolStripMenuItem();
            panel7 = new Panel();
            panel6 = new Panel();
            panel5 = new Panel();
            butOpenReceiptDetails = new Grid_Reconcile.GRUI.GRButton();
            butOpenInstructions = new Grid_Reconcile.GRUI.GRButton();
            labStatus = new Label();
            panel4 = new Panel();
            butAbout = new Grid_Reconcile.GRUI.GRButton();
            panel8 = new Panel();
            butExport = new Grid_Reconcile.GRUI.GRButton();
            panel3 = new Panel();
            butFilterErrors = new Grid_Reconcile.GRUI.GRButton();
            butNoFilter = new Grid_Reconcile.GRUI.GRButton();
            panel1 = new Panel();
            butShowDefault = new Grid_Reconcile.GRUI.GRButton();
            butShowAll = new Grid_Reconcile.GRUI.GRButton();
            topBarBord01 = new Panel();
            butNew = new Grid_Reconcile.GRUI.GRButton();
            CopyEnteredBSPCodetoolStripMenuItem = new ToolStripMenuItem();
            panResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            menuDGV.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(171, 84);
            label1.Name = "label1";
            label1.Size = new Size(165, 17);
            label1.TabIndex = 0;
            label1.Text = "Upload receipt instructions";
            // 
            // panInstr
            // 
            panInstr.Anchor = AnchorStyles.None;
            panInstr.BackColor = SystemColors.ActiveBorder;
            panInstr.Location = new Point(356, 94);
            panInstr.Name = "panInstr";
            panInstr.Size = new Size(489, 1);
            panInstr.TabIndex = 1;
            // 
            // panOpen
            // 
            panOpen.Anchor = AnchorStyles.None;
            panOpen.BackColor = SystemColors.ActiveBorder;
            panOpen.Location = new Point(331, 262);
            panOpen.Name = "panOpen";
            panOpen.Size = new Size(518, 1);
            panOpen.TabIndex = 3;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(175, 253);
            label2.Name = "label2";
            label2.Size = new Size(137, 17);
            label2.TabIndex = 2;
            label2.Text = "Upload receipt details";
            // 
            // butOpenInst
            // 
            butOpenInst.Anchor = AnchorStyles.None;
            butOpenInst.BackColor = Color.LightSeaGreen;
            butOpenInst.FlatAppearance.BorderSize = 0;
            butOpenInst.FlatStyle = FlatStyle.Flat;
            butOpenInst.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butOpenInst.ForeColor = Color.White;
            butOpenInst.Location = new Point(212, 147);
            butOpenInst.Name = "butOpenInst";
            butOpenInst.Size = new Size(163, 56);
            butOpenInst.TabIndex = 4;
            butOpenInst.Text = "Open Excel File";
            butOpenInst.UseVisualStyleBackColor = false;
            butOpenInst.Click += butOpenInst_Click;
            // 
            // labInst
            // 
            labInst.Anchor = AnchorStyles.None;
            labInst.AutoSize = true;
            labInst.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labInst.Location = new Point(417, 169);
            labInst.Name = "labInst";
            labInst.Size = new Size(232, 17);
            labInst.TabIndex = 5;
            labInst.Text = "                                                        ";
            // 
            // labData
            // 
            labData.Anchor = AnchorStyles.None;
            labData.AutoSize = true;
            labData.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labData.Location = new Point(417, 333);
            labData.Name = "labData";
            labData.Size = new Size(228, 17);
            labData.TabIndex = 7;
            labData.Text = "                                                       ";
            // 
            // butOpenData
            // 
            butOpenData.Anchor = AnchorStyles.None;
            butOpenData.BackColor = Color.LightSeaGreen;
            butOpenData.FlatAppearance.BorderSize = 0;
            butOpenData.FlatStyle = FlatStyle.Flat;
            butOpenData.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butOpenData.ForeColor = Color.White;
            butOpenData.Location = new Point(212, 311);
            butOpenData.Name = "butOpenData";
            butOpenData.Size = new Size(163, 56);
            butOpenData.TabIndex = 6;
            butOpenData.Text = "Open Excel File";
            butOpenData.UseVisualStyleBackColor = false;
            butOpenData.Click += butOpenData_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BackColor = SystemColors.ActiveBorder;
            panel2.Location = new Point(312, 422);
            panel2.Name = "panel2";
            panel2.Size = new Size(537, 1);
            panel2.TabIndex = 5;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(175, 413);
            label3.Name = "label3";
            label3.Size = new Size(119, 17);
            label3.TabIndex = 4;
            label3.Text = "Start Reconciliation";
            // 
            // butStart
            // 
            butStart.Anchor = AnchorStyles.None;
            butStart.BackColor = Color.DodgerBlue;
            butStart.FlatAppearance.BorderSize = 0;
            butStart.FlatStyle = FlatStyle.Flat;
            butStart.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butStart.ForeColor = Color.White;
            butStart.Location = new Point(441, 462);
            butStart.Name = "butStart";
            butStart.Size = new Size(163, 56);
            butStart.TabIndex = 8;
            butStart.Text = "Start";
            butStart.UseVisualStyleBackColor = false;
            butStart.Click += butStart_Click;
            // 
            // panResults
            // 
            panResults.Controls.Add(dgvResults);
            panResults.Controls.Add(panel7);
            panResults.Controls.Add(panel6);
            panResults.Controls.Add(panel5);
            panResults.Controls.Add(panel4);
            panResults.Dock = DockStyle.Fill;
            panResults.Location = new Point(0, 0);
            panResults.Name = "panResults";
            panResults.Size = new Size(1024, 609);
            panResults.TabIndex = 9;
            panResults.Visible = false;
            // 
            // dgvResults
            // 
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.ContextMenuStrip = menuDGV;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.Location = new Point(10, 55);
            dgvResults.MultiSelect = false;
            dgvResults.Name = "dgvResults";
            dgvResults.Size = new Size(1004, 522);
            dgvResults.TabIndex = 4;
            dgvResults.Visible = false;
            // 
            // menuDGV
            // 
            menuDGV.IsThemeDark = false;
            menuDGV.Items.AddRange(new ToolStripItem[] { copyBSPCodeToolStripMenuItem, copyCustomerNameToolStripMenuItem, copyAmountToolStripMenuItem, copyBankNameToolStripMenuItem, toolStripSeparator1, copyReceiptNumberToolStripMenuItem, CopyEnteredBSPCodetoolStripMenuItem, copyEnteredAmountToolStripMenuItem, copyEnteredBankToolStripMenuItem });
            menuDGV.MenuItemHeight = 25;
            menuDGV.MenuItemTextColor = Color.Gainsboro;
            menuDGV.Name = "menuDGV";
            menuDGV.PrimaryColor = Color.MediumSlateBlue;
            menuDGV.Size = new Size(200, 208);
            menuDGV.Opening += menuDGV_Opening;
            // 
            // copyBSPCodeToolStripMenuItem
            // 
            copyBSPCodeToolStripMenuItem.Name = "copyBSPCodeToolStripMenuItem";
            copyBSPCodeToolStripMenuItem.Size = new Size(199, 22);
            copyBSPCodeToolStripMenuItem.Text = "Copy BSP Code";
            copyBSPCodeToolStripMenuItem.Click += copyBSPCodeToolStripMenuItem_Click;
            // 
            // copyCustomerNameToolStripMenuItem
            // 
            copyCustomerNameToolStripMenuItem.Name = "copyCustomerNameToolStripMenuItem";
            copyCustomerNameToolStripMenuItem.Size = new Size(199, 22);
            copyCustomerNameToolStripMenuItem.Text = "Copy Customer Name";
            copyCustomerNameToolStripMenuItem.Click += copyCustomerNameToolStripMenuItem_Click;
            // 
            // copyAmountToolStripMenuItem
            // 
            copyAmountToolStripMenuItem.Name = "copyAmountToolStripMenuItem";
            copyAmountToolStripMenuItem.Size = new Size(199, 22);
            copyAmountToolStripMenuItem.Text = "Copy Amount";
            copyAmountToolStripMenuItem.Click += copyAmountToolStripMenuItem_Click;
            // 
            // copyBankNameToolStripMenuItem
            // 
            copyBankNameToolStripMenuItem.Name = "copyBankNameToolStripMenuItem";
            copyBankNameToolStripMenuItem.Size = new Size(199, 22);
            copyBankNameToolStripMenuItem.Text = "Copy Bank Name";
            copyBankNameToolStripMenuItem.Click += copyBankNameToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(196, 6);
            // 
            // copyReceiptNumberToolStripMenuItem
            // 
            copyReceiptNumberToolStripMenuItem.Name = "copyReceiptNumberToolStripMenuItem";
            copyReceiptNumberToolStripMenuItem.Size = new Size(199, 22);
            copyReceiptNumberToolStripMenuItem.Text = "Copy Receipt Number";
            copyReceiptNumberToolStripMenuItem.Click += copyReceiptNumberToolStripMenuItem_Click;
            // 
            // copyEnteredAmountToolStripMenuItem
            // 
            copyEnteredAmountToolStripMenuItem.Name = "copyEnteredAmountToolStripMenuItem";
            copyEnteredAmountToolStripMenuItem.Size = new Size(199, 22);
            copyEnteredAmountToolStripMenuItem.Text = "Copy Entered Amount";
            copyEnteredAmountToolStripMenuItem.Click += copyEnteredAmountToolStripMenuItem_Click;
            // 
            // copyEnteredBankToolStripMenuItem
            // 
            copyEnteredBankToolStripMenuItem.Name = "copyEnteredBankToolStripMenuItem";
            copyEnteredBankToolStripMenuItem.Size = new Size(199, 22);
            copyEnteredBankToolStripMenuItem.Text = "Copy Entered Bank";
            copyEnteredBankToolStripMenuItem.Click += copyEnteredBankToolStripMenuItem_Click;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Dock = DockStyle.Right;
            panel7.Location = new Point(1014, 55);
            panel7.Name = "panel7";
            panel7.Size = new Size(10, 522);
            panel7.TabIndex = 3;
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Dock = DockStyle.Left;
            panel6.Location = new Point(0, 55);
            panel6.Name = "panel6";
            panel6.Size = new Size(10, 522);
            panel6.TabIndex = 2;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(butOpenReceiptDetails);
            panel5.Controls.Add(butOpenInstructions);
            panel5.Controls.Add(labStatus);
            panel5.Dock = DockStyle.Bottom;
            panel5.Location = new Point(0, 577);
            panel5.Name = "panel5";
            panel5.Size = new Size(1024, 32);
            panel5.TabIndex = 1;
            // 
            // butOpenReceiptDetails
            // 
            butOpenReceiptDetails.Anchor = AnchorStyles.Right;
            butOpenReceiptDetails.BackColor = Color.WhiteSmoke;
            butOpenReceiptDetails.FlatAppearance.BorderSize = 0;
            butOpenReceiptDetails.FlatStyle = FlatStyle.Flat;
            butOpenReceiptDetails.ForeColor = Color.Black;
            butOpenReceiptDetails.Image = (Image)resources.GetObject("butOpenReceiptDetails.Image");
            butOpenReceiptDetails.ImageAlign = ContentAlignment.MiddleLeft;
            butOpenReceiptDetails.Location = new Point(854, 4);
            butOpenReceiptDetails.Name = "butOpenReceiptDetails";
            butOpenReceiptDetails.Padding = new Padding(5, 0, 0, 0);
            butOpenReceiptDetails.Size = new Size(160, 24);
            butOpenReceiptDetails.TabIndex = 2;
            butOpenReceiptDetails.Text = "Open Receipt Info";
            butOpenReceiptDetails.UseVisualStyleBackColor = false;
            butOpenReceiptDetails.Click += butOpenReceiptDetails_Click;
            // 
            // butOpenInstructions
            // 
            butOpenInstructions.Anchor = AnchorStyles.Right;
            butOpenInstructions.BackColor = Color.WhiteSmoke;
            butOpenInstructions.FlatAppearance.BorderSize = 0;
            butOpenInstructions.FlatStyle = FlatStyle.Flat;
            butOpenInstructions.ForeColor = Color.Black;
            butOpenInstructions.Image = (Image)resources.GetObject("butOpenInstructions.Image");
            butOpenInstructions.ImageAlign = ContentAlignment.MiddleLeft;
            butOpenInstructions.Location = new Point(689, 4);
            butOpenInstructions.Name = "butOpenInstructions";
            butOpenInstructions.Padding = new Padding(10, 0, 0, 0);
            butOpenInstructions.Size = new Size(160, 24);
            butOpenInstructions.TabIndex = 1;
            butOpenInstructions.Text = "Open Instructions";
            butOpenInstructions.UseVisualStyleBackColor = false;
            butOpenInstructions.Click += butOpenInstructions_Click;
            // 
            // labStatus
            // 
            labStatus.AutoSize = true;
            labStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labStatus.Location = new Point(10, 7);
            labStatus.Name = "labStatus";
            labStatus.Size = new Size(0, 17);
            labStatus.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(butAbout);
            panel4.Controls.Add(panel8);
            panel4.Controls.Add(butExport);
            panel4.Controls.Add(panel3);
            panel4.Controls.Add(butFilterErrors);
            panel4.Controls.Add(butNoFilter);
            panel4.Controls.Add(panel1);
            panel4.Controls.Add(butShowDefault);
            panel4.Controls.Add(butShowAll);
            panel4.Controls.Add(topBarBord01);
            panel4.Controls.Add(butNew);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1024, 55);
            panel4.TabIndex = 0;
            // 
            // butAbout
            // 
            butAbout.BackColor = Color.WhiteSmoke;
            butAbout.FlatAppearance.BorderSize = 0;
            butAbout.FlatStyle = FlatStyle.Flat;
            butAbout.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butAbout.ForeColor = Color.Black;
            butAbout.Image = (Image)resources.GetObject("butAbout.Image");
            butAbout.ImageAlign = ContentAlignment.MiddleLeft;
            butAbout.Location = new Point(880, 10);
            butAbout.Name = "butAbout";
            butAbout.Padding = new Padding(10, 0, 0, 0);
            butAbout.Size = new Size(130, 35);
            butAbout.TabIndex = 9;
            butAbout.Text = "About";
            butAbout.UseVisualStyleBackColor = false;
            butAbout.Click += butAbout_Click;
            // 
            // panel8
            // 
            panel8.BackColor = Color.LightGray;
            panel8.Location = new Point(870, 15);
            panel8.Name = "panel8";
            panel8.Size = new Size(1, 27);
            panel8.TabIndex = 8;
            // 
            // butExport
            // 
            butExport.BackColor = Color.WhiteSmoke;
            butExport.FlatAppearance.BorderSize = 0;
            butExport.FlatStyle = FlatStyle.Flat;
            butExport.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butExport.ForeColor = Color.Black;
            butExport.Image = (Image)resources.GetObject("butExport.Image");
            butExport.ImageAlign = ContentAlignment.MiddleLeft;
            butExport.Location = new Point(730, 10);
            butExport.Name = "butExport";
            butExport.Padding = new Padding(10, 0, 0, 0);
            butExport.Size = new Size(130, 35);
            butExport.TabIndex = 7;
            butExport.Text = "Export";
            butExport.UseVisualStyleBackColor = false;
            butExport.Click += butExport_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Location = new Point(720, 15);
            panel3.Name = "panel3";
            panel3.Size = new Size(1, 27);
            panel3.TabIndex = 6;
            // 
            // butFilterErrors
            // 
            butFilterErrors.BackColor = Color.WhiteSmoke;
            butFilterErrors.FlatAppearance.BorderSize = 0;
            butFilterErrors.FlatStyle = FlatStyle.Flat;
            butFilterErrors.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butFilterErrors.ForeColor = Color.Black;
            butFilterErrors.Image = (Image)resources.GetObject("butFilterErrors.Image");
            butFilterErrors.ImageAlign = ContentAlignment.MiddleLeft;
            butFilterErrors.Location = new Point(580, 10);
            butFilterErrors.Name = "butFilterErrors";
            butFilterErrors.Padding = new Padding(10, 0, 0, 0);
            butFilterErrors.Size = new Size(130, 35);
            butFilterErrors.TabIndex = 5;
            butFilterErrors.Text = "Errors";
            butFilterErrors.UseVisualStyleBackColor = false;
            butFilterErrors.Click += butFilterErrors_Click;
            // 
            // butNoFilter
            // 
            butNoFilter.BackColor = Color.FromArgb(225, 225, 225);
            butNoFilter.FlatAppearance.BorderSize = 0;
            butNoFilter.FlatStyle = FlatStyle.Flat;
            butNoFilter.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butNoFilter.ForeColor = Color.Black;
            butNoFilter.Image = (Image)resources.GetObject("butNoFilter.Image");
            butNoFilter.ImageAlign = ContentAlignment.MiddleLeft;
            butNoFilter.Location = new Point(445, 10);
            butNoFilter.Name = "butNoFilter";
            butNoFilter.Padding = new Padding(10, 0, 0, 0);
            butNoFilter.Size = new Size(130, 35);
            butNoFilter.TabIndex = 4;
            butNoFilter.Text = "All";
            butNoFilter.UseVisualStyleBackColor = false;
            butNoFilter.Click += butNoFilter_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Location = new Point(435, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(1, 27);
            panel1.TabIndex = 2;
            // 
            // butShowDefault
            // 
            butShowDefault.BackColor = Color.FromArgb(225, 225, 225);
            butShowDefault.FlatAppearance.BorderSize = 0;
            butShowDefault.FlatStyle = FlatStyle.Flat;
            butShowDefault.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butShowDefault.ForeColor = Color.Black;
            butShowDefault.Image = (Image)resources.GetObject("butShowDefault.Image");
            butShowDefault.ImageAlign = ContentAlignment.MiddleLeft;
            butShowDefault.Location = new Point(295, 10);
            butShowDefault.Name = "butShowDefault";
            butShowDefault.Padding = new Padding(10, 0, 0, 0);
            butShowDefault.Size = new Size(130, 35);
            butShowDefault.TabIndex = 3;
            butShowDefault.Text = "Default";
            butShowDefault.UseVisualStyleBackColor = false;
            butShowDefault.Click += butShowDefault_Click;
            // 
            // butShowAll
            // 
            butShowAll.BackColor = Color.WhiteSmoke;
            butShowAll.FlatAppearance.BorderSize = 0;
            butShowAll.FlatStyle = FlatStyle.Flat;
            butShowAll.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butShowAll.ForeColor = Color.Black;
            butShowAll.Image = (Image)resources.GetObject("butShowAll.Image");
            butShowAll.ImageAlign = ContentAlignment.MiddleLeft;
            butShowAll.Location = new Point(160, 10);
            butShowAll.Name = "butShowAll";
            butShowAll.Padding = new Padding(10, 0, 0, 0);
            butShowAll.Size = new Size(130, 35);
            butShowAll.TabIndex = 2;
            butShowAll.Text = "All";
            butShowAll.UseVisualStyleBackColor = false;
            butShowAll.Click += butShowAll_Click;
            // 
            // topBarBord01
            // 
            topBarBord01.BackColor = Color.LightGray;
            topBarBord01.Location = new Point(150, 15);
            topBarBord01.Name = "topBarBord01";
            topBarBord01.Size = new Size(1, 27);
            topBarBord01.TabIndex = 1;
            // 
            // butNew
            // 
            butNew.BackColor = Color.WhiteSmoke;
            butNew.FlatAppearance.BorderSize = 0;
            butNew.FlatStyle = FlatStyle.Flat;
            butNew.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            butNew.ForeColor = Color.Black;
            butNew.Image = (Image)resources.GetObject("butNew.Image");
            butNew.ImageAlign = ContentAlignment.MiddleLeft;
            butNew.Location = new Point(10, 10);
            butNew.Name = "butNew";
            butNew.Padding = new Padding(10, 0, 0, 0);
            butNew.Size = new Size(130, 35);
            butNew.TabIndex = 0;
            butNew.Text = "New";
            butNew.UseVisualStyleBackColor = false;
            butNew.Click += butNew_Click;
            // 
            // CopyEnteredBSPCodetoolStripMenuItem
            // 
            CopyEnteredBSPCodetoolStripMenuItem.Name = "CopyEnteredBSPCodetoolStripMenuItem";
            CopyEnteredBSPCodetoolStripMenuItem.Size = new Size(199, 22);
            CopyEnteredBSPCodetoolStripMenuItem.Text = "Copy Entered BSP Code";
            CopyEnteredBSPCodetoolStripMenuItem.Click += CopyEnteredBSPCodetoolStripMenuItem_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1024, 609);
            Controls.Add(panResults);
            Controls.Add(butStart);
            Controls.Add(panel2);
            Controls.Add(label3);
            Controls.Add(labData);
            Controls.Add(butOpenData);
            Controls.Add(labInst);
            Controls.Add(butOpenInst);
            Controls.Add(panOpen);
            Controls.Add(label2);
            Controls.Add(panInstr);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Grid Reconcile";
            panResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            menuDGV.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panInstr;
        private Panel panOpen;
        private Label label2;
        private GRUI.GRButton butOpenInst;
        private Label labInst;
        private Label labData;
        private GRUI.GRButton butOpenData;
        private Panel panel2;
        private Label label3;
        private GRUI.GRButton butStart;
        private Panel panResults;
        private DataGridView dgvResults;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Panel panel4;
        private GRUI.GRButton butNew;
        private Panel topBarBord01;
        private GRUI.GRButton butShowAll;
        private GRUI.GRButton butShowDefault;
        private Panel panel1;
        private GRUI.GRButton butNoFilter;
        private GRUI.GRButton butFilterErrors;
        private Panel panel3;
        private GRUI.GRButton butExport;
        private GRUI.GRButton butAbout;
        private Panel panel8;
        private Label labStatus;
        private GRUI.GRButton butOpenInstructions;
        private GRUI.GRButton butOpenReceiptDetails;
        private GRUI.FEMenu menuDGV;
        private ToolStripMenuItem copyBSPCodeToolStripMenuItem;
        private ToolStripMenuItem copyCustomerNameToolStripMenuItem;
        private ToolStripMenuItem copyAmountToolStripMenuItem;
        private ToolStripMenuItem copyBankNameToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem copyReceiptNumberToolStripMenuItem;
        private ToolStripMenuItem copyEnteredAmountToolStripMenuItem;
        private ToolStripMenuItem copyEnteredBankToolStripMenuItem;
        private ToolStripMenuItem CopyEnteredBSPCodetoolStripMenuItem;
    }
}
