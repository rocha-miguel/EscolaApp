using Escola.APP.Services;
using Escola.Domain.Interfaces.Applications;
using Escola.Domain.Interfaces.Repositories;
using Escola.Domain.Interfaces.Services;
using Escola.Domain.Services;
using Escola.InfraData.Contexts;
using Escola.InfraData.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

#region DbContext

var connectionString = builder.Configuration.GetConnectionString("Main");
builder.Services.AddDbContext<DataContext>(options => options.UseNpgsql(connectionString));

#endregion

// Dependency Injection for Services and Repositories
//Professor
builder.Services.AddTransient<IProfessorRepository, ProfessorRepository>();
builder.Services.AddTransient<IProfessorService, ProfessorService>();
builder.Services.AddTransient<IProfessorApplication, ProfessorApplication>();
//Aluno
builder.Services.AddTransient<IAlunoRepository, AlunoRepository>();
builder.Services.AddTransient<IAlunoService, AlunoService>();
builder.Services.AddTransient<IAlunoApplication, AlunoApplication>();
//Turma
builder.Services.AddTransient<ITurmaRepository, TurmaRepository>();
builder.Services.AddTransient<ITurmaService, TurmaService>();
builder.Services.AddTransient<ITurmaApplication, TurmaApplication>();


builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
    app.MapScalarApiReference(); // abre a UI do Scalar
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
