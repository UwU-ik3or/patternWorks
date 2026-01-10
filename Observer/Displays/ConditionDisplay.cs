class ConditionDisplay : IObserver, IDisplay
{
    private float temperature;
    private float humidity;
    private float pressure;
    private ISubject weatherData;

    public ConditionDisplay(ISubject _weatherData)
    {
        weatherData = _weatherData;
        _weatherData.registerObserver(this);
    }

    public void update(float _temperature, float _humidity, float _pressure)
    {
        temperature = _temperature;
        humidity = _humidity;
        pressure = _pressure;
        display();
    }

    public void display()
    {
        Console.WriteLine($"Текущие условия: {temperature:F1}°C, влажность {humidity:F1}%, давление {pressure:F1}%");
    }

    public void Unsubscribe()
    {
        weatherData.unregisterObserver(this);
    }
}