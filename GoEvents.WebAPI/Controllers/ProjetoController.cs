using GoEvents.Dominio;
using Microsoft.AspNetCore.Mvc;
using GoEvents.Servico.interfaces;
namespace GoEvents.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjetoController : ControllerBase
{
    private readonly IProjetoServico _projetoServico;
    public ProjetoController(IProjetoServico projetoServico) => _projetoServico = projetoServico;
    
    [HttpGet]
    public IActionResult Listar() => Ok(_projetoServico.ObterTodos());
    
    [HttpPost]
    public IActionResult Criar([FromBody] Projeto projeto)
    {
        _projetoServico.AdicionarProjeto(projeto);
        return Ok(projeto);
    }
}