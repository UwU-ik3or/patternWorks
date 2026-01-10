class Milk : CondimentDecorator
{
    public Beverage wrapper;
    public Milk(Beverage _wrapper)
    {
        wrapper = _wrapper;
    }

    public override float cost()
    {
        return 0.15f + wrapper.cost();
    }

    public override string getDescription()
    {
        return wrapper.getDescription() + ", Milk";
    }
}
