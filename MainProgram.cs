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