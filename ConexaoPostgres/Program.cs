using ConexaoPostgres;
using Npgsql;   //Importa o namespace do Npgsql


var repo = new ClienteRepository();
Cliente cliente = new Cliente() { nome = "Girafales", email = "girafa@gmail.com" };
int entrada;

do
{
    Console.WriteLine("\nEscolha uma opção:");
    Console.WriteLine("1 - Listar clientes");
    Console.WriteLine("2 - Adicionar cliente");
    Console.WriteLine("3 - Atualizar cliente");
    Console.WriteLine("4 - Deletar cliente");
    Console.WriteLine("0 - Sair\n");
    entrada = Convert.ToInt32(Console.ReadLine());

    switch (entrada)
    {
        case 1:
            repo.Listar();
            break;
        case 2:
            Console.WriteLine("Informe o nome do cliente: ");
            cliente.nome = Console.ReadLine();
            Console.WriteLine("Informe o email do cliente: ");
            cliente.email = Console.ReadLine();
            repo.Adicionar(cliente);
            break;
        case 3:
            Console.WriteLine("Informe o ID do cliente que deseja atualizar: ");
            int idAtt = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Informe o novo nome do cliente: ");
            cliente.nome = Console.ReadLine();
            Console.WriteLine("Informe o novo email do cliente: ");
            cliente.email = Console.ReadLine();
            repo.Atualizar(cliente, idAtt);
            break;
        case 4:
            Console.WriteLine("Informe o ID do cliente que deseja deletar: ");
            int idDel = Convert.ToInt32(Console.ReadLine());
            repo.Deletar(idDel);
            break;
        default:
            if (entrada == 0)
                Console.WriteLine("Encerrando...");
            else 
                Console.WriteLine("Opção inválida!");
            break;


    }

} while (entrada != 0);
