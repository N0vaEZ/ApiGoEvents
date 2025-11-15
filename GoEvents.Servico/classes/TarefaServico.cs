using GoEvents.Dominio;
using GoEvents.Repositorio.interfaces;
using GoEvents.Servico.interfaces;

namespace GoEvents.Servico.classes;

public class TarefaServico : ITarefaServico
{
    private readonly ITarefaRepositorio _repositorio;

    public TarefaServico(ITarefaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public void AdicionarTarefa(Tarefa tarefa) => _repositorio.Salvar(tarefa);

    public List<Tarefa> ObterTodos() =>  _repositorio.ObterTodos();

    public Tarefa ObterPorId(int id) =>  _repositorio.ObterPorId(id);

    public void RemoverTarefa(int id) => _repositorio.Deletar(id);
    
    public List<Tarefa> ObterPorProjeto(int projetoId) => _repositorio.ObterPorProjeto(projetoId);
}