namespace GoEvents.Repositorio;
using GoEvents.Dominio;

using Microsoft.EntityFrameworkCore;

public class GoEventsDbContext : DbContext
{
    public GoEventsDbContext(DbContextOptions<GoEventsDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Projeto> Projetos { get; set; }
    public DbSet<Tarefa> Tarefas { get; set; }
}
