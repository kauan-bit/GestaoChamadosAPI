using GestaoChamadosAPI.Data; // namespace do seu AppDbContext
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configura o acesso ao appsettings.json (onde está sua conexão do Azure)
var configuration = builder.Configuration;

// 🔹 Adiciona o DbContext com a conexão SQL do Azure
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// 🔹 Adiciona serviços padrão da API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔹 Middleware padrão
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Endpoint do Swagger
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "GestaoChamadosAPI v1");
        // 🔸 Exibe o Swagger direto na raiz (sem precisar digitar /swagger)
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

// (Opcional) Endpoint para teste simples
app.MapGet("/ping", () => Results.Json(new { message = "API GestaoChamados rodando 🚀" }));

app.Run();
