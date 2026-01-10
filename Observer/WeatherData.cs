using System;

class WeatherData : ISubject
{
    private List<IObserver> observers;
    private float temperature;
    private float humidity;
    private float pressure;

    public WeatherData()
    {
        observers = new List<IObserver>();
    }

    public void notifyObserver()
    {
        foreach(var observer in observers)
        {
            observer.update(temperature, humidity, pressure);
        }
    }

    public void DataChanged()
    {
        notifyObserver();
    }

    public void SetData(float _temperature, float _humidity, float _pressure)
    {
        temperature = _temperature;
        humidity = _humidity;
        pressure = _pressure;
        DataChanged();
    }

    public void registerObserver(IObserver observer)
    {
        observers.Add(observer);
        Console.WriteLine($"Был добавлен новый наблюдатель: {observer.GetType().Name}");
    }

    public void unregisterObserver(IObserver observer)
    {
        observers.Remove(observer);
        Console.WriteLine($"Был удален наблюдатель: {observer.GetType().Name}");
    }

    public float GetTemperature => temperature;
    public float GetHumidity => humidity;
    public float GetPressure => pressure;
}