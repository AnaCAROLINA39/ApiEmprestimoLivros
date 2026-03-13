using Microsoft.EntityFrameworkCore;
using ApiEmprestimoLivros.Context;
using ApiEmprestimoLivros.Repositories;

var builder = WebApplication.CreateBuilder(args);

// conexão com SQLite
builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseSqlite("Data Source=C:\\Dados\\Curso\\teste\\EmprestimoLivro.db"));

// injeção de dependência dos repositórios
builder.Services.AddScoped<ClienteRespository>();

// controllers
builder.Services.AddControllers();

// swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// swagger apenas em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();