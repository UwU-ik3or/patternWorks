class StatisticsDisplay : IObserver, IDisplay
{
    private List<float> temperatureL = new List<float>();
    private List<float> humidityL = new List<float>();
    private List<float> pressureL = new List<float>();
    private ISubject weatherData;

    public StatisticsDisplay(ISubject _weatherData)
    {
        weatherData = _weatherData;
        _weatherData.registerObserver(this);
    }

    public void update(float _temperature, float _humidity, float _pressure)
    {
        temperatureL.Add(_temperature);
        humidityL.Add(_humidity);
        pressureL.Add(_pressure);
        display();
    }
    public void display()
    {
        Console.WriteLine("Статистика:");
        Console.WriteLine($"Средняя t = {temperatureL.Average():F1}°C, "+
                         $"Макс t = {temperatureL.Max():F1}°C, "+
                         $"Мин t = {temperatureL.Min():F1}°C;");
        Console.WriteLine($"Средняя h = {humidityL.Average():F1}%, " +
                         $"Макс h = {humidityL.Max():F1}%, " +
                         $"Мин h = {humidityL.Min():F1}%;");
        Console.WriteLine($"Средняя p = {pressureL.Average():F1}Pa, "+
                         $"Макс p = {pressureL.Max():F1}Pa, " +
                         $"Мин p = {pressureL.Min():F1}Pa;");
    }

    public void Unsubscribe()
    {
        weatherData.unregisterObserver(this);
    }
}