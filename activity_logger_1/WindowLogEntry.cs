using System;
using System.Collections.Generic;
using System.Text;

namespace activity_logger_1
{
    internal class WindowLogEntry
    {
        public string WindowTitle { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
        public int DurationSeconds { get; set; }

        /// <summary>Convenience display string shown in the ListBox.</summary>
        public override string ToString() =>
            $"[{Timestamp}]  {WindowTitle}  ({DurationSeconds}s)";
    }
}

