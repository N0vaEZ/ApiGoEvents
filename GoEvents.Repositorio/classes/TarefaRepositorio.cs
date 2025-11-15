using GoEvents.Dominio;
using GoEvents.Repositorio.interfaces;
using Microsoft.EntityFrameworkCore;

namespace GoEvents.Repositorio.classes;

public class TarefaRepositorio : ITarefaRepositorio
{
    private readonly GoEventsDbContext _context;

    public TarefaRepositorio(GoEventsDbContext context)
    {
        _context = context;
    }

    public void Salvar(Tarefa tarefa)
    {
        _context.Tarefas.Add(tarefa);
        _context.SaveChanges();
    }

    public List<Tarefa> ObterTodos()
    {
        return _context.Tarefas.AsNoTracking().ToList();
    }
    
    public Tarefa ObterPorId(int id) => _context.Tarefas.FirstOrDefault(x => x.Id == id);

    public void Atualizar(Tarefa tarefa)
    {
        _context.Tarefas.Update(tarefa);
        _context.SaveChanges();
    }
    
    public void Deletar(int idEvento)
    {
        var tarefa = _context.Tarefas.Find(idEvento);
        if (tarefa != null)
        {
            _context.Tarefas.Remove(tarefa);
            _context.SaveChanges();
        }
    }

    public List<Tarefa> ObterPorProjeto(int projetoId)
    {
        return _context.Tarefas
            .Where(t => t.ProjetoId == projetoId)
            .AsNoTracking()
            .ToList();
    }
}