using GoEvents.Dominio;

namespace GoEvents.Repositorio.interfaces;

public interface ITarefaRepositorio
{
    void Salvar(Tarefa tarefa);
    Tarefa ObterPorId(int id);
    List<Tarefa> ObterPorProjeto(int projetoId);
    void  Deletar(int id);
    List<Tarefa> ObterTodos();
}