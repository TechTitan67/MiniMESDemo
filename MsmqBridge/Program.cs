using Newtonsoft.Json;
using System;
using System.Messaging;
using System.Net.Http;
using System.Text;
using MsmqBridge.Models; // <- use the model you added

/// <summary>
/// MSMQ to MES bridge
/// </summary>
namespace MsmqBridge
{
    internal class Program
    {
        private static readonly string QueuePath = @".\private$\testresults";
        private static readonly string MesEndpoint = "https://localhost:7034/testresults";

        static void Main(string[] args)
        {
            Console.WriteLine("[Bridge] Starting MSMQ → MES bridge...");

            // Ensure queue exists
            if (!MessageQueue.Exists(QueuePath))
            {
                MessageQueue.Create(QueuePath, transactional: false);
                Console.WriteLine($"[Bridge] Created queue: {QueuePath}");
            }

            using (var queue = new MessageQueue(QueuePath))
            using (var http = new HttpClient())
            {
                queue.Formatter = new XmlMessageFormatter(new Type[] { typeof(string) });

                Console.WriteLine("[Bridge] Waiting for messages...");

                while (true)
                {
                    try
                    {
                        // Block until a message arrives
                        var msg = queue.Receive();
                        var body = msg.Body as string;

                        Console.WriteLine("[Bridge] Received MSMQ message:");
                        Console.WriteLine(body);

                        // Deserialize JSON into TestResultMessage (from MsmqBridge.Models)
                        var testResult = JsonConvert.DeserializeObject<TestResultMessage>(body);

                        if (testResult == null)
                        {
                            Console.WriteLine("[Bridge] ERROR: Could not deserialize message.");
                            continue;
                        }

                        // POST to MES
                        var json = JsonConvert.SerializeObject(testResult);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var response = http.PostAsync(MesEndpoint, content).Result;

                        Console.WriteLine($"[Bridge] MES responded: {response.StatusCode}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("[Bridge] ERROR:");
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }
    }
}