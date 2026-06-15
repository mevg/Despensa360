namespace Despensa360.Architecture.Tests;

#pragma warning disable CA1515 // Consider making public types internal
public sealed class ArchitectureTests
{
    private static readonly Assembly DomainAssembly = typeof(DomainAssemblyReference).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(ApplicationAssemblyReference).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(InfrastructureAssemblyReference).Assembly;
    private static readonly Assembly ApiAssembly = typeof(ApiAssemblyReference).Assembly;

    [Fact]
    public void DomainShouldNotDependOnOtherProjects()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationAssembly.GetName().Name!,
                InfrastructureAssembly.GetName().Name!,
                ApiAssembly.GetName().Name!
            )
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void ApplicationShouldNotDependOnInfrastructureOrApi()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                InfrastructureAssembly.GetName().Name!,
                ApiAssembly.GetName().Name!)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void InfrastructureShouldNotDependOnApi()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiAssembly.GetName().Name!)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }

    [Fact]
    public void ApiShouldNotDependDirectlyOnDomain()
    {
        var result = Types.InAssembly(ApiAssembly)
        .ShouldNot()
        .HaveDependencyOn(DomainAssembly.GetName().Name!)
        .GetResult();

        result.IsSuccessful.ShouldBeTrue();
    }
}
#pragma warning restore CA1515 // Consider making public types internal