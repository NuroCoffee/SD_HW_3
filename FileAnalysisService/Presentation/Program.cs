using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// app.UseHttpsRedirection();
// app.UseAuthorization();

string uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);

app.MapPost("/works/analyze", (AnalyzeWorkRequest request, AnalyzeWorkHandler handler) =>
{
    try
    {
        var result = handler.Handle(request);
        return Results.Ok(result);
    }
    catch (FileNotFoundException ex) { return Results.BadRequest($"File ({request.FilePath}) wasn't found!"); }
    catch (Exception ex) { return Results.Problem("Something went wrong!", ex.Message); }
    
}).WithName("AnalyzeWork")
  .WithOpenApi();

app.MapGet("/works/{workNum:int}/reports", (int workNum, IWorkRepository worksRepo) =>
{
    var works = worksRepo.GetAllByWorkNum(workNum);
    if (!works.Any()) return Results.NotFound();
    var report = works.Select(w => new
    {
        w.Id,
        w.StudentName,
        w.Status,
        w.IsPlagiarism,
        w.AnalyzedAt,
        w.CloudUrl
    });
    var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { 
        WriteIndented = true, 
        Converters = { new JsonStringEnumConverter() } 
    });
    return Results.Content(json, "application/json");
}).WithName("GetReportByWorkNum")
  .WithOpenApi();

app.Run();