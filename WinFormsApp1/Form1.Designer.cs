namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlInputs;
        private System.Windows.Forms.Label lblPresetVessel;
        private System.Windows.Forms.ComboBox cmbPresetVessel;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown numCapacity;
        private System.Windows.Forms.Label lblPresetSolution;
        private System.Windows.Forms.ComboBox cmbPresetSolution;
        private System.Windows.Forms.Label lblPercentage;
        private System.Windows.Forms.NumericUpDown numPercentage;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown numCount;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label lblResHeader;
        private System.Windows.Forms.Label lblTotalVolumeTitle;
        private System.Windows.Forms.Label lblTotalVolumeValue;
        private System.Windows.Forms.Label lblPureSubstanceTitle;
        private System.Windows.Forms.Label lblPureSubstanceValue;
        private System.Windows.Forms.Label lblError;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            pnlInputs = new Panel();
            lblPresetVessel = new Label();
            cmbPresetVessel = new ComboBox();
            lblCapacity = new Label();
            numCapacity = new NumericUpDown();
            lblPresetSolution = new Label();
            cmbPresetSolution = new ComboBox();
            lblPercentage = new Label();
            numPercentage = new NumericUpDown();
            lblCount = new Label();
            numCount = new NumericUpDown();
            btnCalculate = new Button();
            btnReset = new Button();
            pnlResults = new Panel();
            lblResHeader = new Label();
            lblTotalVolumeTitle = new Label();
            lblTotalVolumeValue = new Label();
            lblPureSubstanceTitle = new Label();
            lblPureSubstanceValue = new Label();
            lblError = new Label();
            pnlInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPercentage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            pnlResults.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(56, 189, 248);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(355, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\U0001f9ea Kalkulator Substancji Czynnej";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(28, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(393, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Obliczanie całkowitej objętości oraz czystej substancji w roztworze";
            // 
            // pnlInputs
            // 
            pnlInputs.BackColor = Color.FromArgb(30, 41, 59);
            pnlInputs.Controls.Add(lblPresetVessel);
            pnlInputs.Controls.Add(cmbPresetVessel);
            pnlInputs.Controls.Add(lblCapacity);
            pnlInputs.Controls.Add(numCapacity);
            pnlInputs.Controls.Add(lblPresetSolution);
            pnlInputs.Controls.Add(cmbPresetSolution);
            pnlInputs.Controls.Add(lblPercentage);
            pnlInputs.Controls.Add(numPercentage);
            pnlInputs.Controls.Add(lblCount);
            pnlInputs.Controls.Add(numCount);
            pnlInputs.Location = new Point(26, 85);
            pnlInputs.Name = "pnlInputs";
            pnlInputs.Size = new Size(430, 275);
            pnlInputs.TabIndex = 2;
            // 
            // lblPresetVessel
            // 
            lblPresetVessel.AutoSize = true;
            lblPresetVessel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPresetVessel.ForeColor = Color.FromArgb(203, 213, 225);
            lblPresetVessel.Location = new Point(18, 16);
            lblPresetVessel.Name = "lblPresetVessel";
            lblPresetVessel.Size = new Size(178, 15);
            lblPresetVessel.TabIndex = 0;
            lblPresetVessel.Text = "Typowe naczynie (opcjonalnie):";
            // 
            // cmbPresetVessel
            // 
            cmbPresetVessel.BackColor = Color.FromArgb(51, 65, 85);
            cmbPresetVessel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPresetVessel.FlatStyle = FlatStyle.Flat;
            cmbPresetVessel.Font = new Font("Segoe UI", 10F);
            cmbPresetVessel.ForeColor = Color.White;
            cmbPresetVessel.Location = new Point(18, 38);
            cmbPresetVessel.Name = "cmbPresetVessel";
            cmbPresetVessel.Size = new Size(230, 25);
            cmbPresetVessel.TabIndex = 1;
            // 
            // lblCapacity
            // 
            lblCapacity.AutoSize = true;
            lblCapacity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCapacity.ForeColor = Color.FromArgb(203, 213, 225);
            lblCapacity.Location = new Point(265, 16);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(95, 15);
            lblCapacity.TabIndex = 2;
            lblCapacity.Text = "Pojemność [ml]:";
            // 
            // numCapacity
            // 
            numCapacity.BackColor = Color.FromArgb(51, 65, 85);
            numCapacity.BorderStyle = BorderStyle.FixedSingle;
            numCapacity.DecimalPlaces = 1;
            numCapacity.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            numCapacity.ForeColor = Color.White;
            numCapacity.Location = new Point(265, 38);
            numCapacity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(145, 26);
            numCapacity.TabIndex = 3;
            numCapacity.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblPresetSolution
            // 
            lblPresetSolution.AutoSize = true;
            lblPresetSolution.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPresetSolution.ForeColor = Color.FromArgb(203, 213, 225);
            lblPresetSolution.Location = new Point(18, 86);
            lblPresetSolution.Name = "lblPresetSolution";
            lblPresetSolution.Size = new Size(174, 15);
            lblPresetSolution.TabIndex = 4;
            lblPresetSolution.Text = "Typowy roztwór (opcjonalnie):";
            // 
            // cmbPresetSolution
            // 
            cmbPresetSolution.BackColor = Color.FromArgb(51, 65, 85);
            cmbPresetSolution.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPresetSolution.FlatStyle = FlatStyle.Flat;
            cmbPresetSolution.Font = new Font("Segoe UI", 10F);
            cmbPresetSolution.ForeColor = Color.White;
            cmbPresetSolution.Location = new Point(18, 108);
            cmbPresetSolution.Name = "cmbPresetSolution";
            cmbPresetSolution.Size = new Size(230, 25);
            cmbPresetSolution.TabIndex = 5;
            // 
            // lblPercentage
            // 
            lblPercentage.AutoSize = true;
            lblPercentage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPercentage.ForeColor = Color.FromArgb(203, 213, 225);
            lblPercentage.Location = new Point(265, 86);
            lblPercentage.Name = "lblPercentage";
            lblPercentage.Size = new Size(88, 15);
            lblPercentage.TabIndex = 6;
            lblPercentage.Text = "Zawartość [%]:";
            // 
            // numPercentage
            // 
            numPercentage.BackColor = Color.FromArgb(51, 65, 85);
            numPercentage.BorderStyle = BorderStyle.FixedSingle;
            numPercentage.DecimalPlaces = 2;
            numPercentage.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            numPercentage.ForeColor = Color.White;
            numPercentage.Location = new Point(265, 108);
            numPercentage.Name = "numPercentage";
            numPercentage.Size = new Size(145, 26);
            numPercentage.TabIndex = 7;
            numPercentage.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCount.ForeColor = Color.FromArgb(203, 213, 225);
            lblCount.Location = new Point(18, 165);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(167, 17);
            lblCount.TabIndex = 8;
            lblCount.Text = "Liczba sztuk naczyń [szt.]:";
            // 
            // numCount
            // 
            numCount.BackColor = Color.FromArgb(51, 65, 85);
            numCount.BorderStyle = BorderStyle.FixedSingle;
            numCount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            numCount.ForeColor = Color.White;
            numCount.Location = new Point(18, 190);
            numCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(392, 27);
            numCount.TabIndex = 9;
            numCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(14, 165, 233);
            btnCalculate.Cursor = Cursors.Hand;
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(26, 375);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(295, 42);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "OBLICZ WYNIK";
            btnCalculate.UseVisualStyleBackColor = false;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(51, 65, 85);
            btnReset.Cursor = Cursors.Hand;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReset.ForeColor = Color.FromArgb(203, 213, 225);
            btnReset.Location = new Point(331, 375);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(125, 42);
            btnReset.TabIndex = 4;
            btnReset.Text = "Wyczyść";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // pnlResults
            // 
            pnlResults.BackColor = Color.FromArgb(30, 41, 59);
            pnlResults.Controls.Add(lblResHeader);
            pnlResults.Controls.Add(lblTotalVolumeTitle);
            pnlResults.Controls.Add(lblTotalVolumeValue);
            pnlResults.Controls.Add(lblPureSubstanceTitle);
            pnlResults.Controls.Add(lblPureSubstanceValue);
            pnlResults.Location = new Point(26, 432);
            pnlResults.Name = "pnlResults";
            pnlResults.Size = new Size(430, 130);
            pnlResults.TabIndex = 5;
            // 
            // lblResHeader
            // 
            lblResHeader.AutoSize = true;
            lblResHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResHeader.ForeColor = Color.FromArgb(148, 163, 184);
            lblResHeader.Location = new Point(18, 12);
            lblResHeader.Name = "lblResHeader";
            lblResHeader.Size = new Size(110, 15);
            lblResHeader.TabIndex = 0;
            lblResHeader.Text = "WYNIKI OBLICZEŃ";
            // 
            // lblTotalVolumeTitle
            // 
            lblTotalVolumeTitle.AutoSize = true;
            lblTotalVolumeTitle.Font = new Font("Segoe UI", 10F);
            lblTotalVolumeTitle.ForeColor = Color.FromArgb(226, 232, 240);
            lblTotalVolumeTitle.Location = new Point(18, 45);
            lblTotalVolumeTitle.Name = "lblTotalVolumeTitle";
            lblTotalVolumeTitle.Size = new Size(147, 19);
            lblTotalVolumeTitle.TabIndex = 1;
            lblTotalVolumeTitle.Text = "Łączna objętość płynu:";
            // 
            // lblTotalVolumeValue
            // 
            lblTotalVolumeValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalVolumeValue.ForeColor = Color.FromArgb(56, 189, 248);
            lblTotalVolumeValue.Location = new Point(210, 42);
            lblTotalVolumeValue.Name = "lblTotalVolumeValue";
            lblTotalVolumeValue.Size = new Size(200, 25);
            lblTotalVolumeValue.TabIndex = 2;
            lblTotalVolumeValue.Text = "0.00 ml";
            lblTotalVolumeValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPureSubstanceTitle
            // 
            lblPureSubstanceTitle.AutoSize = true;
            lblPureSubstanceTitle.Font = new Font("Segoe UI", 10F);
            lblPureSubstanceTitle.ForeColor = Color.FromArgb(226, 232, 240);
            lblPureSubstanceTitle.Location = new Point(18, 85);
            lblPureSubstanceTitle.Name = "lblPureSubstanceTitle";
            lblPureSubstanceTitle.Size = new Size(166, 19);
            lblPureSubstanceTitle.TabIndex = 3;
            lblPureSubstanceTitle.Text = "Czysta substancja czynna:";
            // 
            // lblPureSubstanceValue
            // 
            lblPureSubstanceValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPureSubstanceValue.ForeColor = Color.FromArgb(52, 211, 153);
            lblPureSubstanceValue.Location = new Point(210, 81);
            lblPureSubstanceValue.Name = "lblPureSubstanceValue";
            lblPureSubstanceValue.Size = new Size(200, 28);
            lblPureSubstanceValue.TabIndex = 4;
            lblPureSubstanceValue.Text = "0.00 ml";
            lblPureSubstanceValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(248, 113, 113);
            lblError.Location = new Point(26, 568);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 15);
            lblError.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(482, 595);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlInputs);
            Controls.Add(btnCalculate);
            Controls.Add(btnReset);
            Controls.Add(pnlResults);
            Controls.Add(lblError);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kalkulator Roztworów — Zadanie 3";
            Load += Form1_Load_1;
            pnlInputs.ResumeLayout(false);
            pnlInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPercentage).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            pnlResults.ResumeLayout(false);
            pnlResults.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}