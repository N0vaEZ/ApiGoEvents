namespace GoEvents.Dominio;

public class Tarefa
{
    public int Id { get; set; }
    public string NomeTarefa { get; set; }
    public int ProjetoId { get; set; }    
    public Projeto Projeto { get; set; }
}
