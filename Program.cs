using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDb>(opt => opt.UseInMemoryDatabase("DataItem"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddSingleton<FakeProvider, FakeProvider>();
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/data/get", GetData);
app.MapGet("/data/enumerate", EnumerateData);

app.Run();

static async Task<IResult> GetData(FakeProvider fakeProvider)
{
  List<string> data = await fakeProvider.GetAll();
  string result = JsonSerializer.Serialize(data);

  return TypedResults.Ok(result);
}

static async Task<IResult> EnumerateData(FakeProvider fakeProvider)
{
  var enumerator = fakeProvider.Enumerate();
  Console.WriteLine("================Enumerate Initialized. Check lazyness================");
  // var data = enumerator.ToString();
  var data = new List<string>();

  foreach (string item in enumerator)
  {
    data.Add(item);
  }

  return TypedResults.Ok(data);
}

// Context out:
// project template created
// readme created with perf plan

// TODO:
// 0. check POST /data/create is working
// 1. switch to local db, e.g. SQLite instead of opt.UseInMemoryDatabase()
// 2. for each POST request write large file, probably from the file template writing it N times
// 3. create GET /data endpoint, reading all files from directory
// 4. check EnumerateAll() vs readAsync. Maybe with different endpoints
