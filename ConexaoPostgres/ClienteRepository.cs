using Npgsql;

namespace ConexaoPostgres;

public class ClienteRepository
{
    private string connString = "Host=localhost;Username=postgres;Password=monica123;Database=cadastrodb";

    public void Listar()
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        // Cria um objeto da classe NpgsqlCommand, passando como argumentos a consulta SQL e o objeto de conexão
        using var cmd = new NpgsqlCommand("SELECT * FROM clientes ORDER BY id", conn);

        using var reader = cmd.ExecuteReader();    // reader é um objeto que lê os dados retornados pela consulta SQL

        Console.WriteLine("\nLista de clientes:");
        // Método Read() verifica se há linhas para serem lidas. Caso haja, retorna true e posiciona o cursor na próxima linha
        while (reader.Read())
            Console.WriteLine($"{reader["id"]} - {reader["nome"]} - {reader["email"]}");
    }

    public void Adicionar(Cliente cliente)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand($"INSERT INTO clientes (nome, email) VALUES ('{cliente.nome}', '{cliente.email}')", conn);
        using var reader = cmd.ExecuteReader();
        Console.WriteLine("Cliente adicionado com sucesso!");
    }

    public void Atualizar (Cliente cliente, int idAtt)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        using var cmd = new NpgsqlCommand($"UPDATE clientes SET nome = '{cliente.nome}', email = '{cliente.email}' WHERE id = {idAtt}", conn);
        using var reader = cmd.ExecuteReader();
        Console.WriteLine("Cliente atualizado com sucesso!");
    }

    public void Deletar(int idDel)
    {
        using var conn = new NpgsqlConnection(connString);
        conn.Open();
        using var cmd = new NpgsqlCommand($"DELETE FROM clientes WHERE id = {idDel}", conn);
        using var reader = cmd.ExecuteReader();
        Console.WriteLine("Cliente deletado com sucesso!");
    }
}
