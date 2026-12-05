using System.Reflection;
using BlindSpend.Api.Controllers;
using BlindSpend.Application.Privacy;
using BlindSpend.Infrastructure;
using Microsoft.Extensions.AI;

namespace BlindSpend.UnitTests.Architecture;

// Rules of CLAUDE.md enforced by reflection: they fail the build as soon as someone breaks them.
public class PrivacyArchitectureTests
{
    private static readonly Assembly[] ProductionAssemblies =
    [
        typeof(PrivacyFilter).Assembly,         // Application
        typeof(DependencyInjection).Assembly,   // Infrastructure
        typeof(SyncController).Assembly,        // Api
    ];

    private const BindingFlags AllMembers =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    [Fact]
    public void IChatClient_OnlyPrivacyFilterDependsOnIt()
    {
        // Arrange
        var types = ProductionAssemblies.SelectMany(a => a.GetTypes());

        // Act: any class receiving or keeping an IChatClient could send data to the model unfiltered.
        var consumers = types
            .Where(t => t.GetConstructors(AllMembers).Any(c => c.GetParameters().Any(p => p.ParameterType == typeof(IChatClient)))
                || t.GetFields(AllMembers).Any(f => f.FieldType == typeof(IChatClient)))
            .ToList();

        // Assert
        Assert.Equal([typeof(PrivacyFilter)], consumers);
    }

    [Theory]
    [InlineData("BlindSpend.Domain", new string[0])]
    [InlineData("BlindSpend.Application", new[] { "BlindSpend.Domain" })]
    public void Layers_ReferenceOnlyInnerLayers(string assemblyName, string[] allowed)
    {
        // Arrange
        var assembly = Assembly.Load(assemblyName);

        // Act
        var blindSpendReferences = assembly.GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(n => n.StartsWith("BlindSpend.", StringComparison.Ordinal))
            .ToList();

        // Assert: dependencies point inward only (Clean Architecture).
        Assert.Equal(allowed.Order(), blindSpendReferences.Order());
    }

    [Fact]
    public void Application_DoesNotReferenceEntityFrameworkOrOllama()
    {
        // Act
        var references = typeof(PrivacyFilter).Assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        // Assert: Application only knows abstractions.
        Assert.DoesNotContain(references, n => n.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.Ordinal));
        Assert.DoesNotContain(references, n => n.StartsWith("OllamaSharp", StringComparison.Ordinal));
        Assert.DoesNotContain(references, n => n.StartsWith("Microsoft.ML", StringComparison.Ordinal));
    }
}
