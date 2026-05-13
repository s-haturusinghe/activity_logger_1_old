namespace activity_logger_1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblActivity = new Label();
            txtActivity = new TextBox();
            btnLog = new Button();
            lblLog = new Label();
            listBoxLog = new ListBox();
            btnClearLog = new Button();
            pnlTop = new Panel();
            pnlTop.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(18, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(215, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Activity Logger";
            // 
            // lblActivity
            // 
            lblActivity.AutoSize = true;
            lblActivity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblActivity.ForeColor = Color.FromArgb(40, 40, 40);
            lblActivity.Location = new Point(20, 86);
            lblActivity.Name = "lblActivity";
            lblActivity.Size = new Size(174, 23);
            lblActivity.TabIndex = 1;
            lblActivity.Text = "Activity Description:";
            // 
            // txtActivity
            // 
            txtActivity.BorderStyle = BorderStyle.FixedSingle;
            txtActivity.Font = new Font("Segoe UI", 10F);
            txtActivity.Location = new Point(20, 112);
            txtActivity.Name = "txtActivity";
            txtActivity.PlaceholderText = "e.g. Completed lab exercise 3...";
            txtActivity.Size = new Size(420, 30);
            txtActivity.TabIndex = 2;
            txtActivity.KeyDown += txtActivity_KeyDown;
            // 
            // btnLog
            // 
            btnLog.BackColor = Color.FromArgb(30, 130, 76);
            btnLog.Cursor = Cursors.Hand;
            btnLog.FlatAppearance.BorderSize = 0;
            btnLog.FlatStyle = FlatStyle.Flat;
            btnLog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLog.ForeColor = Color.White;
            btnLog.Location = new Point(452, 109);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(90, 32);
            btnLog.TabIndex = 3;
            btnLog.Text = "Log Entry";
            btnLog.UseVisualStyleBackColor = false;
            btnLog.Click += btnLog_Click;
            // 
            // lblLog
            // 
            lblLog.AutoSize = true;
            lblLog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLog.ForeColor = Color.FromArgb(40, 40, 40);
            lblLog.Location = new Point(20, 163);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(104, 23);
            lblLog.TabIndex = 4;
            lblLog.Text = "Log Entries:";
            // 
            // listBoxLog
            // 
            listBoxLog.BackColor = Color.FromArgb(245, 248, 252);
            listBoxLog.BorderStyle = BorderStyle.FixedSingle;
            listBoxLog.Font = new Font("Consolas", 9F);
            listBoxLog.FormattingEnabled = true;
            listBoxLog.Location = new Point(20, 187);
            listBoxLog.Name = "listBoxLog";
            listBoxLog.Size = new Size(522, 272);
            listBoxLog.TabIndex = 5;
            // 
            // btnClearLog
            // 
            btnClearLog.BackColor = Color.FromArgb(180, 50, 50);
            btnClearLog.Cursor = Cursors.Hand;
            btnClearLog.FlatAppearance.BorderSize = 0;
            btnClearLog.FlatStyle = FlatStyle.Flat;
            btnClearLog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearLog.ForeColor = Color.White;
            btnClearLog.Location = new Point(20, 493);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(120, 36);
            btnClearLog.TabIndex = 6;
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = false;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(30, 80, 120);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(562, 63);
            pnlTop.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(562, 549);
            Controls.Add(pnlTop);
            Controls.Add(lblActivity);
            Controls.Add(txtActivity);
            Controls.Add(btnLog);
            Controls.Add(lblLog);
            Controls.Add(listBoxLog);
            Controls.Add(btnClearLog);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Activity Logger";
            Load += Form1_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.TextBox txtActivity;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ListBox listBoxLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.Panel pnlTop;
    }
}
