using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace patternWorks.Startegy
{
    internal abstract class Duck
    {
        public IFlyBehaviour FlyBehavior;
        protected IQuackBehaviour QuackBehavior;

        public void PerformFly()
        {
            FlyBehavior.Fly();
        }

        public void PerformQuack()
        {
            QuackBehavior.Quack();
        }

        public virtual void Display()
        {
            Console.WriteLine("Я обычная утка.");
        }
    }
}
