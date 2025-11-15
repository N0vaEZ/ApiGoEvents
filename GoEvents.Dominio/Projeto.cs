using System.ComponentModel.DataAnnotations;

namespace GoEvents.Dominio;

public class Projeto
{
    public int  Id { get; set; }
    public string NomeProjeto { get; set; }
    public string NomeRepresentante { get; set; }
    
    public string EmailRepresentante { get; set; }
    public DateTime PrevisaoTermino { get; set; }
    
    public Projeto(string nomeProjeto, string nomeRepresentante, string emailRepresentante, DateTime previsaoTermino)
    {
        NomeProjeto = nomeProjeto;
        NomeRepresentante = nomeRepresentante;
        EmailRepresentante = emailRepresentante;
        PrevisaoTermino = previsaoTermino;
    }   
}

