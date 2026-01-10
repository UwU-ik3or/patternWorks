abstract class Beverage
{
    protected string description = "";
    public virtual string getDescription()
    {
        return description;
    }

    public abstract float cost();
}