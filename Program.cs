using System.Text.Json;

// QuickSheet Rate Extension — freelance hourly rate calculator
// Usage: rate: 120000 (target annual income)
// Optional: rate: 120000, 0.70, 30 (income, billable%, tax%)
// Protocol: JSON-lines on stdin/stdout

var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

// Register
var register = new { type = "register", prefix = "rate", name = "Hourly Rate Calculator", version = "1.0.0" };
Console.WriteLine(JsonSerializer.Serialize(register, options));
Console.Out.Flush();

while (Console.ReadLine() is { } line)
{
    if (string.IsNullOrWhiteSpace(line)) continue;
    try
    {
        using var doc = JsonDocument.Parse(line);
        var root = doc.RootElement;
        string msgType = root.GetProperty("type").GetString() ?? "";
        if (msgType == "activate")
        {
            string id = root.GetProperty("id").GetString() ?? "";
            var parms = root.GetProperty("params");
            HandleActivate(id, parms, options);
        }
    }
    catch { }
}

static void HandleActivate(string id, JsonElement parms, JsonSerializerOptions options)
{
    string[] args = new string[parms.GetArrayLength()];
    for (int i = 0; i < args.Length; i++)
        args[i] = parms[i].GetString()?.Trim() ?? "";

    if (args.Length < 1 || !double.TryParse(args[0], out double targetIncome) || targetIncome <= 0)
    {
        SendError(id, "Usage: rate: targetAnnualIncome [, billablePct, taxPct]", options);
        return;
    }

    // Defaults: 70% billable time, 30% effective tax rate
    double billablePct = 0.70;
    double taxPct = 0.30;

    if (args.Length >= 2 && double.TryParse(args[1], out double bp))
        billablePct = bp > 1 ? bp / 100.0 : bp; // accept 70 or 0.70
    if (args.Length >= 3 && double.TryParse(args[2], out double tp))
        taxPct = tp > 1 ? tp / 100.0 : tp;

    // Clamp to reasonable ranges
    billablePct = Math.Clamp(billablePct, 0.10, 1.0);
    taxPct = Math.Clamp(taxPct, 0.0, 0.80);

    // Calculate minimum hourly rate
    // Formula: need to earn enough in billable hours to cover taxes + benefits + non-billable time
    double weeksPerYear = 50; // 2 weeks vacation
    double hoursPerWeek = 40;
    double billableHours = weeksPerYear * hoursPerWeek * billablePct;
    double grossNeeded = targetIncome / (1.0 - taxPct); // pre-tax income needed
    double benefitsOverhead = 1.15; // health insurance, retirement, etc. (~15%)
    double totalNeeded = grossNeeded * benefitsOverhead;
    double hourlyRate = totalNeeded / billableHours;

    // Also show effective take-home per hour
    double effectiveHourly = targetIncome / billableHours;

    // Monthly breakdown
    double monthlyGross = totalNeeded / 12;
    double monthlyNet = targetIncome / 12;

    // Build output cells
    var cells = new List<object>
    {
        new { r = 0, c = 0, v = $"💰 Rate Calculator" },
        new { r = 0, c = 1, v = $"Target: ${targetIncome:N0}/yr" },
        new { r = 1, c = 0, v = $"Min Rate: ${hourlyRate:N0}/hr" },
        new { r = 1, c = 1, v = $"Take-home: ${effectiveHourly:N0}/hr" },
        new { r = 2, c = 0, v = $"Billable: {billablePct*100:N0}% ({billableHours:N0}h/yr)" },
        new { r = 2, c = 1, v = $"Tax: {taxPct*100:N0}% + 15% benefits" },
        new { r = 3, c = 0, v = $"Mo gross: ${monthlyGross:N0}" },
        new { r = 3, c = 1, v = $"Mo net: ${monthlyNet:N0}" }
    };

    var response = new { type = "write", id, cells };
    Console.WriteLine(JsonSerializer.Serialize(response, options));
    Console.Out.Flush();
}

static void SendError(string id, string msg, JsonSerializerOptions options)
{
    var cells = new object[] { new { r = 0, c = 0, v = $"⚠️ {msg}" } };
    var response = new { type = "write", id, cells };
    Console.WriteLine(JsonSerializer.Serialize(response, options));
    Console.Out.Flush();
}
