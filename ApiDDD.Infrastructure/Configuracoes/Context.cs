using ApiDDD.Entities.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ApiDDD.Infrastructure.Configuracoes;

public class Context : IdentityDbContext<ApplicationUser>
{
    public Context(DbContextOptions<Context> options) : base(options)
    {
    }

    public DbSet<Noticia> Noticia { get; set; }
    
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }

    // Verifica se a string de conexão está configurada com o banco de dados SQL Sever
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            object value = optionsBuilder.UseSqlServer(ObterStringConexao());
            base.OnConfiguring(optionsBuilder);
        }
    }

    // Sobrescreve o método OnModelCreating para configurar o modelo de dados com a tabela customizada AspNetUsers e define a Key com o Id
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Configura a tabela customizada para ApplicationUser
        builder.Entity<ApplicationUser>().ToTable("AspNetUsers").HasKey(u => u.Id);

        base.OnModelCreating(builder);
    }

    // Método de string de conexão
    public string ObterStringConexao()
    {
        //string strCon = "Server=localhost;Initial Catalog=API_DDD;Database=master;User Id=sa;Password=sqlserver;TrustServerCertificate=True;";
        string strCon = "Server=THIAGOPC\\EXPRESSSQL;Initial Catalog=AULA_API_DDD_2021;Integrated Security=False;User ID=sa;Password=sqlserver;Connect Timeout=15;Encrypt=False;TrustServerCertificate=False"; 

        return strCon;
    }
}