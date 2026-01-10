using patternWorks.Startegy;
using static patternWorks.Startegy.DuckTypes;

#region Strategy
Duck mallard = new MallardDuck();
mallard.PerformQuack(); // Крякает
mallard.PerformFly(); // Летает
Console.WriteLine();

Duck rubber = new RubberDuck();
rubber.PerformQuack(); // Крякает
rubber.PerformFly(); // Не летает
Console.WriteLine();

Duck wooden = new WoodDuck();
wooden.PerformQuack(); // Не крякает
wooden.PerformFly(); // Не летает
Console.WriteLine();
#endregion

#region Observer
WeatherData weatherData = new WeatherData();
StatisticsDisplay statisticsDisplay = new StatisticsDisplay(weatherData);
ConditionDisplay conditionDisplay = new ConditionDisplay(weatherData);
weatherData.SetData(23.5f, 10f, 13.1f);
Console.WriteLine();
#endregion

#region Decorator
Beverage beverage = new Americano();
Console.WriteLine(beverage.getDescription());
Console.WriteLine($"Cost: {beverage.cost()}$");

Beverage beverage1 = new Espresso();
beverage1 = new Milk(beverage1);
Console.WriteLine(beverage1.getDescription());
Console.WriteLine($"Cost: {beverage1.cost()}$");

Beverage beverage2 = new Espresso();
beverage2 = new Milk(beverage2);
beverage2 = new Milk(beverage2);
Console.WriteLine(beverage2.getDescription());
Console.WriteLine($"Cost: {beverage2.cost():F2}$");
#endregion