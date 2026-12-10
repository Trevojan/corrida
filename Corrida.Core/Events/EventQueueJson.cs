using System.Text;
using System.Text.Json;
using Corrida.Core.Domain;

namespace Corrida.Core.Events;

public sealed class EventQueueFormatException : FormatException
{
    public EventQueueFormatException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

public static class EventQueueJson
{
    public const int FormatVersion = 1;

    private static readonly string[] RootProperties = ["version", "events"];
    private static readonly string[] EventProperties = ["kind", "from", "to", "target", "intensity", "windDirection"];
    private static readonly string[] CellProperties = ["lap", "cell"];

    public static string Serialize(IReadOnlyList<RaceEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true }))
        {
            writer.WriteStartObject();
            writer.WriteNumber("version", FormatVersion);
            writer.WriteStartArray("events");
            foreach (var raceEvent in events)
            {
                WriteEvent(writer, raceEvent ?? throw new ArgumentException("The event list contains a null entry.", nameof(events)));
            }

            writer.WriteEndArray();
            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    public static IReadOnlyList<RaceEvent> Deserialize(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        using var document = ParseDocument(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            throw Malformed("The event queue must be a JSON object.");
        }

        RequireKnownProperties(root, string.Empty, RootProperties);

        var version = IntegerAt(Require(root, string.Empty, "version"), "version");
        if (version != FormatVersion)
        {
            throw Malformed($"version: unsupported version {version}; expected {FormatVersion}.");
        }

        var events = Require(root, string.Empty, "events");
        if (events.ValueKind != JsonValueKind.Array)
        {
            throw Malformed("events: must be a JSON array.");
        }

        var result = new List<RaceEvent>(events.GetArrayLength());
        var index = 0;
        foreach (var element in events.EnumerateArray())
        {
            result.Add(ReadEvent(element, index));
            index++;
        }

        return result;
    }

    public static void Save(string path, IReadOnlyList<RaceEvent> events)
    {
        ArgumentNullException.ThrowIfNull(path);

        File.WriteAllText(path, Serialize(events));
    }

    public static IReadOnlyList<RaceEvent> Load(string path)
    {
        ArgumentNullException.ThrowIfNull(path);

        return Deserialize(File.ReadAllText(path));
    }

    private static void WriteEvent(Utf8JsonWriter writer, RaceEvent raceEvent)
    {
        writer.WriteStartObject();
        writer.WriteString("kind", KindName(raceEvent.Kind));
        WriteCell(writer, "from", raceEvent.Range.From);
        WriteCell(writer, "to", raceEvent.Range.To);

        if (raceEvent.Target is { } target)
        {
            writer.WriteNumber("target", target.Value);
        }

        writer.WriteNumber("intensity", raceEvent.Intensity);

        if (raceEvent.Kind == EventKind.Wind)
        {
            writer.WriteString("windDirection", WindDirectionName(raceEvent.WindDirection));
        }

        writer.WriteEndObject();
    }

    private static void WriteCell(Utf8JsonWriter writer, string name, LapCell cell)
    {
        writer.WriteStartObject(name);
        writer.WriteNumber("lap", cell.Lap);
        writer.WriteNumber("cell", cell.Cell);
        writer.WriteEndObject();
    }

    private static RaceEvent ReadEvent(JsonElement element, int index)
    {
        var prefix = $"events[{index}]";
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw Malformed($"{prefix}: must be a JSON object.");
        }

        RequireKnownProperties(element, prefix, EventProperties);

        var kind = ParseKind(StringAt(Require(element, prefix, "kind"), At(prefix, "kind")), At(prefix, "kind"));
        var from = ReadCell(Require(element, prefix, "from"), At(prefix, "from"));
        var to = ReadCell(Require(element, prefix, "to"), At(prefix, "to"));
        var target = ReadTarget(element, prefix);
        var intensity = ReadIntensity(element, prefix);
        var windDirection = ReadWindDirection(element, prefix);

        try
        {
            return new RaceEvent(kind, new CellRange(from, to), target, intensity, windDirection);
        }
        catch (ArgumentException exception)
        {
            throw Rejected(prefix, exception);
        }
    }

    private static LapCell ReadCell(JsonElement element, string field)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            throw Malformed($"{field}: must be a JSON object.");
        }

        RequireKnownProperties(element, field, CellProperties);

        var lap = IntegerAt(Require(element, field, "lap"), At(field, "lap"));
        var cell = IntegerAt(Require(element, field, "cell"), At(field, "cell"));

        try
        {
            return new LapCell(lap, cell);
        }
        catch (ArgumentException exception)
        {
            throw Rejected(field, exception);
        }
    }

    private static TeamId? ReadTarget(JsonElement element, string prefix)
    {
        if (!element.TryGetProperty("target", out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        var field = At(prefix, "target");
        var number = IntegerAt(value, field);

        try
        {
            return new TeamId(number);
        }
        catch (ArgumentException exception)
        {
            throw Rejected(field, exception);
        }
    }

    private static double ReadIntensity(JsonElement element, string prefix)
    {
        if (!element.TryGetProperty("intensity", out var value))
        {
            return 1.0;
        }

        var field = At(prefix, "intensity");
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var intensity))
        {
            throw Malformed($"{field}: must be a number.");
        }

        return intensity;
    }

    private static WindDirection ReadWindDirection(JsonElement element, string prefix)
    {
        if (!element.TryGetProperty("windDirection", out var value))
        {
            return WindDirection.Headwind;
        }

        var field = At(prefix, "windDirection");
        return ParseWindDirection(StringAt(value, field), field);
    }

    private static JsonDocument ParseDocument(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException exception)
        {
            throw new EventQueueFormatException($"The event queue is not valid JSON: {exception.Message}", exception);
        }
    }

    private static void RequireKnownProperties(JsonElement element, string prefix, string[] known)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in element.EnumerateObject())
        {
            var field = At(prefix, property.Name);
            if (Array.IndexOf(known, property.Name) < 0)
            {
                throw Malformed($"{field}: unknown property.");
            }

            if (!seen.Add(property.Name))
            {
                throw Malformed($"{field}: duplicate property.");
            }
        }
    }

    private static JsonElement Require(JsonElement element, string prefix, string name)
    {
        if (!element.TryGetProperty(name, out var value))
        {
            throw Malformed($"{At(prefix, name)}: required property is missing.");
        }

        return value;
    }

    private static string StringAt(JsonElement value, string field)
    {
        if (value.ValueKind != JsonValueKind.String)
        {
            throw Malformed($"{field}: must be a string.");
        }

        return value.GetString()!;
    }

    private static int IntegerAt(JsonElement value, string field)
    {
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var number))
        {
            throw Malformed($"{field}: must be an integer.");
        }

        return number;
    }

    private static EventKind ParseKind(string name, string field) => name switch
    {
        "accident" => EventKind.Accident,
        "wind" => EventKind.Wind,
        "rain" => EventKind.Rain,
        "snow" => EventKind.Snow,
        "collision" => EventKind.Collision,
        "wheelLoss" => EventKind.WheelLoss,
        "engineFailure" => EventKind.EngineFailure,
        _ => throw Malformed($"{field}: unknown event kind '{name}'."),
    };

    private static string KindName(EventKind kind) => kind switch
    {
        EventKind.Accident => "accident",
        EventKind.Wind => "wind",
        EventKind.Rain => "rain",
        EventKind.Snow => "snow",
        EventKind.Collision => "collision",
        EventKind.WheelLoss => "wheelLoss",
        EventKind.EngineFailure => "engineFailure",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown event kind."),
    };

    private static WindDirection ParseWindDirection(string name, string field) => name switch
    {
        "headwind" => WindDirection.Headwind,
        "tailwind" => WindDirection.Tailwind,
        "crosswind" => WindDirection.Crosswind,
        _ => throw Malformed($"{field}: unknown wind direction '{name}'."),
    };

    private static string WindDirectionName(WindDirection direction) => direction switch
    {
        WindDirection.Headwind => "headwind",
        WindDirection.Tailwind => "tailwind",
        WindDirection.Crosswind => "crosswind",
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, "Unknown wind direction."),
    };

    private static string At(string prefix, string name) => prefix.Length == 0 ? name : $"{prefix}.{name}";

    private static EventQueueFormatException Malformed(string message) => new(message);

    private static EventQueueFormatException Rejected(string prefix, ArgumentException exception)
    {
        var field = string.IsNullOrEmpty(exception.ParamName) ? prefix : At(prefix, exception.ParamName);
        return new EventQueueFormatException($"{field}: {exception.Message}", exception);
    }
}
