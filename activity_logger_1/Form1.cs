using System.Text.Json;

namespace activity_logger_1
{
    public partial class Form1 : Form
    {
        // ── Path helpers (carried over from previous activity) ────────────
        private readonly string appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ActivityLogger"
        );

        private string logFilePath;      // plain-text log  (previous activity)
        private string jsonFilePath;     // JSON log        (this activity)

        // Step 1 – The in-memory list of structured entries
        private List<WindowLogEntry> _entries = new();

        public Form1()
        {
            InitializeComponent();
            logFilePath = Path.Combine(appFolder, "activity_log.txt");
            jsonFilePath = Path.Combine(appFolder, "window_log.json");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Directory.CreateDirectory(appFolder);
            LoadPlainTextEntries();          // restore previous plain-text log
        }

        // ══════════════════════════════════════════════════════════════════
        //  PREVIOUS ACTIVITY – plain-text logging (unchanged)
        // ══════════════════════════════════════════════════════════════════

        private void LoadPlainTextEntries()
        {
            listBoxLog.Items.Clear();
            if (File.Exists(logFilePath))
            {
                string content = File.ReadAllText(logFilePath);
                string[] lines = content.Split(
                    new[] { Environment.NewLine, "\n" },
                    StringSplitOptions.RemoveEmptyEntries);
                foreach (string line in lines)
                    listBoxLog.Items.Add(line);
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            string activity = txtActivity.Text.Trim();
            if (string.IsNullOrWhiteSpace(activity))
            {
                MessageBox.Show("Please enter an activity before logging.",
                    "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string entry = $"[{timestamp}] {activity}";

            using (StreamWriter writer = new StreamWriter(logFilePath, append: true))
                writer.WriteLine(entry);

            listBoxLog.Items.Add(entry);
            listBoxLog.TopIndex = listBoxLog.Items.Count - 1;
            txtActivity.Clear();
            txtActivity.Focus();
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all log entries?",
                "Confirm Clear Log", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (File.Exists(logFilePath)) File.Delete(logFilePath);
                listBoxLog.Items.Clear();
            }
        }

        private void txtActivity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLog_Click(sender, EventArgs.Empty);
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  NEW ACTIVITY – JSON Serialize / Deserialize
        // ══════════════════════════════════════════════════════════════════

        // ── Step 2 – Build sample list and serialize with WriteIndented ───
        private void btnSerialize_Click(object sender, EventArgs e)
        {
            // Build a sample list of WindowLogEntry objects
            _entries = new List<WindowLogEntry>
            {
                new WindowLogEntry
                {
                    WindowTitle     = "Visual Studio 2022 – Form1.cs",
                    Timestamp       = DateTime.Now.AddMinutes(-30).ToString("yyyy-MM-dd HH:mm:ss"),
                    DurationSeconds = 1800
                },
                new WindowLogEntry
                {
                    WindowTitle     = "Google Chrome – Stack Overflow",
                    Timestamp       = DateTime.Now.AddMinutes(-15).ToString("yyyy-MM-dd HH:mm:ss"),
                    DurationSeconds = 900
                },
                new WindowLogEntry
                {
                    WindowTitle     = "Windows Explorer – ActivityLogger",
                    Timestamp       = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    DurationSeconds = 120
                }
            };

            // Serialize with WriteIndented = true for human-readable output
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_entries, options);

            // Display in the JSON preview TextBox
            txtJsonPreview.Text = json;
            lblStatus.Text = $"✅  Serialized {_entries.Count} entries to JSON.";
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(20, 120, 60);
        }

        // ── Step 3 – Write the JSON string to the app-data file path ─────
        private void btnWriteJson_Click(object sender, EventArgs e)
        {
            string json = txtJsonPreview.Text.Trim();
            if (string.IsNullOrWhiteSpace(json))
            {
                MessageBox.Show("Nothing to write – serialize first.",
                    "No JSON", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            File.WriteAllText(jsonFilePath, json);

            lblStatus.Text = $"✅  JSON written to:{Environment.NewLine}{jsonFilePath}";
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(20, 120, 60);
        }

        // ── Step 4 – Clear list, deserialize from file, show in ListBox ──
        private void btnDeserialize_Click(object sender, EventArgs e)
        {
            if (!File.Exists(jsonFilePath))
            {
                MessageBox.Show("JSON file not found. Serialize and Write first.",
                    "File Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string json = File.ReadAllText(jsonFilePath);

                // Step 4 – Catch JsonException for corrupt files (Step 5 also uses this)
                List<WindowLogEntry>? restored =
                    JsonSerializer.Deserialize<List<WindowLogEntry>>(json);

                // Clear the in-memory list then repopulate from deserialized data
                _entries.Clear();
                listBoxLog.Items.Clear();

                if (restored != null)
                {
                    foreach (WindowLogEntry entry in restored)
                    {
                        _entries.Add(entry);
                        listBoxLog.Items.Add(entry.ToString());
                    }
                }

                lblStatus.Text =
                    $"✅  Deserialized {_entries.Count} entries – " +
                    $"round-trip complete.";
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(20, 120, 60);
            }
            catch (JsonException ex)
            {
                // Step 5 – JsonException handler: display the error clearly
                lblStatus.Text = $"❌  JsonException: {ex.Message}";
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(160, 30, 30);

                MessageBox.Show(
                    $"Failed to deserialize the JSON file.\n\n" +
                    $"Reason: {ex.Message}\n\n" +
                    $"Path:   {ex.Path}\n" +
                    $"Line:   {ex.LineNumber}, Pos: {ex.BytePositionInLine}",
                    "JSON Parse Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ── Step 5 – Deliberately corrupt the file, then try to deserialize
        private void btnCorruptJson_Click(object sender, EventArgs e)
        {
            if (!File.Exists(jsonFilePath))
            {
                MessageBox.Show("JSON file not found. Serialize and Write first.",
                    "File Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Overwrite the file with intentionally invalid JSON
            File.WriteAllText(jsonFilePath,
                "{ \"WindowTitle\": \"Corrupt!\" MISSING_COLON_AND_BRACKET");

            lblStatus.Text = "⚠️  File corrupted. Click Deserialize to see the error.";
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(160, 100, 0);

            // Show the broken JSON in the preview box
            txtJsonPreview.Text = File.ReadAllText(jsonFilePath);
        }
    }
}

