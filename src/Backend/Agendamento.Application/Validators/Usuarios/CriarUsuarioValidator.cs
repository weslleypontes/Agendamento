
using System.Net.Mail;
using Agendamento.Application.Models.Usuarios;

namespace Agendamento.Application.Validators.Usuarios;

public sealed class CriarUsuarioValidator
{
    public IReadOnlyCollection<string> Validar(
        CriarUsuarioRequest request)
    {
        var erros = new List<string>();

        if (request is null)
        {
            erros.Add("Os dados do usuário são obrigatórios.");
            return erros;
        }

        // Dados do usuário
        if (string.IsNullOrWhiteSpace(request.Nome))
            erros.Add("O nome do usuário é obrigatório.");
        else if (request.Nome.Trim().Length > 200)
            erros.Add("O nome do usuário deve possuir no máximo 200 caracteres.");

        if (string.IsNullOrWhiteSpace(request.Email))
            erros.Add("O e-mail do usuário é obrigatório.");
        else if (request.Email.Trim().Length > 256)
            erros.Add("O e-mail deve possuir no máximo 256 caracteres.");
        else if (!EmailValido(request.Email))
            erros.Add("O e-mail do usuário é inválido.");

        // Senha
        if (string.IsNullOrWhiteSpace(request.Senha))
            erros.Add("A senha é obrigatória.");
        else if (request.Senha.Length < 8)
            erros.Add("A senha deve possuir no mínimo 8 caracteres.");
        else if (request.Senha.Length > 128)
            erros.Add("A senha deve possuir no máximo 128 caracteres.");

        if (string.IsNullOrWhiteSpace(request.ConfirmacaoSenha))
            erros.Add("A confirmação da senha é obrigatória.");
        else if (!string.Equals(
            request.Senha,
            request.ConfirmacaoSenha,
            StringComparison.Ordinal))
            erros.Add("A confirmação da senha não corresponde à senha informada.");

        // Unidades
        if (request.UnidadesIds is null)
            erros.Add("A lista de unidades é obrigatória.");
        else if (request.UnidadesIds.Count == 0)
            erros.Add("Selecione pelo menos uma unidade.");
        else
        {
            if (request.UnidadesIds.Any(id => id == Guid.Empty))
                erros.Add("A lista contém uma unidade inválida.");

            if (request.UnidadesIds.Distinct().Count() != request.UnidadesIds.Count)
                erros.Add("Não é permitido informar unidades duplicadas.");
        }

        // Perfis
        if (request.PerfisIds is null)
            erros.Add("A lista de perfis é obrigatória.");
        else if (request.PerfisIds.Count == 0)
            erros.Add("Selecione pelo menos um perfil.");
        else
        {
            if (request.PerfisIds.Any(id => id == Guid.Empty))
                erros.Add("A lista contém um perfil inválido.");

            if (request.PerfisIds.Distinct().Count() != request.PerfisIds.Count)
                erros.Add("Não é permitido informar perfis duplicados.");
        }

        // Profissional
        if (request.ProfissionalId == Guid.Empty)
            erros.Add("O profissional informado é inválido.");

        return erros;
    }

    private static bool EmailValido(string email)
    {
        try
        {
            var endereco = new MailAddress(email.Trim());

            return string.Equals(
                endereco.Address,
                email.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
