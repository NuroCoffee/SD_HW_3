var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

string uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);

app.MapPost("/files", (IFormFile file) =>
{
    if (file == null) return Results.BadRequest("No file uploaded!");
    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
    string path = Path.Combine(uploadsPath, fileName);
    using var stream = File.Create(path);
    file.CopyTo(stream);
    return Results.Ok(new { FileName = fileName });
}).WithName("UploadFile")
.DisableAntiforgery()
.WithOpenApi();

app.Run();