using System.Text;
using Estoque.Api.Configuracao;
using Estoque.Api.Dados;
using Estoque.Api.Interfaces;
using Estoque.Api.Repositorios;
using Estoque.Api.Servicos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ---------- Injeção de Dependência (R4) ----------
builder.Services.AddScoped<ICategoriaValidacaoServico, CategoriaValidacaoServico>();
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
builder.Services.AddScoped<ICategoriaServico, CategoriaServico>();

builder.Services.AddScoped<IProdutoValidacaoServico, ProdutoValidacaoServico>();
builder.Services.AddScoped<IProdutoRepositorio, ProdutoRepositorio>();
builder.Services.AddScoped<IProdutoServico, ProdutoServico>();

builder.Services.AddScoped<IRelatorioServico, RelatorioServico>();

builder.Services.AddScoped<IAutenticacaoServico, AutenticacaoServico>();
builder.Services.AddScoped<IJwtServico, JwtServico>();

// ---------- EF Core + SQLite (R5) ----------
builder.Services.AddDbContext<EstoqueDbContext>(options =>
     options.UseSqlite(builder.Configuration.GetConnectionString("EstoqueDbConnection")));

// ---------- JWT (R7) ----------
var chaveSecreta = builder.Configuration["Jwt:ChaveSecreta"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Emissor"],
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveSecreta))
        };
    }
);

builder.Services.AddAuthorization();

// ---------- CORS (R9) ----------
builder.Services.AddCors(options =>
{
    options.AddPolicy("PoliticaFrontEnd", politica =>
        politica.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
    options.AddDocumentTransformer<JwtSwaggerTransformmer>();
    options.AddOperationTransformer<JwtSwaggerTransformmer>();
});

// JSON malformado, corpo vazio ou tipo errado viram 400 com uma lista de mensagens em português
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        opcoes.InvalidModelStateResponseFactory = contexto =>
        {
            var mensagens = contexto.ModelState
                .Where(par => par.Value is not null && par.Value.Errors.Count > 0)
                .Select(par => string.IsNullOrEmpty(par.Key) || par.Key.StartsWith('$')
                    ? "JSON inválido: verifique a sintaxe e os tipos dos campos enviados"
                    : $"Valor inválido para o campo '{par.Key}'")
                .Distinct()
                .ToList();

            return new BadRequestObjectResult(mensagens);
        };
    });

var app = builder.Build();

// ---------- Banco: aplica as migrations pendentes e carrega os dados de exemplo (seed) ----------
using (var escopo = app.Services.CreateScope())
{
    var contexto = escopo.ServiceProvider.GetRequiredService<EstoqueDbContext>();
    await contexto.Database.MigrateAsync();
    await EstoqueDbSeed.SemearAsync(contexto);
}

// Rede de segurança: erro inesperado devolve JSON em vez de página de erro
app.UseExceptionHandler(erroApp => erroApp.Run(async contexto =>
{
    contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await contexto.Response.WriteAsJsonAsync(new List<string> { "Erro interno inesperado. Tente novamente." });
}));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Estoque.Api v1");
        options.EnablePersistAuthorization();
    });
}

app.UseCors("PoliticaFrontEnd");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
