namespace GoEvents.Repositorio.interfaces;
using GoEvents.Dominio;

public interface IProjetoRepositorio 
{
    List<Projeto> ObterTodos();
    Projeto ObterPorId(int id);
    void Salvar(Projeto projeto);
    void Atualizar(Projeto projeto);
    void Deletar(int id);
}