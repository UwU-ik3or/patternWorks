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

WeatherData weatherData = new WeatherData();
StatisticsDisplay statisticsDisplay = new StatisticsDisplay(weatherData);
ConditionDisplay conditionDisplay = new ConditionDisplay(weatherData);
weatherData.SetData(23.5f, 10f, 13.1f);