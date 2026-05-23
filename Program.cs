using Microsoft.EntityFrameworkCore;

using System.Text.Json.Serialization;
using APBD_MP4_S31909.Data;
using APBD_MP4_S31909.Services;

var builder = WebApplication.CreateBuilder(args);

// DbContext configuration (w tym przypadku LocalDB lub inna w ConnectionStrings)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Zarejestrowanie serwisów
builder.Services.AddScoped<IPcService, PcService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Ignorowanie ewentualnych pętli referencji (przydatne przy skomplikowanych DTO)
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();