namespace GoEvents.Servico.interfaces;
using GoEvents.Dominio;
public interface IProjetoServico
{
    List<Projeto> ObterTodos();
    Projeto ObterPorId(int id);
    void AdicionarProjeto(Projeto projeto);
    void AtualizarProjeto(Projeto projeto);
    void RemoverProjeto(int id);
}