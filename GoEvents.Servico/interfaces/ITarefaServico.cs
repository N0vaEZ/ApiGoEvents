namespace GoEvents.Servico.interfaces;
using GoEvents.Dominio;
public interface ITarefaServico
{
    List<Tarefa> ObterTodos();
    List<Tarefa> ObterPorProjeto(int projetoId);
    Tarefa ObterPorId(int id);
    void AdicionarTarefa(Tarefa tarefa);
    void RemoverTarefa(int id);
}