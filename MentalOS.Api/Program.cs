using Microsoft.EntityFrameworkCore;
using MentalOS.Api.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Controllers (REST API)
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (DEV) – na start
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// PostgreSQL (EF Core + Npgsql)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors("DevCors");

// (na przyszłość pod OAuth/JWT - teraz nie szkodzi)
app.UseAuthentication();
app.UseAuthorization();

// Health endpoint
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }))
   .WithName("Health")
   .WithOpenApi();

app.MapControllers();

app.Run();
