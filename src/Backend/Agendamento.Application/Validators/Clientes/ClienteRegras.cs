using System.Net.Mail;

namespace Agendamento.Application.Validators.Clientes;

/// <summary>
/// Regras compartilhadas entre o cadastro e a atualização de clientes.
/// </summary>
public static class ClienteRegras
{
    public const string PessoaFisica = "FISICA";
    public const string PessoaJuridica = "JURIDICA";

    public static string NormalizarTipoPessoa(string? tipoPessoa) =>
        (tipoPessoa ?? string.Empty).Trim().ToUpperInvariant();

    // Remove a máscara. Letras são mantidas por causa do CNPJ alfanumérico.
    public static string? NormalizarDocumento(string? documento)
    {
        if (string.IsNullOrWhiteSpace(documento))
            return null;

        var caracteres = documento
            .Where(c => c is not ('.' or '-' or '/') && !char.IsWhiteSpace(c))
            .ToArray();

        return new string(caracteres).ToUpperInvariant();
    }

    public static IReadOnlyCollection<string> Validar(
        string? tipoPessoa,
        string? nome,
        string? telefone,
        string? email,
        string? documento,
        DateOnly? dataNascimento,
        string? observacoes)
    {
        var erros = new List<string>();
        var tipo = NormalizarTipoPessoa(tipoPessoa);

        if (tipo is not (PessoaFisica or PessoaJuridica))
            erros.Add("O tipo de pessoa deve ser FISICA ou JURIDICA.");

        if (string.IsNullOrWhiteSpace(nome))
            erros.Add("O nome do cliente é obrigatório.");
        else if (nome.Trim().Length > 200)
            erros.Add("O nome do cliente deve possuir no máximo 200 caracteres.");

        if (telefone?.Trim().Length > 20)
            erros.Add("O telefone deve possuir no máximo 20 caracteres.");

        if (!string.IsNullOrWhiteSpace(email))
        {
            if (email.Trim().Length > 150)
                erros.Add("O e-mail deve possuir no máximo 150 caracteres.");
            else if (!EmailValido(email.Trim()))
                erros.Add("O e-mail do cliente é inválido.");
        }

        var numero = NormalizarDocumento(documento);

        if (numero is not null)
        {
            if (tipo == PessoaFisica && !CpfValido(numero))
                erros.Add("O CPF informado é inválido.");
            else if (tipo == PessoaJuridica && !CnpjValido(numero))
                erros.Add("O CNPJ informado é inválido.");
        }

        if (dataNascimento > DateOnly.FromDateTime(DateTime.UtcNow))
            erros.Add("A data de nascimento não pode ser futura.");

        if (observacoes?.Trim().Length > 1000)
            erros.Add("As observações devem possuir no máximo 1000 caracteres.");

        return erros;
    }

    private static bool EmailValido(string email) =>
        MailAddress.TryCreate(email, out var endereco) &&
        string.Equals(endereco.Address, email, StringComparison.OrdinalIgnoreCase);

    private static bool CpfValido(string cpf)
    {
        if (cpf.Length != 11 ||
            !cpf.All(char.IsAsciiDigit) ||
            cpf.All(c => c == cpf[0]))
            return false;

        return cpf[9] - '0' == Digito(cpf, [10, 9, 8, 7, 6, 5, 4, 3, 2]) &&
               cpf[10] - '0' == Digito(cpf, [11, 10, 9, 8, 7, 6, 5, 4, 3, 2]);
    }

    // Aceita o CNPJ numérico e o alfanumérico:
    // 12 posições com letras ou números + 2 dígitos verificadores.
    private static bool CnpjValido(string cnpj)
    {
        if (cnpj.Length != 14 ||
            !cnpj[..12].All(char.IsAsciiLetterOrDigit) ||
            !cnpj[12..].All(char.IsAsciiDigit) ||
            cnpj.All(c => c == cnpj[0]))
            return false;

        return cnpj[12] - '0' == Digito(cnpj, [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]) &&
               cnpj[13] - '0' == Digito(cnpj, [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]);
    }

    // Módulo 11. Cada caractere vale o seu código ASCII menos 48.
    private static int Digito(string documento, int[] pesos)
    {
        var resto = pesos.Select((peso, i) => (documento[i] - '0') * peso).Sum() % 11;

        return resto < 2 ? 0 : 11 - resto;
    }
}
