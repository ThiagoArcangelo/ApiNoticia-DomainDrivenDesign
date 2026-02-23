using ApiDDD.API.Suporte;
using ApiDDD.API.Token;
using ApiDDD.Application.Aplicacoes;
using ApiDDD.Application.Interfaces;
using ApiDDD.Domain.Interfaces;
using ApiDDD.Domain.Interfaces.Generics;
using ApiDDD.Domain.Interfaces.InterfacesServicos;
using ApiDDD.Domain.Services;
using ApiDDD.Entities.Entities;
using ApiDDD.Infrastructure.Configuracoes;
using ApiDDD.Infrastructure.Repositories;
using ApiDDD.Infrastructure.Repositories.Generics;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace ApiDDD.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connection = builder.Configuration.GetConnectionString("DefaultConnection");

        builder.Services.AddDbContext<Context>(options =>
            options.UseSqlServer(connection, x => x.MigrationsAssembly("ApiDDD.Infrastructure")));
        builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddEntityFrameworkStores<Context>();

        // INTERFACE E REPOSITORIO - INJEÇÃO DE DEPENDÊNCIA
        builder.Services.AddSingleton(typeof(IGenerics<>), typeof(RepositorieGeneric<>));
        builder.Services.AddSingleton<INoticia, RepositorioNoticia>();
        builder.Services.AddSingleton<IUsuario, RepositorioUsuario>();

        // INTERFACE E SERVIÇOS DOMINIO - INJEÇÃO DE DEPENDÊNCIA
        builder.Services.AddSingleton<IServiceNoticias, ServicoNoticia>();

        // INTERFACE E REPOSITORIO APLICAÇÃO - INJEÇÃO DE DEPENDÊNCIA
        builder.Services.AddSingleton<IAplicacaoUsuario, AplicacaoUsuario>();
        builder.Services.AddSingleton<IAplicacaoNoticia, AplicacaoNoticia>();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
       .AddJwtBearer(option =>
       {
           option.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuer = false,
               ValidateAudience = false,
               ValidateLifetime = true,
               ValidateIssuerSigningKey = true,

               ValidIssuer = "Teste.Securiry.Bearer",
               ValidAudience = "Teste.Securiry.Bearer",
               IssuerSigningKey = JwtSecurityKey.Create(Utils.ChaveSecreta)
           };

           option.Events = new JwtBearerEvents
           {
               OnAuthenticationFailed = context =>
               {
                   Console.WriteLine("OnAuthenticationFailed: " + context.Exception.Message);
                   return Task.CompletedTask;
               },
               OnTokenValidated = context =>
               {
                   Console.WriteLine("OnTokenValidated: " + context.SecurityToken);
                   return Task.CompletedTask;
               }
           };
       });

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        // Sem configuração de Autenticação no Swagger
        //builder.Services.AddSwaggerGen();

        // Autenticação no Swagger
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "APINoticias", Version = "v1" });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "Bearer Authentication.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
            });
        });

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
    }
}