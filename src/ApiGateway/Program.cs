using ApiGateway.Extensions;
using ApiGateway.Middleware;
using ApiGateway.Services;
using CurrencyRates.BuildingBlocks.Auth;
using CurrencyRates.BuildingBlocks.Redis;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Gateway",
        Version = "v1",
        Description = "Single entry point for UserService and FinanceService."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT bearer token."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddRedisTokenBlacklist(builder.Configuration);
builder.Services.AddAuthorization();

var userServiceUrl = builder.Configuration["Services:UserService:BaseUrl"]
    ?? throw new InvalidOperationException("Services:UserService:BaseUrl is required.");
var financeServiceUrl = builder.Configuration["Services:FinanceService:BaseUrl"]
    ?? throw new InvalidOperationException("Services:FinanceService:BaseUrl is required.");

builder.Services.AddResilientHttpClient("user-service", userServiceUrl);
builder.Services.AddResilientHttpClient("finance-service", financeServiceUrl);

builder.Services.AddScoped<ProxyService>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
