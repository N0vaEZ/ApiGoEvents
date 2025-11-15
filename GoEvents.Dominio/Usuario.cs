using System.ComponentModel.DataAnnotations;

namespace GoEvents.Dominio;

public class Usuario
{
    public  int Id { get; set; }
    public string NomeUsuario { get; set; }
    public string EmailUsuario { get; set; }
    public string SenhaUsuario { get; set; }

    public Usuario(string nomeUsuario, string emailUsuario, string senhaUsuario)
    {
        NomeUsuario = nomeUsuario;
        EmailUsuario = emailUsuario;
        SenhaUsuario = senhaUsuario;
    }
}
