using BlastManagement.Api.Middleware;
using BlastManagement.Application.Abstractions;
using BlastManagement.Application.Commands.AddHole;
using BlastManagement.Application.Commands.ChargeHole;
using BlastManagement.Application.Commands.CreateBlast;
using BlastManagement.Application.Commands.FireBlast;
using BlastManagement.Application.Contracts;
using BlastManagement.Application.Queries.GetBlast;
using BlastManagement.Application.Queries.GetBlastHistory;
using BlastManagement.Infrastructure.EventStore;
using BlastManagement.Infrastructure.Projections;
using BlastManagement.Infrastructure.Providers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IEventStore, InMemoryEventStore>();
builder.Services.AddSingleton<IGuidProvider, GuidProvider>();
builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

builder.Services.AddScoped<CreateBlastHandler>();
builder.Services.AddScoped<AddHoleHandler>();
builder.Services.AddScoped<ChargeHoleHandler>();
builder.Services.AddScoped<FireBlastHandler>();
builder.Services.AddScoped<GetBlastHandler>();
builder.Services.AddScoped<GetBlastHistoryHandler>();
builder.Services.AddSingleton<IBlastProjection, BlastProjection>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
