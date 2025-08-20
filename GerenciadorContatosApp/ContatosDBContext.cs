using Microsoft.EntityFrameworkCore;

// Está é a classe que representa a sua tabela 'Contatos'
public class Contato
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
}

// Esta é a classe que representa o seu banco de dados
public class ContatosDBContext : DbContext
{
    // Esta propriedade DbSet representa a coleção de Contatos
    public DbSet<Contato> Contatos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Use sua string de conexão real aqui
        optionsBuilder.UseSqlServer("Server=DESKTOP-BKQCSL8;Database=GerenciadorDeContatosDB;Trusted_Connection=True;TrustServerCertificate=True");
    }
}