using GoEvents.Dominio;
using GoEvents.Servico.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GoEvents.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioServico _usuarioServico;
    
    public UsuarioController(IUsuarioServico usuarioServico)
    {   
        _usuarioServico = usuarioServico;
    }
        
    [HttpGet]
    public IActionResult Listar() => Ok(_usuarioServico.ObterTodos());

    [HttpGet("{id:int}")]
    public IActionResult Obter(int id)
    {
        var usuario = _usuarioServico.ObterPorId(id);
        if (usuario == null) return NotFound();
        return Ok(usuario);
    }

    [HttpPost]
    public IActionResult Criar([FromBody] Usuario usuario)
    {
        _usuarioServico.AdicionarUsuario(usuario.NomeUsuario, usuario.EmailUsuario, usuario.SenhaUsuario);
        return Ok(usuario);
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] Usuario usuario)
    {
        usuario.Id = id;
        _usuarioServico.AtualizarUsuario(usuario);
        return Ok(usuario);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id)
    {
        _usuarioServico.RemoverUsuario(id);
        return NoContent();
    }   
}