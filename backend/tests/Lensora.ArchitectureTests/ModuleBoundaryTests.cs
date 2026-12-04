using System.Reflection;
using FluentAssertions;

namespace Lensora.ArchitectureTests;

public class ModuleBoundaryTests
{
    private static readonly Assembly SharedKernelAssembly = typeof(Lensora.SharedKernel.Primitives.Entity<>).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Lensora.Infrastructure.DependencyInjection).Assembly;

    private static readonly Assembly[] ModuleAssemblies =
    [
        typeof(Lensora.Modules.Identity.Domain.User).Assembly,
        typeof(Lensora.Modules.Studios.Domain.Studio).Assembly,
        typeof(Lensora.Modules.Services.Domain.ServicePackage).Assembly,
        typeof(Lensora.Modules.Availability.Domain.WeeklySchedule).Assembly,
        typeof(Lensora.Modules.Discovery.Contracts.CreativeCardDto).Assembly,
        typeof(Lensora.Modules.Bookings.Domain.Booking).Assembly,
        typeof(Lensora.Modules.Payments.Domain.PaymentTransaction).Assembly,
        typeof(Lensora.Modules.Messaging.Domain.MessageThread).Assembly,
        typeof(Lensora.Modules.Galleries.Domain.Gallery).Assembly,
        typeof(Lensora.Modules.Reviews.Domain.Review).Assembly,
        typeof(Lensora.Modules.Subscriptions.Domain.SubscriptionPlan).Assembly,
        typeof(Lensora.Modules.Notifications.Domain.Notification).Assembly,
        typeof(Lensora.Modules.Administration.Domain.AuditLog).Assembly,
    ];

    [Fact]
    public void SharedKernel_ShouldNotReferenceModulesInfrastructureOrApi()
    {
        var referenced = SharedKernelAssembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        referenced.Should().NotContain(name => name.StartsWith("Lensora.Modules.", StringComparison.Ordinal));
        referenced.Should().NotContain("Lensora.Infrastructure");
        referenced.Should().NotContain("Lensora.Api");
    }

    [Fact]
    public void Infrastructure_ShouldNotReferenceModulesOrApi()
    {
        var referenced = InfrastructureAssembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

        referenced.Should().NotContain(name => name.StartsWith("Lensora.Modules.", StringComparison.Ordinal));
        referenced.Should().NotContain("Lensora.Api");
    }

    [Fact]
    public void Modules_ShouldNotReferenceApiOrMediatR()
    {
        foreach (var module in ModuleAssemblies)
        {
            var referenced = module.GetReferencedAssemblies().Select(a => a.Name!).ToList();
            referenced.Should().NotContain("Lensora.Api", because: $"{module.GetName().Name} must not depend on the API host.");
            referenced.Should().NotContain("MediatR", because: "Wolverine is the sole mediator/bus.");
        }
    }

    [Fact]
    public void AllThirteenModules_ShouldBePresentInSolution()
    {
        ModuleAssemblies.Should().HaveCount(13);
    }
}
