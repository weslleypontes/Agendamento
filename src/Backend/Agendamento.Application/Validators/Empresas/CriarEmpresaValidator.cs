
using System.Net.Mail;
using Agendamento.Application.Models.Empresas;

namespace Agendamento.Application.Validators.Empresas;

public sealed class CriarEmpresaValidator
{
    public IReadOnlyCollection<string> Validar(
        CriarEmpresaRequest request)
    {
        var erros = new List<string>();

        if (request is null)
        {
            erros.Add("Os dados da empresa são obrigatórios.");
            return erros;
        }

        // Empresa
        if (string.IsNullOrWhiteSpace(request.RazaoSocial))
            erros.Add("A razão social é obrigatória.");
        else if (request.RazaoSocial.Trim().Length > 200)
            erros.Add("A razão social deve possuir no máximo 200 caracteres.");

        if (string.IsNullOrWhiteSpace(request.NomeFantasia))
            erros.Add("O nome fantasia é obrigatório.");
        else if (request.NomeFantasia.Trim().Length > 150)
            erros.Add("O nome fantasia deve possuir no máximo 150 caracteres.");

        if (!DocumentoValido(request.Cnpj))
            erros.Add("O CNPJ da empresa é inválido.");

        if (request.Email?.Length > 150)
            erros.Add("O e-mail da empresa deve possuir no máximo 150 caracteres.");
        else if (!string.IsNullOrWhiteSpace(request.Email)
            && !EmailValido(request.Email))
            erros.Add("O e-mail da empresa é inválido.");

        if (request.Telefone?.Length > 20)
            erros.Add("O telefone da empresa deve possuir no máximo 20 caracteres.");

        // Administrador inicial
        if (string.IsNullOrWhiteSpace(request.NomeAdministrador))
            erros.Add("O nome do administrador é obrigatório.");
        else if (request.NomeAdministrador.Trim().Length > 200)
            erros.Add("O nome do administrador deve possuir no máximo 200 caracteres.");

        if (string.IsNullOrWhiteSpace(request.EmailAdministrador))
            erros.Add("O e-mail do administrador é obrigatório.");
        else if (request.EmailAdministrador.Trim().Length > 256)
            erros.Add("O e-mail do administrador deve possuir no máximo 256 caracteres.");
        else if (!EmailValido(request.EmailAdministrador))
            erros.Add("O e-mail do administrador é inválido.");

        if (string.IsNullOrWhiteSpace(request.SenhaAdministrador))
            erros.Add("A senha do administrador é obrigatória.");
        else if (request.SenhaAdministrador.Length < 8)
            erros.Add("A senha do administrador deve possuir no mínimo 8 caracteres.");
        else if (request.SenhaAdministrador.Length > 128)
            erros.Add("A senha do administrador deve possuir no máximo 128 caracteres.");

        if (string.IsNullOrWhiteSpace(request.ConfirmacaoSenhaAdministrador))
            erros.Add("A confirmação da senha é obrigatória.");
        else if (!string.Equals(
            request.SenhaAdministrador,
            request.ConfirmacaoSenhaAdministrador,
            StringComparison.Ordinal))
            erros.Add("A confirmação da senha não corresponde à senha informada.");

        // Primeira unidade
        if (request.PrimeiraUnidade is null)
        {
            erros.Add("Os dados da primeira unidade são obrigatórios.");
            return erros;
        }

        ValidarUnidade(request.PrimeiraUnidade, erros);

        return erros;
    }

    private static void ValidarUnidade(
        CriarUnidadeRequest unidade,
        ICollection<string> erros)
    {
        if (string.IsNullOrWhiteSpace(unidade.Nome))
            erros.Add("O nome da primeira unidade é obrigatório.");
        else if (unidade.Nome.Trim().Length > 150)
            erros.Add("O nome da unidade deve possuir no máximo 150 caracteres.");

        if (!string.IsNullOrWhiteSpace(unidade.Cnpj)
            && !DocumentoValido(unidade.Cnpj))
            erros.Add("O CNPJ da unidade é inválido.");

        if (unidade.Telefone?.Length > 20)
            erros.Add("O telefone da unidade deve possuir no máximo 20 caracteres.");

        if (unidade.Email?.Length > 150)
            erros.Add("O e-mail da unidade deve possuir no máximo 150 caracteres.");
        else if (!string.IsNullOrWhiteSpace(unidade.Email)
            && !EmailValido(unidade.Email))
            erros.Add("O e-mail da unidade é inválido.");

        if (unidade.Cep?.Length > 8)
            erros.Add("O CEP deve possuir no máximo 8 caracteres.");

        if (unidade.Logradouro?.Length > 200)
            erros.Add("O logradouro deve possuir no máximo 200 caracteres.");

        if (unidade.Numero?.Length > 20)
            erros.Add("O número deve possuir no máximo 20 caracteres.");

        if (unidade.Complemento?.Length > 100)
            erros.Add("O complemento deve possuir no máximo 100 caracteres.");

        if (unidade.Bairro?.Length > 100)
            erros.Add("O bairro deve possuir no máximo 100 caracteres.");

        if (unidade.Cidade?.Length > 100)
            erros.Add("A cidade deve possuir no máximo 100 caracteres.");

        if (!string.IsNullOrWhiteSpace(unidade.Estado)
            && unidade.Estado.Trim().Length != 2)
            erros.Add("O estado deve possuir exatamente 2 caracteres.");

        if (string.IsNullOrWhiteSpace(unidade.FusoHorario))
            erros.Add("O fuso horário da unidade é obrigatório.");
        else if (unidade.FusoHorario.Trim().Length > 100)
            erros.Add("O fuso horário deve possuir no máximo 100 caracteres.");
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

    private static bool DocumentoValido(string? documento)
    {
        if (string.IsNullOrWhiteSpace(documento))
            return false;

        var caracteresPermitidos = documento.All(c =>
            char.IsDigit(c) ||
            c == '.' ||
            c == '-' ||
            c == '/' ||
            char.IsWhiteSpace(c));

        if (!caracteresPermitidos)
            return false;

        var numeros = new string(
            documento.Where(char.IsDigit).ToArray());

        if (numeros.Length == 11)
            return CpfValido(numeros);

        if (numeros.Length == 14)
            return CnpjValido(numeros);

        return false;
    }

    private static bool CpfValido(string cpf)
    {
        if (cpf.All(c => c == cpf[0]))
            return false;

        var numeros = cpf.Select(c => c - '0').ToArray();

        var somaPrimeiro = 0;

        for (var i = 0; i < 9; i++)
            somaPrimeiro += numeros[i] * (10 - i);

        var restoPrimeiro = somaPrimeiro % 11;
        var primeiroDigito = restoPrimeiro < 2
            ? 0
            : 11 - restoPrimeiro;

        if (numeros[9] != primeiroDigito)
            return false;

        var somaSegundo = 0;

        for (var i = 0; i < 10; i++)
            somaSegundo += numeros[i] * (11 - i);

        var restoSegundo = somaSegundo % 11;
        var segundoDigito = restoSegundo < 2
            ? 0
            : 11 - restoSegundo;

        return numeros[10] == segundoDigito;
    }

    private static bool CnpjValido(string cnpj)
    {
        if (cnpj.All(c => c == cnpj[0]))
            return false;

        var numeros = cnpj.Select(c => c - '0').ToArray();

        int[] pesosPrimeiro =
            [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        int[] pesosSegundo =
            [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        var somaPrimeiro = numeros
            .Take(12)
            .Select((n, i) => n * pesosPrimeiro[i])
            .Sum();

        var restoPrimeiro = somaPrimeiro % 11;
        var primeiroDigito = restoPrimeiro < 2
            ? 0
            : 11 - restoPrimeiro;

        if (numeros[12] != primeiroDigito)
            return false;

        var somaSegundo = numeros
            .Take(13)
            .Select((n, i) => n * pesosSegundo[i])
            .Sum();

        var restoSegundo = somaSegundo % 11;
        var segundoDigito = restoSegundo < 2
            ? 0
            : 11 - restoSegundo;

        return numeros[13] == segundoDigito;
    }
}
