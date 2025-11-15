using GoEvents.Dominio;
using GoEvents.Repositorio.interfaces;
using Microsoft.EntityFrameworkCore;

namespace GoEvents.Repositorio.classes;

public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly GoEventsDbContext _context;

    public UsuarioRepositorio(GoEventsDbContext context)
    {
        _context = context;
    }
    
    public void Salvar(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        _context.SaveChanges();
    }
    
    public List<Usuario> ObterTodos() 
    {
        return _context.Usuarios.AsNoTracking().ToList();
    }

    public Usuario ObterPorEmail(string email) 
    {
        return _context.Usuarios.FirstOrDefault(u => u.EmailUsuario == email);
    }
    
    public Usuario ObterPorId(int id) 
    {
        return _context.Usuarios.FirstOrDefault(u => u.Id == id);
    }

    public void Atualizar(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        _context.SaveChanges();
    }

    public void Deletar(int idUsuario)
    {
        var usuario = _context.Usuarios.Find(idUsuario);
        if (usuario != null)
        {
            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();
        }
    }
}
