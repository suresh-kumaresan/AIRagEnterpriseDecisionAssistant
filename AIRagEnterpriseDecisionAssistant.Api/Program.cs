using AIRagEnterpriseDecisionAssistant.Api.Middleware;
using AIRagEnterpriseDecisionAssistant.Application.Interfaces;
using AIRagEnterpriseDecisionAssistant.Application.Services;
using AIRagEnterpriseDecisionAssistant.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Application Services
builder.Services.AddScoped<
    IDocumentService,
    DocumentService>();

builder.Services.AddScoped<
    IRagService,
    RagService>();

// Infrastructure
builder.Services.AddInfrastructure(
    builder.Configuration);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Exception handling
app.UseExceptionHandler();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();