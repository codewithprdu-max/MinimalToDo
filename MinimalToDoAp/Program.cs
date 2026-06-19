using MinimalToDoAp;
using Presentation.ToDo.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.withapplicationservice();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapToDoEndpoints();

app.Run();
