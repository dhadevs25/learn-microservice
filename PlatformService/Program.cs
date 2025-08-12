using Microsoft.EntityFrameworkCore;
using PlatformService.Configurations;
using PlatformService.Profiles;
using PlatformService.Repositories;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();


builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(otp =>
    otp.UseInMemoryDatabase("InMem"));

builder.Services.AddScoped<IPlatformRepository, PlatformRepository>();
builder.Services.AddAutoMapper(typeof(PlatformProfile));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map attribute-routed controllers (missing before, so endpoints were not active)
app.MapControllers();

PrepDb.PrepPopulation(app);

app.Run();
