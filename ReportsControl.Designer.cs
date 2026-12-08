namespace Hotel_Management_System
{
    partial class ReportsControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGenerate = new Button();
            btnCancel = new Button();
            btnImport = new Button();
            cmbReport = new ComboBox();
            bar = new ProgressBar();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.Green;
            btnGenerate.FlatAppearance.BorderColor = Color.Green;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Location = new Point(115, 122);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(176, 29);
            btnGenerate.TabIndex = 0;
            btnGenerate.Text = "Generate CSV";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.FlatAppearance.BorderColor = Color.Red;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(297, 122);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(164, 29);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnImport
            // 
            btnImport.BackColor = Color.Silver;
            btnImport.FlatAppearance.BorderColor = Color.Silver;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.Location = new Point(115, 176);
            btnImport.Name = "btnImport";
            btnImport.Size = new Size(346, 29);
            btnImport.TabIndex = 2;
            btnImport.Text = "Import from CSV";
            btnImport.UseVisualStyleBackColor = false;
            btnImport.Click += btnImport_Click;
            // 
            // cmbReport
            // 
            cmbReport.FormattingEnabled = true;
            cmbReport.Location = new Point(115, 75);
            cmbReport.Name = "cmbReport";
            cmbReport.Size = new Size(346, 28);
            cmbReport.TabIndex = 3;
            cmbReport.SelectedIndexChanged += cmbReport_SelectedIndexChanged;
            // 
            // bar
            // 
            bar.Location = new Point(116, 227);
            bar.Name = "bar";
            bar.Size = new Size(345, 29);
            bar.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = SystemColors.ButtonHighlight;
            lblStatus.Location = new Point(119, 274);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(118, 20);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Choose a report.";
            // 
            // ReportsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 27, 38);
            Controls.Add(lblStatus);
            Controls.Add(bar);
            Controls.Add(cmbReport);
            Controls.Add(btnImport);
            Controls.Add(btnCancel);
            Controls.Add(btnGenerate);
            Name = "ReportsControl";
            Size = new Size(689, 438);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private Button btnCancel;
        private Button btnImport;
        private ComboBox cmbReport;
        private ProgressBar bar;
        private Label lblStatus;
    }
}
