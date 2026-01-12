using Mes.WebApi.Models;
using MES.WebApi.Models;
using System.Text.Json;
using System.Linq;

namespace Mes.WebApi.Services;

public class TestOrderStore
{
    // In-memory storage for current test orders
    private readonly Dictionary<string, TestOrder> _orders = new();

    // In-memory storage for test history
    private readonly List<TestResultMessage> _history = new();

    // File path for persisting history
    private const string FilePath = "testhistory.json";

    // Retrieve real-time current state
    public IEnumerable<TestOrder> GetAll() => _orders.Values;

    // Retrieve full historical list
    public IReadOnlyList<TestResultMessage> GetHistory() => _history;

    // Retrieve list of benches observed in history
    public IEnumerable<string> GetBenches()
    {
        return _history
            .Where(h => !string.IsNullOrWhiteSpace(h.Bench))
            .Select(h => h.Bench!)
            .Distinct()
            .OrderBy(b => b);
    }

    // Apply new test result
    public void ApplyTestResult(TestResultMessage msg)
    {
        string fiberId = msg.FiberId;

        // Create order if it doesn't exist
        if (!_orders.TryGetValue(fiberId, out var order))
        {
            order = new TestOrder
            {
                FiberId = fiberId,
                Status = "Pending"
            };

            _orders[fiberId] = order;
        }

        // Update latest result
        order.LatestResult = msg;

        // Update status based on pass/fail
        if (msg.Pass)
        {
            order.Status = "Completed";
            order.CompletedAt = DateTime.UtcNow;
        }
        else
        {
            order.Status = "Failed";
            order.CompletedAt = null;
        }

        // Add to history
        _history.Add(msg);

        // Persist history
        Save();
    }

    // Save history to disk
    public void Save()
    {
        var json = JsonSerializer.Serialize(_history, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(FilePath, json);
    }

    // Load history from disk at startup
    public void Load()
    {
        if (File.Exists(FilePath))
        {
            var json = File.ReadAllText(FilePath);
            var items = JsonSerializer.Deserialize<List<TestResultMessage>>(json);
            if (items != null)
            {
                _history.Clear();
                _history.AddRange(items);
            }
        }
    }
}
