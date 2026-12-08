namespace Hotel_Management_System
{
    partial class ClientForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtHost = new TextBox();
            txtPort = new TextBox();
            txtMessage = new TextBox();
            txtLog = new TextBox();
            btnConnect = new Button();
            btnSend = new Button();
            btnDisconnect = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // txtHost
            // 
            txtHost.Location = new Point(72, 45);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(264, 27);
            txtHost.TabIndex = 0;
            txtHost.Text = "127.0.0.1";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(72, 98);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(264, 27);
            txtPort.TabIndex = 1;
            txtPort.Text = "5000";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(410, 45);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(240, 80);
            txtMessage.TabIndex = 2;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(72, 236);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(578, 187);
            txtLog.TabIndex = 3;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.Green;
            btnConnect.FlatAppearance.BorderColor = Color.Green;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(72, 147);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(264, 29);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.Silver;
            btnSend.FlatAppearance.BorderColor = Color.Silver;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Location = new Point(410, 147);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(240, 29);
            btnSend.TabIndex = 5;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.Red;
            btnDisconnect.FlatAppearance.BorderColor = Color.Red;
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.ForeColor = Color.White;
            btnDisconnect.Location = new Point(72, 201);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(264, 29);
            btnDisconnect.TabIndex = 6;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = SystemColors.ButtonHighlight;
            lblStatus.Location = new Point(410, 201);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "label1";
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(22, 27, 38);
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnDisconnect);
            Controls.Add(btnSend);
            Controls.Add(btnConnect);
            Controls.Add(txtLog);
            Controls.Add(txtMessage);
            Controls.Add(txtPort);
            Controls.Add(txtHost);
            Name = "ClientForm";
            Text = "ClientForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHost;
        private TextBox txtPort;
        private TextBox txtMessage;
        private TextBox txtLog;
        private Button btnConnect;
        private Button btnSend;
        private Button btnDisconnect;
        private Label lblStatus;
    }
}