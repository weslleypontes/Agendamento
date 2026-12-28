
namespace Agendamento.Infrastructure.Configurations;

public sealed class JwtConfiguration
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 30;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Issuer))
            throw new InvalidOperationException(
                "A configuração Jwt:Issuer não foi informada.");

        if (string.IsNullOrWhiteSpace(Audience))
            throw new InvalidOperationException(
                "A configuração Jwt:Audience não foi informada.");

        if (string.IsNullOrWhiteSpace(SecretKey))
            throw new InvalidOperationException(
                "A configuração Jwt:SecretKey não foi informada.");

        if (System.Text.Encoding.UTF8.GetByteCount(SecretKey) < 32)
            throw new InvalidOperationException(
                "A chave JWT deve possuir pelo menos 32 bytes.");

        if (ExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "A validade do token JWT deve ser maior que zero.");
    }
}
