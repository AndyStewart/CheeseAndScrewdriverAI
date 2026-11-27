using System.Reflection;
using System.Xml.Linq;
using Architecture = ArchUnitNET.Domain.Architecture;
using ArchLoader = ArchUnitNET.Loader.ArchLoader;
using ArchUnitNET.xUnit;
using CheeseAndScrewdriver.ProductBrowsing;
using CheeseAndScrewdriver.Web.Data;
using Microsoft.EntityFrameworkCore;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace CheeseAndScrewdriver.ArchitectureTests;

public class ArchitectureTests
{
    private const string _rootNamespace = "CheeseAndScrewdriver";
    private static readonly Assembly _domain = typeof(Product).Assembly;
    private static readonly Architecture _architecture = new ArchLoader()
        .LoadAssemblies(_domain, typeof(Program).Assembly)
        .Build();

    [Fact]
    public void Domain_has_no_project_or_runtime_package_references()
    {
        var project = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "DomainProject.xml"));

        Assert.Empty(project.Descendants("ProjectReference"));
        Assert.Empty(project.Descendants("PackageReference"));
        Assert.All(_domain.GetReferencedAssemblies(), reference =>
            Assert.True(reference.Name is "System" or "netstandard" or "mscorlib" ||
                reference.Name!.StartsWith("System.", StringComparison.Ordinal),
                $"The domain references non-BCL assembly {reference.Name}."));
    }

    [Fact]
    public void Primary_ports_and_dtos_do_not_depend_on_domain_internals()
    {
        var boundary = _domain.GetExportedTypes().Where(IsBoundaryType).ToArray();
        var internals = Types().That().ResideInAssembly(_domain)
            .And().AreNot(boundary);

        Types().That().Are(boundary)
            .Should().NotDependOnAny(internals)
            .Because("primary ports and DTOs must not expose entities or implementations")
            .Check(_architecture);
    }

    [Fact]
    public void Components_only_access_the_domain_through_contracts()
    {
        var boundary = _domain.GetExportedTypes().Where(IsBoundaryType).ToArray();
        var internals = Types().That().ResideInAssembly(_domain)
            .And().AreNot(boundary);

        Types().That().ResideInNamespaceMatching(@"^CheeseAndScrewdriver\.Web\.Components(\..*)?$")
            .Should().NotDependOnAny(internals)
            .Because("UI components use primary ports and DTOs, not entities or repositories")
            .Check(_architecture);
    }

    [Fact]
    public void Primary_port_signatures_and_nested_dtos_only_use_contract_data()
    {
        var ports = _domain.GetExportedTypes().Where(IsPrimaryPort).ToArray();
        Assert.NotEmpty(ports);

        var visited = new HashSet<Type>();
        foreach (var port in ports)
        {
            foreach (var method in port.GetMethods().Concat(port.GetInterfaces().SelectMany(type => type.GetMethods())))
            {
                CheckDataType(method.ReturnType, $"{port.Name}.{method.Name} return", visited);
                foreach (var parameter in method.GetParameters())
                {
                    CheckDataType(parameter.ParameterType, $"{port.Name}.{method.Name} parameter {parameter.Name}", visited);
                }
            }
        }

        foreach (var dto in _domain.GetExportedTypes().Where(IsDto))
        {
            CheckDataType(dto, dto.Name, visited);
        }
    }

    [Fact]
    public void Entities_encapsulate_state_behind_business_methods()
    {
        using var context = new StoreDbContext(new DbContextOptionsBuilder<StoreDbContext>().UseSqlServer().Options);
        var entities = context.Model.GetEntityTypes()
            .Select(entity => entity.ClrType)
            .Where(type => type.Assembly == _domain)
            .Distinct()
            .ToArray();
        Assert.NotEmpty(entities);

        var setters = PropertyMembers().That().AreDeclaredIn(entities)
            .And().AreNotStatic().And().HaveSetter()
            .Should().HavePrivateSetter()
            .Because("entity state changes must go through business-named methods")
            .WithoutRequiringPositiveResults();

        var constructors = MethodMembers().That().AreDeclaredIn(entities)
            .And().AreConstructors()
            .Should().NotBePublic()
            .Because("entities are offered through business-named factory methods")
            .WithoutRequiringPositiveResults();

        var fields = FieldMembers().That().AreDeclaredIn(entities)
            .And().AreNotStatic().And().AreNotReadOnly()
            .Should().BePrivate()
            .Because("fields must not bypass entity encapsulation")
            .WithoutRequiringPositiveResults();

        var setterNames = entities.ToDictionary(
            entity => entity.FullName!,
            entity => entity.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(property => $"Set{property.Name}(").ToArray(),
            StringComparer.Ordinal);

        var businessMethods = MethodMembers().That().AreDeclaredIn(entities)
            .And().ArePublic().And().AreNoConstructors()
            .Should().FollowCustomCondition(
                method => !method.Name.StartsWith("Set(", StringComparison.Ordinal) &&
                    !setterNames[method.DeclaringType.FullName].Any(name => method.Name.StartsWith(name, StringComparison.Ordinal)),
                "use business-named operations",
                "a property-shaped mutator replaces business intent")
            .WithoutRequiringPositiveResults();

        setters.And(constructors).And(fields).And(businessMethods).Check(_architecture);
    }

    private static bool IsPrimaryPort(Type type) =>
        type.Assembly == _domain && type.IsInterface && type.Namespace == _rootNamespace;

    private static bool IsDto(Type type) =>
        type.Assembly == _domain && !type.IsInterface && !type.IsEnum && type.Name.EndsWith("Dto", StringComparison.Ordinal);

    private static bool IsBoundaryType(Type type) =>
        IsPrimaryPort(type) || IsDto(type) || (type.Assembly == _domain && type.IsEnum);

    private static void CheckDataType(Type type, string path, HashSet<Type> visited)
    {
        if (type == typeof(void) || type == typeof(string) || type.IsPrimitive ||
            type == typeof(decimal) || type == typeof(Guid) || type == typeof(DateOnly) ||
            type == typeof(DateTimeOffset) || type == typeof(DateTime) || type == typeof(TimeOnly) ||
            type == typeof(TimeSpan) || type == typeof(CancellationToken) ||
            type == typeof(Task) || type == typeof(ValueTask))
        {
            return;
        }

        if (type.IsArray)
        {
            CheckDataType(type.GetElementType()!, $"{path} element", visited);
            return;
        }

        if (type.IsGenericType)
        {
            var container = type.GetGenericTypeDefinition();
            if (container == typeof(Task<>) || container == typeof(ValueTask<>) ||
                container == typeof(Nullable<>) || container == typeof(IReadOnlyList<>) ||
                container == typeof(IReadOnlyCollection<>) || container == typeof(IEnumerable<>))
            {
                CheckDataType(type.GetGenericArguments()[0], $"{path} element", visited);
                return;
            }
        }

        Assert.True(IsDto(type) || (type.Assembly == _domain && type.IsEnum),
            $"{path} exposes {type.FullName}; use a type ending in Dto or an approved scalar/container.");
        if (!visited.Add(type) || type.IsEnum)
        {
            return;
        }

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Assert.True(property.SetMethod is not { IsPublic: true } setter ||
                setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit)),
                $"{type.Name}.{property.Name} must be read-only or init-only.");
            CheckDataType(property.PropertyType, $"{path}.{property.Name}", visited);
        }

        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            Assert.True(field.IsInitOnly, $"{type.Name}.{field.Name} must be read-only.");
            CheckDataType(field.FieldType, $"{path}.{field.Name}", visited);
        }
    }
}
