
namespace EventDemo2
{
    using System;

    class Program
    {
        static void Main()
        {
            var thermometer = new Thermometer();

            thermometer.TooHot += message => Console.WriteLine(message);

            thermometer.SetTemperature(25);
            thermometer.SetTemperature(35);
        }
    }

    class Thermometer
    {
        public event Action<string>? TooHot;

        public void SetTemperature(int temperature)
        {
            if (temperature > 30)
            {
                TooHot?.Invoke($"Varning: temperaturen är {temperature} grader!");
            }
        }
    }
}
