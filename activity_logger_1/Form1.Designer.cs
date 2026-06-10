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
            // ── Declare controls ──────────────────────────────────────────
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            // Previous activity controls
            this.lblActivity = new System.Windows.Forms.Label();
            this.txtActivity = new System.Windows.Forms.TextBox();
            this.btnLog = new System.Windows.Forms.Button();
            this.lblLog = new System.Windows.Forms.Label();
            this.listBoxLog = new System.Windows.Forms.ListBox();
            this.btnClearLog = new System.Windows.Forms.Button();

            // Separator
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.lblJsonSection = new System.Windows.Forms.Label();

            // JSON activity controls
            this.btnSerialize = new System.Windows.Forms.Button();
            this.btnWriteJson = new System.Windows.Forms.Button();
            this.btnDeserialize = new System.Windows.Forms.Button();
            this.btnCorruptJson = new System.Windows.Forms.Button();
            this.lblJsonPreview = new System.Windows.Forms.Label();
            this.txtJsonPreview = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();

            this.pnlTop.SuspendLayout();
            this.SuspendLayout();

            // ── pnlTop ────────────────────────────────────────────────────
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(30, 80, 120);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(780, 58);
            this.pnlTop.Controls.Add(this.lblTitle);

            // ── lblTitle ──────────────────────────────────────────────────
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTitle.Text = "📋  Activity Logger  –  JSON Serialize / Deserialize";

            // ══ PREVIOUS ACTIVITY ════════════════════════════════════════

            // ── lblActivity ───────────────────────────────────────────────
            this.lblActivity.AutoSize = true;
            this.lblActivity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActivity.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.lblActivity.Location = new System.Drawing.Point(16, 74);
            this.lblActivity.Text = "Activity Description:";

            // ── txtActivity ───────────────────────────────────────────────
            this.txtActivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtActivity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtActivity.Location = new System.Drawing.Point(16, 95);
            this.txtActivity.PlaceholderText = "Enter activity then press Enter or click Log Entry…";
            this.txtActivity.Size = new System.Drawing.Size(560, 25);
            this.txtActivity.TabIndex = 1;
            this.txtActivity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtActivity_KeyDown);

            // ── btnLog ────────────────────────────────────────────────────
            this.btnLog.BackColor = System.Drawing.Color.FromArgb(30, 130, 76);
            this.btnLog.FlatAppearance.BorderSize = 0;
            this.btnLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLog.ForeColor = System.Drawing.Color.White;
            this.btnLog.Location = new System.Drawing.Point(584, 93);
            this.btnLog.Size = new System.Drawing.Size(88, 28);
            this.btnLog.TabIndex = 2;
            this.btnLog.Text = "Log Entry";
            this.btnLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLog.UseVisualStyleBackColor = false;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);

            // ── lblLog ────────────────────────────────────────────────────
            this.lblLog.AutoSize = true;
            this.lblLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLog.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.lblLog.Location = new System.Drawing.Point(16, 132);
            this.lblLog.Text = "Plain-text Log  /  Deserialized Entries:";

            // ── listBoxLog ────────────────────────────────────────────────
            this.listBoxLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBoxLog.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.listBoxLog.FormattingEnabled = true;
            this.listBoxLog.ItemHeight = 17;
            this.listBoxLog.Location = new System.Drawing.Point(16, 152);
            this.listBoxLog.Size = new System.Drawing.Size(656, 119);
            this.listBoxLog.TabIndex = 3;
            this.listBoxLog.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);

            // ── btnClearLog ───────────────────────────────────────────────
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(180, 50, 50);
            this.btnClearLog.FlatAppearance.BorderSize = 0;
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearLog.ForeColor = System.Drawing.Color.White;
            this.btnClearLog.Location = new System.Drawing.Point(680, 152);
            this.btnClearLog.Size = new System.Drawing.Size(86, 28);
            this.btnClearLog.TabIndex = 4;
            this.btnClearLog.Text = "🗑 Clear";
            this.btnClearLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);

            // ══ SEPARATOR ════════════════════════════════════════════════

            // ── pnlSeparator ──────────────────────────────────────────────
            this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(200, 210, 225);
            this.pnlSeparator.Location = new System.Drawing.Point(16, 282);
            this.pnlSeparator.Size = new System.Drawing.Size(750, 2);

            // ── lblJsonSection ────────────────────────────────────────────
            this.lblJsonSection.AutoSize = true;
            this.lblJsonSection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblJsonSection.ForeColor = System.Drawing.Color.FromArgb(30, 80, 120);
            this.lblJsonSection.Location = new System.Drawing.Point(16, 292);
            this.lblJsonSection.Text = "JSON Serialize / Deserialize  (System.Text.Json)";

            // ══ JSON ACTIVITY BUTTONS ════════════════════════════════════

            // ── btnSerialize ──────────────────────────────────────────────
            this.btnSerialize.BackColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.btnSerialize.FlatAppearance.BorderSize = 0;
            this.btnSerialize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSerialize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSerialize.ForeColor = System.Drawing.Color.White;
            this.btnSerialize.Location = new System.Drawing.Point(16, 316);
            this.btnSerialize.Size = new System.Drawing.Size(156, 30);
            this.btnSerialize.TabIndex = 5;
            this.btnSerialize.Text = "① Serialize List → JSON";
            this.btnSerialize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSerialize.UseVisualStyleBackColor = false;
            this.btnSerialize.Click += new System.EventHandler(this.btnSerialize_Click);

            // ── btnWriteJson ──────────────────────────────────────────────
            this.btnWriteJson.BackColor = System.Drawing.Color.FromArgb(90, 50, 160);
            this.btnWriteJson.FlatAppearance.BorderSize = 0;
            this.btnWriteJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWriteJson.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnWriteJson.ForeColor = System.Drawing.Color.White;
            this.btnWriteJson.Location = new System.Drawing.Point(180, 316);
            this.btnWriteJson.Size = new System.Drawing.Size(156, 30);
            this.btnWriteJson.TabIndex = 6;
            this.btnWriteJson.Text = "② Write JSON to File";
            this.btnWriteJson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWriteJson.UseVisualStyleBackColor = false;
            this.btnWriteJson.Click += new System.EventHandler(this.btnWriteJson_Click);

            // ── btnDeserialize ────────────────────────────────────────────
            this.btnDeserialize.BackColor = System.Drawing.Color.FromArgb(20, 110, 80);
            this.btnDeserialize.FlatAppearance.BorderSize = 0;
            this.btnDeserialize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeserialize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeserialize.ForeColor = System.Drawing.Color.White;
            this.btnDeserialize.Location = new System.Drawing.Point(344, 316);
            this.btnDeserialize.Size = new System.Drawing.Size(170, 30);
            this.btnDeserialize.TabIndex = 7;
            this.btnDeserialize.Text = "③ Deserialize → ListBox";
            this.btnDeserialize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeserialize.UseVisualStyleBackColor = false;
            this.btnDeserialize.Click += new System.EventHandler(this.btnDeserialize_Click);

            // ── btnCorruptJson ────────────────────────────────────────────
            this.btnCorruptJson.BackColor = System.Drawing.Color.FromArgb(160, 80, 10);
            this.btnCorruptJson.FlatAppearance.BorderSize = 0;
            this.btnCorruptJson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCorruptJson.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCorruptJson.ForeColor = System.Drawing.Color.White;
            this.btnCorruptJson.Location = new System.Drawing.Point(522, 316);
            this.btnCorruptJson.Size = new System.Drawing.Size(170, 30);
            this.btnCorruptJson.TabIndex = 8;
            this.btnCorruptJson.Text = "④ Corrupt File (Step 5)";
            this.btnCorruptJson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCorruptJson.UseVisualStyleBackColor = false;
            this.btnCorruptJson.Click += new System.EventHandler(this.btnCorruptJson_Click);

            // ── lblJsonPreview ────────────────────────────────────────────
            this.lblJsonPreview.AutoSize = true;
            this.lblJsonPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblJsonPreview.ForeColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.lblJsonPreview.Location = new System.Drawing.Point(16, 358);
            this.lblJsonPreview.Text = "JSON Preview  (WriteIndented output):";

            // ── txtJsonPreview ────────────────────────────────────────────
            this.txtJsonPreview.BackColor = System.Drawing.Color.FromArgb(28, 32, 40);
            this.txtJsonPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJsonPreview.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtJsonPreview.ForeColor = System.Drawing.Color.FromArgb(180, 220, 170);
            this.txtJsonPreview.Location = new System.Drawing.Point(16, 378);
            this.txtJsonPreview.Multiline = true;
            this.txtJsonPreview.ReadOnly = false;       // editable so students can manually corrupt too
            this.txtJsonPreview.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtJsonPreview.Size = new System.Drawing.Size(750, 190);
            this.txtJsonPreview.TabIndex = 9;

            // ── lblStatus ─────────────────────────────────────────────────
            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblStatus.Location = new System.Drawing.Point(16, 576);
            this.lblStatus.Size = new System.Drawing.Size(750, 36);
            this.lblStatus.Text = "Ready – click ① to begin the serialize / deserialize cycle.";

            // ══ FORM ═════════════════════════════════════════════════════

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(784, 621);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Activity Logger – JSON Serialize / Deserialize";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.pnlTop,
                this.lblActivity,
                this.txtActivity,
                this.btnLog,
                this.lblLog,
                this.listBoxLog,
                this.btnClearLog,
                this.pnlSeparator,
                this.lblJsonSection,
                this.btnSerialize,
                this.btnWriteJson,
                this.btnDeserialize,
                this.btnCorruptJson,
                this.lblJsonPreview,
                this.txtJsonPreview,
                this.lblStatus
            });

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Previous activity controls
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.TextBox txtActivity;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.ListBox listBoxLog;
        private System.Windows.Forms.Button btnClearLog;

        // Separator
        private System.Windows.Forms.Panel pnlSeparator;
        private System.Windows.Forms.Label lblJsonSection;

        // JSON activity controls
        private System.Windows.Forms.Button btnSerialize;
        private System.Windows.Forms.Button btnWriteJson;
        private System.Windows.Forms.Button btnDeserialize;
        private System.Windows.Forms.Button btnCorruptJson;
        private System.Windows.Forms.Label lblJsonPreview;
        private System.Windows.Forms.TextBox txtJsonPreview;
        private System.Windows.Forms.Label lblStatus;
    }
}
