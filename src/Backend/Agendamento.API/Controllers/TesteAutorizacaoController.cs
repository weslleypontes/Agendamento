
using Agendamento.API.Authorization;
using Agendamento.Application.Seguranca.Permissoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agendamento.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class TesteAutorizacaoController : ControllerBase
{
    [HttpGet("autenticado")]
    public IActionResult TestarAutenticacao()
    {
        return Ok(new
        {
            mensagem = "Usuário autenticado com sucesso."
        });
    }

    [HttpGet("clientes")]
    [PermissaoRequerida(PermissaoCodigos.Cliente.Consultar)]
    public IActionResult TestarPermissaoClientes()
    {
        return Ok(new
        {
            mensagem = "Usuário possui permissão para consultar clientes."
        });
    }
}
