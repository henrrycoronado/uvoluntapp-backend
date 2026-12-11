using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Contract;

/// <summary>
/// El contrato registrado (contracts/openapi.yaml) debe declarar exactamente las operaciones
/// que exponen los controladores: mismo método HTTP y misma ruta. Los clientes web y móvil
/// generan su cliente desde ese archivo, así que una diferencia rompe la integración.
/// </summary>
[Trait("Module", "Core")]
[Trait("Layer", "Contract")]
[Trait("HU", "Transversal")]
public sealed partial class OpenApiContractTests
{
    private const string BasePath = "api/v1";

    [Fact]
    public void RegisteredContractMatchesTheControllers()
    {
        var implemented = ControllerOperations();
        var documented = ContractOperations(File.ReadAllLines(ContractPath()));

        var missingInContract = implemented.Except(documented).Order().ToList();
        var missingInApi = documented.Except(implemented).Order().ToList();

        Assert.True(
            missingInContract.Count == 0 && missingInApi.Count == 0,
            $"Sin documentar en openapi.yaml: [{string.Join(", ", missingInContract)}]. "
            + $"Documentadas sin implementar: [{string.Join(", ", missingInApi)}].");
        Assert.NotEmpty(implemented);
    }

    private static HashSet<string> ControllerOperations()
    {
        var operations = new HashSet<string>(StringComparer.Ordinal);
        var controllers = typeof(Program).Assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsClass: true } && typeof(ControllerBase).IsAssignableFrom(t));
        foreach (var controller in controllers)
        {
            var prefix = controller.GetCustomAttribute<RouteAttribute>()?.Template ?? string.Empty;
            foreach (var action in controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                foreach (var http in action.GetCustomAttributes<HttpMethodAttribute>())
                {
                    var template = string.IsNullOrEmpty(http.Template) ? prefix : $"{prefix}/{http.Template}";
                    foreach (var method in http.HttpMethods)
                    {
                        operations.Add($"{method.ToUpperInvariant()} {Normalize(template)}");
                    }
                }
            }
        }

        return operations;
    }

    private static HashSet<string> ContractOperations(string[] lines)
    {
        var operations = new HashSet<string>(StringComparer.Ordinal);
        var inPaths = false;
        string? path = null;
        foreach (var line in lines)
        {
            if (!line.StartsWith(' ') && line.Length > 0)
            {
                inPaths = line.StartsWith("paths:", StringComparison.Ordinal);
                path = null;
                continue;
            }

            if (!inPaths)
            {
                continue;
            }

            var pathMatch = PathLine().Match(line);
            if (pathMatch.Success)
            {
                path = Normalize(pathMatch.Groups[1].Value);
                continue;
            }

            var methodMatch = MethodLine().Match(line);
            if (path is not null && methodMatch.Success)
            {
                operations.Add($"{methodMatch.Groups[1].Value.ToUpperInvariant()} {path}");
            }
        }

        return operations;
    }

    // Quita el prefijo de la API y unifica los parámetros: {programId:guid} y {id} cuentan como {}.
    private static string Normalize(string route)
    {
        var trimmed = route.Trim('/');
        if (trimmed.StartsWith(BasePath, StringComparison.OrdinalIgnoreCase))
        {
            trimmed = trimmed[BasePath.Length..].Trim('/');
        }

        return "/" + RouteParameter().Replace(trimmed, "{}");
    }

    private static string ContractPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Uvoluntapp.Backend.slnx")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return Path.Combine(directory.FullName, "contracts", "openapi.yaml");
    }

    [GeneratedRegex(@"^  (/[^:\s]*):\s*$")]
    private static partial Regex PathLine();

    [GeneratedRegex(@"^    (get|put|post|delete|patch):\s*$")]
    private static partial Regex MethodLine();

    [GeneratedRegex(@"\{[^}]+\}")]
    private static partial Regex RouteParameter();
}
