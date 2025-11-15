using GoEvents.Dominio;

namespace GoEvents.Repositorio.interfaces;

public interface IUsuarioRepositorio
{
    void Salvar(Usuario usuario);
    List <Usuario> ObterTodos();
    Usuario ObterPorEmail(string email);
    Usuario ObterPorId(int id);
    void Atualizar(Usuario usuario);
    void Deletar(int id);
}