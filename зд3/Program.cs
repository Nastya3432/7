using System;
public delegate void TemperatureHandler(double temperature);
public class TemperatureSensor
{
    public event TemperatureHandler TemperatureChanged;
    public void MonitorTemperature(double currentTemp)
    {
        Console.WriteLine($"Датчик: зафиксирована температура {currentTemp}°C");
        TemperatureChanged?.Invoke(currentTemp);
    }
}
public class CoolingSystem
{
    public void OnTemperatureChanged(double temp)
    {
        if (temp > 25.0)
            Console.WriteLine("[CoolingSystem]: Температура выше 25°C. Включаю кондиционер...");
        else
            Console.WriteLine("[CoolingSystem]: Температура в норме. Кондиционер выключен.");
    }
}
public class WarningSystem
{
    public void OnTemperatureChanged(double temp)
    {
        if (temp > 40.0)
            Console.WriteLine("[WarningSystem]: КРИТИЧЕСКИЙ ПЕРЕГРЕВ! Оповещение персонала!");
    }
}
public class Program
{
    public static void Main()
    {
        TemperatureSensor sensor = new TemperatureSensor();
        CoolingSystem cooler = new CoolingSystem();
        WarningSystem warner = new WarningSystem();
        sensor.TemperatureChanged += cooler.OnTemperatureChanged;
        sensor.TemperatureChanged += warner.OnTemperatureChanged;
        Console.WriteLine("--- Ситуация 1: Тепло ---");
        sensor.MonitorTemperature(28.0);
        Console.WriteLine("\n--- Ситуация 2: Опасно ---");
        sensor.MonitorTemperature(45.5);
    }
}
