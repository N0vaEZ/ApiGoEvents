using GoEvents.Dominio;
using GoEvents.Repositorio.interfaces;
using GoEvents.Servico.interfaces;

namespace GoEvents.Servico.classes;

public class UsuarioServico : IUsuarioServico
{
    private readonly IUsuarioRepositorio _repositorio;

    public UsuarioServico(IUsuarioRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public void AdicionarUsuario(string nome, string email, string senha)
    {
        var usuario = new Usuario(nome, email, senha);
        _repositorio.Salvar(usuario);
    }
    
    public List<Usuario> ObterTodos() =>  _repositorio.ObterTodos();

    public Usuario ObterPorId(int id) =>   _repositorio.ObterPorId(id);
    
    public void AtualizarUsuario(Usuario usuario) =>   _repositorio.Atualizar(usuario);

    public void RemoverUsuario(int id) => _repositorio.Deletar(id);
}