using System;
using System.Collections.Generic;

namespace ConsoleApp1;

public interface IRoute
{
    double CalculateCost();
    string Describe();
}

public class SingleRoute : IRoute
{
    public string From { get; set; }
    public string To { get; set; }
    public string Transport { get; set; }
    public double Distance { get; set; }

    public SingleRoute(string from, string to, string transport, double distance)
    {
        From = from;
        To = to;
        Transport = transport;
        Distance = distance;
    }

    public double CalculateCost()
    {
        double pricePerKm = 50;

        if (Transport == "Вантажівка")
            pricePerKm = 80;
        else if (Transport == "Потяг")
            pricePerKm = 40;
        else if (Transport == "Літак")
            pricePerKm = 200;

        return Distance * pricePerKm;
    }

    public string Describe() =>
        $"Маршрут: {From} -> {To}, транспорт: {Transport}, відстань: {Distance} км";
}

public class CompositeRoute : IRoute
{
    private List<IRoute> routes = new();

    public void AddRoute(IRoute route) => routes.Add(route);

    public double CalculateCost()
    {
        double total = 0;

        foreach (IRoute route in routes)
        {
            total += route.CalculateCost();
        }

        return total;
    }

    public string Describe()
    {
        string result = "Складений маршрут:\n";

        foreach (IRoute route in routes)
        {
            result += route.Describe() + "\n";
        }

        return result;
    }
}

public abstract class RouteDecorator : IRoute
{
    protected IRoute route;

    public RouteDecorator(IRoute route)
    {
        this.route = route;
    }

    public virtual double CalculateCost() => route.CalculateCost();

    public virtual string Describe() => route.Describe();
}

public class InsuredRouteDecorator : RouteDecorator
{
    public InsuredRouteDecorator(IRoute route) : base(route) { }

    public override double CalculateCost() =>
        route.CalculateCost() + 500;

    public override string Describe() =>
        route.Describe() + " + страхування";
}

public class RefrigeratedRouteDecorator : RouteDecorator
{
    public RefrigeratedRouteDecorator(IRoute route) : base(route) { }

    public override double CalculateCost() =>
        route.CalculateCost() + 1000;

    public override string Describe() =>
        route.Describe() + " + холодова доставка";
}

public class ExpressRouteDecorator : RouteDecorator
{
    public ExpressRouteDecorator(IRoute route) : base(route) { }

    public override double CalculateCost() =>
        route.CalculateCost() + 1500;

    public override string Describe() =>
        route.Describe() + " + термінова доставка";
}

public class RouteBuilder
{
    private string from;
    private string to;
    private string transport;
    private double distance;

    public RouteBuilder SetFrom(string from)
    {
        this.from = from;
        return this;
    }

    public RouteBuilder SetTo(string to)
    {
        this.to = to;
        return this;
    }

    public RouteBuilder SetTransport(string transport)
    {
        this.transport = transport;
        return this;
    }

    public RouteBuilder SetDistance(double distance)
    {
        this.distance = distance;
        return this;
    }

    public SingleRoute Build() =>
        new(from, to, transport, distance);
}

class Program
{
    static void Main()
    {
        IRoute route1 = new RouteBuilder()
            .SetFrom("Київ")
            .SetTo("Одеса")
            .SetTransport("Вантажівка")
            .SetDistance(570)
            .Build();

        route1 = new InsuredRouteDecorator(route1);
        route1 = new ExpressRouteDecorator(route1);

        IRoute route2 = new RouteBuilder()
            .SetFrom("Львів")
            .SetTo("Одеса")
            .SetTransport("Потяг")
            .SetDistance(700)
            .Build();

        route2 = new RefrigeratedRouteDecorator(route2);

        CompositeRoute fullRoute = new CompositeRoute();

        fullRoute.AddRoute(route1);
        fullRoute.AddRoute(route2);

        Console.WriteLine(fullRoute.Describe());

        Console.WriteLine("Загальна вартість: " + fullRoute.CalculateCost() + " грн");

    }
}

