using System.Text;
using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using Backend.Services;
using Backend.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SesionService>();
builder.Services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddTransient<ApiErrorFilter>();

builder.Services.AddScoped<IValidator<UsuarioInsertDto>, UsuarioInsertValidator>();
builder.Services.AddScoped<IValidator<UsuarioUpdateDto>, UsuarioUpdateValidator>();
builder.Services.AddScoped<IRepository<Usuario>, UsuarioRepository>();
builder.Services.AddKeyedScoped<ICommonService<UsuarioDto, UsuarioInsertDto, UsuarioUpdateDto>, UsuarioService>("usuarioService");

builder.Services.AddScoped<IValidator<CreadorContenidoInsertDto>, CreadorContenidoInsertValidator>();
builder.Services.AddScoped<IValidator<CreadorContenidoUpdateDto>, CreadorContenidoUpdateValidator>();
builder.Services.AddScoped<IRepository<CreadorContenido>, CreadorContenidoRepository>();
builder.Services.AddKeyedScoped<ICommonService<CreadorContenidoDto, CreadorContenidoInsertDto, CreadorContenidoUpdateDto>, CreadorContenidoService>("creadorContenidoService");

builder.Services.AddScoped<IValidator<VideoInsertDto>, VideoInsertValidator>();
builder.Services.AddScoped<IValidator<VideoUpdateDto>, VideoUpdateValidator>();
builder.Services.AddScoped<IRepository<Video>, VideoRepository>();
builder.Services.AddKeyedScoped<ICommonService<VideoDto, VideoInsertDto, VideoUpdateDto>, VideoService>("videoService");

builder.Services.AddScoped<IValidator<TarjetaPagoInsertDto>, TarjetaPagoInsertValidator>();
builder.Services.AddScoped<IValidator<TarjetaPagoUpdateDto>, TarjetaPagoUpdateValidator>();
builder.Services.AddScoped<IRepository<TarjetaPago>, TarjetaPagoRepository>();
builder.Services.AddKeyedScoped<ICommonService<TarjetaPagoDto, TarjetaPagoInsertDto, TarjetaPagoUpdateDto>, TarjetaPagoService>("tarjetaPagoService");

builder.Services.AddScoped<IValidator<UsuarioMenorEdadInsertDto>, UsuarioMenorEdadInsertValidator>();
builder.Services.AddScoped<IValidator<UsuarioMenorEdadUpdateDto>, UsuarioMenorEdadUpdateValidator>();
builder.Services.AddScoped<IRepository<UsuarioMenorEdad>, UsuarioMenorEdadRepository>();
builder.Services.AddKeyedScoped<ICommonService<UsuarioMenorEdadDto, UsuarioMenorEdadInsertDto, UsuarioMenorEdadUpdateDto>, UsuarioMenorEdadService>("usuarioMenorEdadService");

builder.Services.AddScoped<IValidator<LoginDto>, LoginValidator>();
builder.Services.AddScoped<IAuthService, AuthService>();
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Configure Jwt:Key (mínimo 32 bytes) con User Secrets o una variable de entorno.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });
builder.Services.AddAuthorization(options =>
    options.AddPolicy("CuentaPrincipal", policy => policy.RequireClaim("tipo", "principal")));

var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddHttpClient<IPaisService, PaisService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["BaseUrlPais"]!);
    c.Timeout = TimeSpan.FromSeconds(15);
});
builder.Services.AddDbContext<VideoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("VideoConnection")));

builder.Services.AddControllers(options => options.Filters.AddService<ApiErrorFilter>())
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(new { mensaje = "Los datos enviados no tienen el formato esperado." });
    });
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.UseCors("PermitirFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
