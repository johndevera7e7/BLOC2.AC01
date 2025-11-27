using System.Numerics;

public class Program
{
    public static void Main()
    {
        const string InputError = "Aquest valor no és valid.";
        const string HourInput = "Introduiu les hores què heu estat estacionat: ";
        const string MinuteInput = "Introduiu els minuts què heu estat estacionat: ";
        const string TotalCost = "El cost total és de: {0}";

        double hour; 
        double minute;

        try
        {
            Console.WriteLine(HourInput);
            hour = double.Parse(Console.ReadLine());
            Console.WriteLine(MinuteInput);
            minute = int.Parse(Console.ReadLine());
            Console.WriteLine(TotalCost,CalculateCost(ref hour, ref minute));
        } catch (FormatException)
        {
            Console.WriteLine(InputError);
        }
    }

    public static string CalculateCost(ref double valueHour, ref double valueMinute)
    {
        double value = 0.0;
        valueHour += valueMinute / 60;
        Console.WriteLine(valueHour);
        if (valueHour < 2) 
        {
            value = 3.50 * valueHour;
        } else if (valueHour >= 2 && valueHour <= 5)
        {
            value = valueHour * 2;
        } else if (valueHour >= 6)
        {
            value = valueHour * 1.5;
        }
        return value.ToString("F2");
    }
}