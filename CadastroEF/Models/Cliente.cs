namespace CadastroEF.Models;
using System.ComponentModel.DataAnnotations.Schema;

[Table("clientes")]
public class Cliente
{
    public int id { get; set; }
    public string? nome { get; set; }
    public string? email { get; set; }
}
