
namespace CadastroEF.Repositories;
using CadastroEF.Data.DataContext;
using CadastroEF.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

public class ClienteRepository
{
    public void Listar()
    {
        try
        {
            using var db = new CadastroDataContext();
            var clientes = db.Clientes.ToList();
            Console.WriteLine("\nLista de clientes:");
            foreach (var cliente in clientes)
            {
                Console.WriteLine($"{cliente.id} - {cliente.nome} - {cliente.email}");
            }
        }
        catch (Npgsql.NpgsqlException ex)
        {
            Console.WriteLine($"Erro de banco de dados: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    public void Adicionar(Cliente cliente)
    {
        try
        {
            using var db = new CadastroDataContext();
            db.Clientes.Add(cliente);
            db.SaveChanges();
            Console.WriteLine("Cliente adicionado com sucesso!");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Falha ao adicionar cliente: {ex.Message}");
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }


    public void Atualizar(Cliente clienteAtt, int idAtt)
    {
        try
        {
            using var db = new CadastroDataContext();
            var clienteAtual = db.Clientes.Find(idAtt);
            if (clienteAtual != null)
            {
                clienteAtual.nome = clienteAtt.nome;
                clienteAtual.email = clienteAtt.email;
                db.SaveChanges();
                Console.WriteLine("Cliente atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado!");
            }
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Falha ao atualizar cliente com id {idAtt}: {ex.Message}");
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"Erro de banco de dados ao atualizar cliente com id {idAtt}: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado ao atualizar cliente com id {idAtt}: {ex.Message}");
        }
    }

    public void Deletar(int idDel)
    {
        try
        {
            using var db = new CadastroDataContext();
            var clienteDel = db.Clientes.Find(idDel);
            if (clienteDel != null)
            {
                db.Clientes.Remove(clienteDel);
                db.SaveChanges();
                Console.WriteLine("Cliente deletado com sucesso!");
            }
            else
            {
                Console.WriteLine("Cliente não encontrado!");
            }
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Falha ao deletar cliente com id {idDel}: {ex.Message}");
        }
        catch (NpgsqlException ex)
        {
            Console.WriteLine($"Erro de banco de dados ao deletar cliente com id {idDel}: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado ao deletar cliente com id {idDel}: {ex.Message}");
        }
    }
}
