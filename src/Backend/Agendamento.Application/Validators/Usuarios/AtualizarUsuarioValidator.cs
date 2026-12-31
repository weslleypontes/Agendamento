using Agendamento.Application.Models.Usuarios;

namespace Agendamento.Application.Validators.Usuarios;

public sealed class AtualizarUsuarioValidator
{
    public IReadOnlyCollection<string> Validar(
        AtualizarUsuarioRequest request)
    {
        var erros = new List<string>();

        if (request is null)
        {
            erros.Add("Os dados do usuário são obrigatórios.");
            return erros;
        }

        if (string.IsNullOrWhiteSpace(request.Nome))
        {
            erros.Add("O nome do usuário é obrigatório.");
        }
        else if (request.Nome.Trim().Length > 200)
        {
            erros.Add(
                "O nome do usuário deve possuir no máximo 200 caracteres.");
        }

        if (request.UnidadesIds is null)
        {
            erros.Add("A lista de unidades é obrigatória.");
        }
        else if (request.UnidadesIds.Count == 0)
        {
            erros.Add("Selecione pelo menos uma unidade.");
        }
        else
        {
            if (request.UnidadesIds.Any(id => id == Guid.Empty))
                erros.Add("A lista contém uma unidade inválida.");

            if (request.UnidadesIds.Distinct().Count() !=
                request.UnidadesIds.Count)
            {
                erros.Add("Não é permitido informar unidades duplicadas.");
            }
        }

        if (request.PerfisIds is null)
        {
            erros.Add("A lista de perfis é obrigatória.");
        }
        else if (request.PerfisIds.Count == 0)
        {
            erros.Add("Selecione pelo menos um perfil.");
        }
        else
        {
            if (request.PerfisIds.Any(id => id == Guid.Empty))
                erros.Add("A lista contém um perfil inválido.");

            if (request.PerfisIds.Distinct().Count() !=
                request.PerfisIds.Count)
            {
                erros.Add("Não é permitido informar perfis duplicados.");
            }
        }

        if (request.ProfissionalId == Guid.Empty)
            erros.Add("O profissional informado é inválido.");

        return erros;
    }
}