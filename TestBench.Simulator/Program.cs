using System;
using System.Collections.Generic;
using System.Messaging;
using Newtonsoft.Json;

namespace TestBench.Simulator
{
    class Program
    {
        static void Main(string[] args)
        {
            const string queuePath = @".\private$\testresults";

            // Create the queue if it doesn't exist
            if (!MessageQueue.Exists(queuePath))
            {
                MessageQueue.Create(queuePath);
                Console.WriteLine("Queue created: " + queuePath);
            }

            var queue = new MessageQueue(queuePath);

            // Generate randomized test results
            var rnd = new Random();

            // Create realistic measurement values
            var results = new Dictionary<string, object>
            {
                ["InsertionLoss"] = Math.Round(rnd.NextDouble() * 0.5 + 0.1, 3),   // 0.1–0.6 dB
                ["ReturnLoss"] = Math.Round(rnd.NextDouble() * 10 + 40, 2),       // 40–50 dB
                ["Continuity"] = rnd.Next(0, 2) == 1,                             // true/false
                ["Temperature"] = Math.Round(rnd.NextDouble() * 5 + 20, 1)        // 20–25 °C
            };

            // Simple pass/fail rule
            bool pass =
                (double)results["InsertionLoss"] < 0.5 &&
                (double)results["ReturnLoss"] > 42 &&
                (bool)results["Continuity"] == true;

            // Build final test result payload
            var testResult = new
            {
                FiberId = $"FIB-{rnd.Next(1, 999):D3}",
                Timestamp = DateTime.UtcNow,
                Bench = "Bench-1",
                Results = results,
                Pass = pass
            };

            // Serialize using Newtonsoft.Json
            string json = JsonConvert.SerializeObject(testResult);

            // For demonstration, print the JSON to console
            Console.WriteLine(JsonConvert.SerializeObject(testResult));

            // Send JSON string to MSMQ
            queue.Send(json);
            Console.WriteLine("Test result sent to MSMQ.");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
