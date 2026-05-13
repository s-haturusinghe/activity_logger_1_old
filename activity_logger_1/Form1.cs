namespace activity_logger_1
{
    public partial class Form1 : Form
    {
        // Step 1: Resolve the log file path using ApplicationData + Path.Combine
        private readonly string appFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ActivityLogger"
        );

        private string logFilePath;

        public Form1()
        {
            InitializeComponent();
            logFilePath = Path.Combine(appFolder, "activity_log.txt");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Step 2: Ensure the application folder exists on startup
            Directory.CreateDirectory(appFolder);

            // Step 4: Read all entries using File.Exists + File.ReadAllText
            LoadLogEntries();
        }

        private void LoadLogEntries()
        {
            listBoxLog.Items.Clear();

            if (File.Exists(logFilePath))
            {
                string content = File.ReadAllText(logFilePath);

                string[] lines = content.Split(
                    new[] { Environment.NewLine, "\n" },
                    StringSplitOptions.RemoveEmptyEntries
                );

                foreach (string line in lines)
                {
                    listBoxLog.Items.Add(line);
                }
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            string activity = txtActivity.Text.Trim();

            if (string.IsNullOrWhiteSpace(activity))
            {
                MessageBox.Show(
                    "Please enter an activity before logging.",
                    "Input Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Step 3: Write timestamped entry via StreamWriter(append: true) in a using block
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string entry = $"[{timestamp}] {activity}";

            using (StreamWriter writer = new StreamWriter(logFilePath, append: true))
            {
                writer.WriteLine(entry);
            }

            listBoxLog.Items.Add(entry);
            listBoxLog.TopIndex = listBoxLog.Items.Count - 1; // scroll to latest

            txtActivity.Clear();
            txtActivity.Focus();
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            // Step 5: Delete the file with File.Delete and empty the ListBox
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all log entries? This action cannot be undone.",
                "Confirm Clear Log",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (File.Exists(logFilePath))
                {
                    File.Delete(logFilePath);
                }

                listBoxLog.Items.Clear();
            }
        }

        private void txtActivity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // prevent ding sound
                btnLog_Click(sender, EventArgs.Empty);
            }
        }
    }
}
