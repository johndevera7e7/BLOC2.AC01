using System.Numerics;

public class Program
{
    public static void Main()
    {
        const string InputError = "Aquest valor no és valid.";
        const string ValueInput = "Introduiu un valor decimal: ";
        const string ConvertInput = "Quina conversió voleu fer?";
        const string ConvertError = "Aquesta no és una conversió disponible.";
        const string Result = "El resultat és: {0}";

        string[] Convert = { "1: Celsius a Fahrenheit", "2: Fahrenheit a Celsius", "3: Celsius a Kelvin" };

        double value;
        int convertInput = 0, tries = 3;
        bool completed = false;

        try
        {
            Console.WriteLine(ValueInput);
            value = double.Parse(Console.ReadLine());
            Console.WriteLine(ConvertInput);
            for (int i = 0; i < Convert.Length; i++)
            {
                Console.WriteLine(Convert[i]);
            }
            do
            {
                convertInput = int.Parse(Console.ReadLine());
                if (convertInput < 1 || convertInput > 3)
                {
                    Console.WriteLine(ConvertError);
                    tries--;
                }
                else
                {
                    switch (convertInput)
                    {
                        case 1:
                            Console.WriteLine(Result,ConverCelToFah(ref value));
                            break;
                        case 2:
                            Console.WriteLine(Result,ConvertFahToCelsius(ref value));
                            break;
                        case 3:
                            Console.WriteLine(Result,ConvertCelToKel(ref value));
                            break;
                    }
                    completed = true;
                }
            } while (tries > 0 && !completed);
        }

        catch (FormatException)
        {
            Console.WriteLine(InputError);
        }
         
    }

    public static string ConverCelToFah(ref double value)
    {
        value = value * 9/5 + 32;
        return value.ToString("F2");
    }

    public static string ConvertFahToCelsius(ref double value)
    {
        value = (value - 32) * 5 / 9;
        return value.ToString("F2");
    }

    public static string ConvertCelToKel(ref double value)
    {
        value = value + 273.15;
        return value.ToString("F2");
    }
}