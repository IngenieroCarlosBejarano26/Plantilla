using FluentAssertions;
using NetArchTest.Rules;

namespace MyApp.ArchitectureTests;

public sealed class LayerDependencyTests
{
    [Fact]
    public void Domain_ShouldNotReference_Infrastructure()
    {
        TestResult result = Types.InAssembly(typeof(MyApp.Domain.Orders.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MyApp.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_ShouldNotReference_Application()
    {
        TestResult result = Types.InAssembly(typeof(MyApp.Domain.Orders.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MyApp.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_ShouldNotReference_Infrastructure()
    {
        TestResult result = Types.InAssembly(typeof(MyApp.Application.Orders.Commands.CreateOrder.CreateOrderHandler).Assembly)
            .ShouldNot()
            .HaveDependencyOn("MyApp.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Handlers_ShouldResideInApplicationLayer()
    {
        TestResult result = Types.InAssembly(typeof(MyApp.Application.Orders.Commands.CreateOrder.CreateOrderHandler).Assembly)
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .ResideInNamespaceContaining("MyApp.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Controllers_ShouldResideInApiLayer()
    {
        TestResult result = Types.InAssembly(typeof(MyApp.Api.Controllers.V1.OrdersController).Assembly)
            .That()
            .HaveNameEndingWith("Controller")
            .Should()
            .ResideInNamespaceContaining("MyApp.Api")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
