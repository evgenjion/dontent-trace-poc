using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddDbContext<TodoDb>(opt => opt.UseInMemoryDatabase("DataItem"));
// builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// // Logging
// TODO: OpenTelemetry?

builder.Services.AddSingleton<DataEmitter>();
builder.Services.AddSingleton<DataEnumerator>(); // Singleton????
builder.Services.AddSingleton<FakeProvider>();
builder.Services.AddSingleton<DataHandler>();

var app = builder.Build();

var dataHandler = app.Services.GetRequiredService<DataHandler>();

app.MapGet("/ping", () => "Pong");

app.MapGet("/data/get", dataHandler.GetData);
app.MapGet("/data/enumerate", dataHandler.EnumerateData);

app.Run();


partial class DataHandler (FakeProvider _fakeProvider, ILogger<DataHandler> _logger) // "primary constructor". the same as verbose version bellow
{
  public async Task<IResult> GetData()
  {
    List<string> data = await _fakeProvider.GetAll();
    string result = JsonSerializer.Serialize(data);

    return TypedResults.Ok(result);
  }

  public async Task<IResult> EnumerateData()
  {
    var enumerator = _fakeProvider.Enumerate();
    _logger.LogDebug("================Enumerate Initialized. Check lazyness================");
    var data = new List<string>();

    foreach (string item in enumerator) // lazy work
    {
      data.Add(item);
    }

    return TypedResults.Ok(data);
  }
}

// Context out:
// Logger created

// TODO:
// DataEnumerator -> logger with DI
// ab, check timing of both
// diagnose Thread pool starvation https://github.com/dotnet/diagnostics/blob/main/documentation/dotnet-trace-instructions.md
