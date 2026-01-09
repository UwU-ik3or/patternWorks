public class FlyWithWings : IFlyBehaviour
{
    public void Fly()
    {
        Console.WriteLine("Я летаю с помощью крыльев");
    }
}

public class NoFly : IFlyBehaviour
{
    public void Fly()
    {
        Console.WriteLine("Я не умею летать");
    }
}

public class NormalQuack : IQuackBehaviour
{
    public void Quack()
    {
        Console.WriteLine("QUACK!");
    }
}

public class NoQuack : IQuackBehaviour
{
    public void Quack()
    {
        Console.WriteLine("...");
    }
}