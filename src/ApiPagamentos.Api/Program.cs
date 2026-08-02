using System.Reflection;
using ApiPagamentos.Api.Configuration;
using ApiPagamentos.Api.Middlewares;
using ApiPagamentos.Api.Models.Responses;
using ApiPagamentos.Api.Services;
using MercadoPago.Config;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<MercadoPagoSettings>()
    .Bind(builder.Configuration.GetSection(MercadoPagoSettings.SectionName))
    .Validate(
        s => !string.IsNullOrWhiteSpace(s.AccessToken),
        "MercadoPago:AccessToken nao configurado. Use dotnet user-secrets ou variavel de ambiente.")
    .ValidateOnStart();

builder.Services.AddScoped<IPagamentoService, PagamentoService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// sem isso o 400 de validacao sai num formato diferente do resto da API
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var erros = context.ModelState
            .Where(campo => campo.Value?.Errors.Count > 0)
            .SelectMany(campo => campo.Value!.Errors.Select(e => $"{campo.Key}: {e.ErrorMessage}"));

        return new BadRequestObjectResult(
            new ErroResponse("Um ou mais campos estão inválidos.", erros));
    };
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Pagamentos - Mercado Pago",
        Version = "v1",
        Description = "API REST para gerar cobranças PIX e consultar o status do pagamento."
    });

    var xml = Path.Combine(
        AppContext.BaseDirectory,
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

    if (File.Exists(xml))
    {
        options.IncludeXmlComments(xml);
    }
});

var app = builder.Build();

var settings = app.Services.GetRequiredService<IOptions<MercadoPagoSettings>>().Value;
MercadoPagoConfig.AccessToken = settings.AccessToken;

// perdi um tempo achando que era bug do SDK e era public key no lugar do access token
var token = settings.AccessToken;
app.Services.GetRequiredService<ILogger<Program>>().LogInformation(
    "Mercado Pago: {Ambiente} | token com {Tamanho} caracteres",
    token.StartsWith("TEST-") ? "sandbox" : "producao",
    token.Length);

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Pagamentos v1");
        options.RoutePrefix = string.Empty;
    });
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).ExcludeFromDescription();

app.Run();
