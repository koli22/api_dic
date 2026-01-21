using System.Text.RegularExpressions;
using System.Collections.Concurrent;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Thread-safe dictionary
ConcurrentDictionary<string, string> keys = new();

// PUT
app.MapPut("/kv/{key}", (string key, PayloadType payload) =>
{
    if (string.IsNullOrEmpty(key) || key.Length > 50 ||
        string.IsNullOrEmpty(payload?.value) || payload.value.Length > 2000)
        return Results.BadRequest();

    if (!Regex.IsMatch(key, @"^[a-zA-Z0-9_:-]+$"))
        return Results.BadRequest();

    if (keys.TryAdd(key, payload.value))
        return Results.Created($"/kv/{key}", new { Key = key, Value = payload.value });

    keys[key] = payload.value;
    return Results.NoContent();
});

// GET
app.MapGet("/kv/{key}", (string key) =>
{
    if (string.IsNullOrEmpty(key))
        return Results.BadRequest();

    if (!Regex.IsMatch(key, @"^[a-zA-Z0-9_:-]+$"))
        return Results.BadRequest();

    if (keys.TryGetValue(key, out var value))
        return Results.Ok(new { Key = key, Value = value });

    return Results.NotFound();
});

// DELETE
app.MapDelete("/kv/{key}", (string key) =>
{
    if (string.IsNullOrEmpty(key))
        return Results.BadRequest();

    if (!Regex.IsMatch(key, @"^[a-zA-Z0-9_:-]+$"))
        return Results.BadRequest();

    if (keys.TryRemove(key, out _))
        return Results.NoContent();

    return Results.NotFound();
});

app.MapGet("/kv", (string prefix) =>
{
    var keysWithPrefix = keys.Keys
        .Where(k => k.StartsWith(prefix, StringComparison.Ordinal))
        .ToList();

    jsonPayload payload = new();
    payload.keys = keysWithPrefix.ToArray();

    var jpayload = JsonSerializer.Serialize(payload);
    return Results.Ok(jpayload);
});

app.MapDelete("/kv/clear", () => {
    keys.Clear();
    
    return Results.NoContent();
});

app.Run();

public record PayloadType(string value);

public class jsonPayload
{
    public string[] keys {get; set;}
}