using System.Text.Json;

var builder = WebApplication.CreateBuilder();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

const string fileStoringServiceUrl = "http://storing:80";
const string fileAnalyzeServiceUrl = "http://analysis:80";

var client = new HttpClient() { Timeout = TimeSpan.FromMilliseconds(60000) };

app.MapPost("/submissions", (HttpContext context) =>
{
    try
    {
        var form = context.Request.Form;
        var file = form.Files["file"];
        var studentName = form["studentName"].ToString();
        var workNumStr = form["workNum"].ToString();
        var workNum = int.Parse(workNumStr);

        if (file == null ||
            String.IsNullOrEmpty(studentName) ||
            String.IsNullOrEmpty(workNumStr)) return Results.BadRequest("One of the fieldsis empty!");

        var storingRequest = new MultipartFormDataContent();
        storingRequest.Add(new StreamContent(file.OpenReadStream()), "file", file.FileName);
        var storingResult = client.PostAsync($"{fileStoringServiceUrl}/files", storingRequest).Result;
        if (!storingResult.IsSuccessStatusCode) return Results.StatusCode(502);
        var storingJson = storingResult.Content.ReadAsStringAsync().Result;
        var fileName = JsonSerializer.Deserialize<JsonElement>(storingJson).GetProperty("fileName").GetString();

        var analysisRequest = new { studentName, workNum, filePath = fileName };
        var analysisResult = client.PostAsJsonAsync($"{fileAnalyzeServiceUrl}/works/analyze", analysisRequest).Result;
        if (!analysisResult.IsSuccessStatusCode) return Results.StatusCode(502);
        var analysisJson = analysisResult.Content.ReadAsStringAsync().Result;
        return Results.Content(analysisJson, "application/json");
    }
    catch (HttpRequestException ex) { return Results.StatusCode(503); }
    catch (TaskCanceledException ex) { return Results.StatusCode(504); }
    catch (Exception ex) { return Results.Problem("Something went wrong!", ex.Message, statusCode: 500); }
}).WithName("SubmitWork")
.WithOpenApi();

app.MapGet("/works/{workNum:int}/reports", (int workNum) =>
{
    try
    {
        var result = client.GetAsync($"{fileAnalyzeServiceUrl}/works/{workNum}/reports").Result;
        if (!result.IsSuccessStatusCode) return Results.StatusCode((int)result.StatusCode);
        var json = result.Content.ReadAsStringAsync().Result;
        return Results.Content(json, "application/json");
    }
    catch (HttpRequestException ex) { return Results.StatusCode(503); }
    catch (TaskCanceledException ex) { return Results.StatusCode(504); }
    catch (Exception ex) { return Results.Problem("Something went wrong!", statusCode: 500); }
}).WithName("GetReport")
.WithOpenApi();

app.Run();