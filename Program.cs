using System.Numerics;

public class Program
{
    public static void Main()
    {
        const string InputError = "Aquest valor no és valid.";
        const string ValueInput = "Introduiu un valor decimal: ";
        const string ConvertInput = "Quina conversió voleu fer?";
        const string ConvertError = "Aquesta no és una conversió disponible.";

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
            do {
                convertInput = int.Parse(Console.ReadLine());
                if (convertInput < 1 || convertInput > 3)
                {
                    Console.WriteLine(ConvertError);
                    tries--;
                }
                else
                {
                    Temperature(ref value, ref convertInput);
                    Console.WriteLine(Temperature(ref value, ref convertInput));
                    completed = true;
                }
            }while (tries > 0 && !completed);
        }
        catch (FormatException)
        {
            Console.WriteLine(InputError);
        }
         
    }

    public static string Temperature(ref double value, ref int convert)
    {
        
        if (convert == 1)
        {
            value = value * 9/5 + 32;
        } else if (convert == 2) 
        {
            value = (value - 32) * 5 / 9;
        } else if (convert == 3)
        {
            value = value + 273.15;
        }
            return value.ToString("F2");
    }
}