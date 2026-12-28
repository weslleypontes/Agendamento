
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Agendamento.API.Swagger;

public sealed class SwaggerAuthorizeOperationFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var atributos = context.MethodInfo.DeclaringType!
            .GetCustomAttributes(true)
            .Concat(context.MethodInfo.GetCustomAttributes(true));

        var permiteAnonimo = atributos
            .OfType<AllowAnonymousAttribute>()
            .Any();

        if (permiteAnonimo)
        {
            operation.Security?.Clear();
            return;
        }

        operation.Security ??= [];

        operation.Security.Add(
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(
                    "Bearer",
                    context.Document)] = []
            });
    }
}
