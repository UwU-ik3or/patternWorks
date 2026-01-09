using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace patternWorks.Startegy
{
    internal class DuckTypes
    {
        public class WoodDuck : Duck
        {
            public WoodDuck() {
                FlyBehavior = new NoFly();
                QuackBehavior = new NoQuack();
            }
        }

        public class MallardDuck : Duck
        {
            public MallardDuck()
            {
                FlyBehavior = new FlyWithWings();
                QuackBehavior = new NormalQuack();
            }
        }

        public class RubberDuck : Duck
        {
            public RubberDuck()
            {
                FlyBehavior = new NoFly();
                QuackBehavior = new NormalQuack();
            }
        }
    }
}
