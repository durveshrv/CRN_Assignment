using API.Middleware;
using Application.Interfaces;
using Application.Validators;
using Infrastructure.Data;
using Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using Asp.Versioning;
using Microsoft.OpenApi.Models;
LoadEnvironmentFile();
Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
	o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter the JWT access token. Swagger will add the Bearer prefix automatically."
	});
	o.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		[new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
	});
});
builder.Services.AddApiVersioning(o => { o.DefaultApiVersion = new ApiVersion(1, 0); o.AssumeDefaultVersionWhenUnspecified = true; o.ReportApiVersions = true; });
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();
var dbHost = Environment.GetEnvironmentVariable("DB_HOST") ?? throw new InvalidOperationException("DB_HOST is missing from .env");
var dbPort = Environment.GetEnvironmentVariable("DB_PORT") ?? throw new InvalidOperationException("DB_PORT is missing from .env");
var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? throw new InvalidOperationException("DB_NAME is missing from .env");
var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? throw new InvalidOperationException("DB_USER is missing from .env");
var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? string.Empty;
var connectionString = $"Server={dbHost};Port={dbPort};Database={dbName};User={dbUser};Password={dbPassword};";
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => { o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true, ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidAudience = builder.Configuration["Jwt:Audience"], IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)) }; });
builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddPolicy("default", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSerilogRequestLogging();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors("default"); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
using (var scope = app.Services.CreateScope()) { await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync(); }
app.Run();
static void LoadEnvironmentFile()
{
	var directory = new DirectoryInfo(AppContext.BaseDirectory);
	while (directory is not null)
	{
		var path = Path.Combine(directory.FullName, ".env");
		if (File.Exists(path))
		{
			foreach (var line in File.ReadLines(path))
			{
				var entry = line.Trim();
				if (entry.Length == 0 || entry.StartsWith('#')) continue;
				var separator = entry.IndexOf('=');
				if (separator <= 0) continue;
				var key = entry[..separator].Trim();
				var value = entry[(separator + 1)..].Trim().Trim('"', '\'');
				Environment.SetEnvironmentVariable(key, value);
			}
			return;
		}
		directory = directory.Parent;
	}
}

public partial class Program { }
