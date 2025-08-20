using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args)
    {
        // Certifique-se de que o banco de dados foi criado
        using (var db = new ContatosDBContext())
        {
            db.Database.EnsureCreated();
        }

        MenuPrincipal();
    }

    public static void MenuPrincipal()
    {
        bool sair = false;
        while (!sair)
        {
            Console.Clear();
            Console.WriteLine("--- Gerenciador de Contatos ---");
            Console.WriteLine("1. Adicionar Contato");
            Console.WriteLine("2. Listar Contatos");
            Console.WriteLine("3. Sair");
            Console.Write("Escolha uma opção: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarContato();
                    break;
                case "2":
                    ListarContatos();
                    break;
                case "3":
                    sair = true;
                    break;
                default:
                    Console.WriteLine("Opção inválida. Pressione qualquer tecla para continuar.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    public static void AdicionarContato()
    {
        Console.Clear();
        Console.WriteLine("--- Adicionar Novo Contato ---");
        Console.Write("Nome: ");
        var nome = Console.ReadLine();
        Console.Write("Telefone: ");
        var telefone = Console.ReadLine();
        Console.Write("Email: ");
        var email = Console.ReadLine();

        using (var db = new ContatosDBContext())
        {
            var novoContato = new Contato
            {
                Nome = nome,
                Telefone = telefone,
                Email = email
            };
            db.Contatos.Add(novoContato);
            db.SaveChanges();
            Console.WriteLine("\nContato adicionado com sucesso!");
            Console.WriteLine("Pressione qualquer tecla para continuar.");
            Console.ReadKey();
        }
    }

    public static void ListarContatos()
    {
        Console.Clear();
        Console.WriteLine("--- Lista de Contatos ---");
        using (var db = new ContatosDBContext())
        {
            var contatos = db.Contatos.ToList();
            if (!contatos.Any())
            {
                Console.WriteLine("Nenhum contato cadastrado.");
            }
            else
            {
                foreach (var contato in contatos)
                {
                    Console.WriteLine($"ID: {contato.Id}, Nome: {contato.Nome}, Telefone: {contato.Telefone}, Email: {contato.Email}");
                }
            }
        }
        Console.WriteLine("\nPressione qualquer tecla para continuar.");
        Console.ReadKey();
    }
}