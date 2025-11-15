using GoEvents.Dominio;
using GoEvents.Servico.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GoEvents.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TarefaController : ControllerBase
{
    private readonly ITarefaServico _tarefaServico;

    public TarefaController(ITarefaServico tarefaServico)
    {
        _tarefaServico = tarefaServico;
    }

    [HttpGet]
    public IActionResult Listar() => Ok(_tarefaServico.ObterTodos());

    [HttpGet("{id}")]
    public IActionResult ProProjeto(int projetoId) => Ok(_tarefaServico.ObterPorId(projetoId));
    
    [HttpPost]
    public IActionResult Criar([FromBody] Tarefa tarefa)
    {
        _tarefaServico.AdicionarTarefa(tarefa);
        return Ok(tarefa);
    }
    
}