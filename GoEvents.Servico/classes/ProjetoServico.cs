using GoEvents.Dominio;
using GoEvents.Servico.interfaces;

namespace GoEvents.Servico.classes;
using GoEvents.Repositorio.interfaces;
public class ProjetoServico : IProjetoServico
{
    private readonly IProjetoRepositorio _repositorio;
    public ProjetoServico(IProjetoRepositorio repositorio) => _repositorio = repositorio;
    public List<Projeto> ObterTodos() => _repositorio.ObterTodos();
    public Projeto ObterPorId(int id) => _repositorio.ObterPorId(id);
    public void AdicionarProjeto(Projeto projeto) => _repositorio.Salvar(projeto);
    public void AtualizarProjeto(Projeto projeto) => _repositorio.Atualizar(projeto);
    public void RemoverProjeto(int id) => _repositorio.Deletar(id);
}