using CadastroEF.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroEF.Data.DataContext;

public class CadastroDataContext : Microsoft.EntityFrameworkCore.DbContext
{
    public DbSet<Cliente> Clientes { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

    {
        optionsBuilder.UseNpgsql("Host=localhost;Username=postgres;Password=monica123;Database=cadastrodb");
    }


}
