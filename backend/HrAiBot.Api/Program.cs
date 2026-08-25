using HrAiBot.Api.Data;
using HrAiBot.Api.Repositories;
using HrAiBot.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")
        ?? "Server=WINDOWS-4PGG12B\\SQLEXPRESS01;Database=HrAiBot;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddSingleton<IDocumentTextExtractor, DocumentTextExtractor>();

var ollamaEndpoint = builder.Configuration["Ollama:Endpoint"] ?? "http://localhost:11434";
var chatModel = builder.Configuration["Ollama:ChatModel"] ?? "llama3.2";
var embeddingModel = builder.Configuration["Ollama:EmbeddingModel"] ?? "nomic-embed-text";
var timeoutMinutes = builder.Configuration.GetValue("Ollama:TimeoutMinutes", 10);

var ollamaHttpClient = new HttpClient
{
    BaseAddress = new Uri(ollamaEndpoint),
    Timeout = TimeSpan.FromMinutes(timeoutMinutes)
};

#pragma warning disable SKEXP0070
builder.Services.AddKernel()
    .AddOllamaChatCompletion(chatModel, ollamaHttpClient)
    .AddOllamaTextEmbeddingGeneration(embeddingModel, ollamaHttpClient);
#pragma warning restore SKEXP0070

var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("Frontend");
app.MapControllers();

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    ollamaEndpoint,
    chatModel,
    embeddingModel
}));

app.Run();
