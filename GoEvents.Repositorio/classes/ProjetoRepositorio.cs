using GoEvents.Dominio;
using GoEvents.Repositorio.interfaces;
using Microsoft.EntityFrameworkCore;

namespace GoEvents.Repositorio.classes;

public class ProjetoRepositorio : IProjetoRepositorio
{
    private readonly GoEventsDbContext _context;

    public ProjetoRepositorio(GoEventsDbContext context)
    {
        _context = context;
    }   
    public void Salvar(Projeto projeto)
    {
        _context.Projetos.Add(projeto);
        _context.SaveChanges();
    }
    
    public Projeto ObterPorId(int id) => _context.Projetos.FirstOrDefault(x => x.Id == id);

    public List<Projeto> ObterTodos() 
    {
        return _context.Projetos.AsNoTracking().ToList();
    }
    
    public void Atualizar(Projeto projeto)
    {
        _context.Projetos.Update(projeto);
        _context.SaveChanges();
    }
    
    public void Deletar(int idProjeto)
    {
        var projeto = _context.Usuarios.Find(idProjeto);
        if (projeto != null)
        {
            _context.Usuarios.Remove(projeto);
            _context.SaveChanges();
        }
    }
}