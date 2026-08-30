namespace Despensa360.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationAssemblyReference).Assembly;

        services.AddValidatorsFromAssemblyContaining<ApplicationAssemblyReference>();

        services.AddFluentValidationAutoValidation();

        services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes =>
                classes.Where(type => type.Name.EndsWith("Handler", StringComparison.OrdinalIgnoreCase)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}