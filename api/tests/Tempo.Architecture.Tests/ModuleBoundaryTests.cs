using System.Reflection;

using NetArchTest.Rules;

namespace Tempo.Architecture.Tests;

// Module projects are named Tempo.<Module>.<Layer>, and their namespaces follow the project names.
// Every module project must be referenced by this test project so that it lands in the output directory.
public class ModuleBoundaryTests
{
    private const string SharedKernel = "Tempo.SharedKernel";
    private const string Messaging = "Tempo.Messaging";
    private static readonly string[] Layers = ["Domain", "Application", "Infrastructure", "Contracts"];

    private static readonly string[] TempoAssemblies = Directory
        .GetFiles(AppContext.BaseDirectory, "Tempo.*.dll")
        .Select(Path.GetFileNameWithoutExtension)
        .OfType<string>()
        .ToArray();

    private static readonly string[] ModuleAssemblies = TempoAssemblies
        .Where(name => name.Split('.') is [_, _, var layer] && Layers.Contains(layer))
        .ToArray();

    public static TheoryData<string> Modules => new(ModuleAssemblies.Select(ModuleOf).Distinct());

    [Fact]
    public void Module_assemblies_are_discovered() => Assert.NotEmpty(ModuleAssemblies);

    [Theory]
    [MemberData(nameof(Modules))]
    public void Domain_depends_only_on_SharedKernel(string module)
    {
        var domain = $"Tempo.{module}.Domain";

        AssertNoDependency(domain, TempoAssemblies.Except([domain, SharedKernel]));
    }

    [Theory]
    [MemberData(nameof(Modules))]
    public void Application_does_not_depend_on_Infrastructure(string module) =>
        AssertNoDependency($"Tempo.{module}.Application", [$"Tempo.{module}.Infrastructure"]);

    [Theory]
    [MemberData(nameof(Modules))]
    public void Application_does_not_depend_on_Messaging(string module) =>
        AssertNoDependency($"Tempo.{module}.Application", [Messaging]);

    [Theory]
    [MemberData(nameof(Modules))]
    public void Modules_reference_each_other_only_through_Contracts(string module)
    {
        var otherModulesInternals = ModuleAssemblies
            .Where(name => ModuleOf(name) != module && !name.EndsWith(".Contracts", StringComparison.Ordinal));

        foreach (var assembly in ModuleAssemblies.Where(name => ModuleOf(name) == module))
        {
            AssertNoDependency(assembly, otherModulesInternals);
        }
    }

    [Fact]
    public void SharedKernel_depends_on_no_module() =>
        AssertNoDependency(SharedKernel, TempoAssemblies.Except([SharedKernel]));

    [Fact]
    public void Messaging_depends_on_no_module() =>
        AssertNoDependency(Messaging, ModuleAssemblies);

    private static string ModuleOf(string assemblyName) => assemblyName.Split('.')[1];

    private static void AssertNoDependency(string assemblyName, IEnumerable<string> forbidden)
    {
        var forbiddenNamespaces = forbidden.ToArray();
        if (forbiddenNamespaces.Length == 0)
        {
            return;
        }

        var result = Types.InAssembly(Assembly.Load(assemblyName))
            .ShouldNot()
            .HaveDependencyOnAny(forbiddenNamespaces)
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            $"Types in {assemblyName} depend on forbidden namespaces: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
