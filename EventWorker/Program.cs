using EventWorker;
using EventWorker.Data;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        "Server=localhost;Database=IndustrialAutomationDB;Trusted_Connection=True;TrustServerCertificate=True"));

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

host.Run();