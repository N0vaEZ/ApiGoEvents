

using GoEvents.Dominio;

namespace GoEvents.Servico.interfaces;

public interface IUsuarioServico
{
    void AdicionarUsuario(string nome, string email, string senha);
    List<Usuario> ObterTodos();
    Usuario ObterPorId(int id);
    void AtualizarUsuario(Usuario usuario);
    void RemoverUsuario(int id);
}