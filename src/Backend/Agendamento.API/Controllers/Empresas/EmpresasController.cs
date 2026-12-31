
using Agendamento.Application.Interfaces.Empresas;
using Agendamento.Application.Models.Empresas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Agendamento.API.Controllers.Empresas;

[ApiController]
[Route("api/empresas")]
public sealed class EmpresasController : ControllerBase
{
    private readonly IEmpresaService _empresaService;

    public EmpresasController(IEmpresaService empresaService)
    {
        _empresaService = empresaService;
    }

    [HttpPost]
    //[AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(
        [FromBody] CriarEmpresaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var empresa = await _empresaService.CriarAsync(
                request,
                cancellationToken);

            return Created(
                $"/api/empresas/{empresa.Id}",
                new
                {
                    empresa.Id,
                    empresa.RazaoSocial,
                    empresa.NomeFantasia,
                    Documento = empresa.Cnpj,
                    empresa.Email,
                    empresa.Telefone
                });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }
}
