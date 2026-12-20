using Claims.Application.Claims.Commands;
using Claims.Application.Claims.Queries;
using Claims.Application.Interfaces;
using Claims.Infrastructure.Persistence;
using Claims.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Claims.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("ClaimsDatabase");
var kafkaBootstrapServers = builder.Configuration["Kafka:BootstrapServers"]
    ?? "localhost:29092";

builder.Services.AddSingleton<IClaimEventPublisher>(new ClaimEventPublisher(kafkaBootstrapServers));
builder.Services.AddDbContext<ClaimsDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IClaimRepository, ClaimRepository>();
builder.Services.AddScoped<IClaimantRepository, ClaimantRepository>();
builder.Services.AddScoped<SubmitClaimHandler>();
builder.Services.AddScoped<GetAllClaimsHandler>();
builder.Services.AddScoped<GetClaimByIdHandler>();
builder.Services.AddScoped<AssignClaimHandler>();
builder.Services.AddScoped<ApproveClaimHandler>();
builder.Services.AddScoped<RejectClaimHandler>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AngularApp");
app.UseAuthorization();
app.MapControllers();

app.Run();