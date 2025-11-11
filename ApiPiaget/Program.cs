using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Service;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<PiagetAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("EscolaService.Infrastructure")));

builder.Services.AddScoped<EscolaRepository, EscolaRepository>();
builder.Services.AddScoped<ProfessorRepository, ProfessorRepository>();
builder.Services.AddScoped<AlunoRepository, AlunoRepository>();

builder.Services.AddScoped<EscolaService, EscolaService>();
builder.Services.AddScoped<ProfessorService, ProfessorService>();
builder.Services.AddScoped<AlunoService, AlunoService>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* JWT Config */ });

builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddPolicy("AllowAll", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
