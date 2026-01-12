using System;
using System.Collections.Generic;

namespace MsmqBridge.Models
{
    public class TestResultMessage
    {
        public string FiberId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public Dictionary<string, string> Results { get; set; } = new Dictionary<string, string>();
        public bool Pass { get; set; }
        public string Bench { get; set; }
    }
}