using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Repositories;
using Siemens.Internship2026.GradeBook.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// fixed violation 5 by making abstractions now connected to their concrete implementations
// without these lines, the app would crash on startup because the DI container wouldn't know what to inject into the constructor parameters

// HttpClient is registered so GradeRepository can make HTTP calls to the external endpoint
builder.Services.AddHttpClient<GradeRepository>();

// IGradeRepository is fulfilled by GradeRepository (the data access layer)
builder.Services.AddScoped<IGradeRepository, GradeRepository>();

// IGradeService is fulfilled by GradeService (the business logic layer)
builder.Services.AddScoped<IGradeService, GradeService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();