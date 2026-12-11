using LolInfrastructuresApp;
using LolInfrastructuresApp.Champions.Repositories;
using LolInfrastructuresApp.DataDragon;
using LolUseCasesApp.Champions.DataDragon;
using LolUseCasesApp.Champions.Repositories;
using LolUseCasesApp.Champions.UseCases;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<LolDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<IChampionRepository, ChampionRepository>();
builder.Services.AddScoped<GetAllChampionsUseCase>();
builder.Services.AddScoped<GetChampionByIdUseCase>();
builder.Services.AddScoped<GetChampionByRiotIdUseCase>();
builder.Services.AddScoped<UpdateChampionVideoUseCase>();
builder.Services.AddHttpClient<IChampionDataDragonClient, RiotChampionDataDragonClient>();
builder.Services.AddScoped<SyncChampionsFromDataDragonUseCase>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
