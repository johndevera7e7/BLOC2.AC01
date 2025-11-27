using System.Numerics;

public class Program
{
    public static void Main()
    {
        const string InputError = "Error, aquest valor no és valid";
        const string ValueInRange = "El valor està dins del rang";
        const string MaxValueInput = "Introduiu el valor màxim: ";
        const string MinValueInput = "Introduiu el valor mínim: ";
        const string ValueInput = "Introduiu el valor a verificar: ";
        const string ValueNotInRange = "El valor no està dins del rang";

        int value1,value2,value3;

        try
        {
            Console.WriteLine(MaxValueInput);
            value1 = int.Parse(Console.ReadLine());
            Console.WriteLine(MinValueInput);
            value2 = int.Parse(Console.ReadLine());
            Console.WriteLine(ValueInput);
            value3 = int.Parse(Console.ReadLine());
            if (InRange(ref  value3, ref value1, ref value2))
            {
                Console.WriteLine(ValueInRange);
            } else
            {
                Console.WriteLine(ValueNotInRange);
            }
            
        } catch (FormatException)
        {
            Console.WriteLine(InputError);
        }
    }

    public static bool InRange(ref int value, ref int maxValue, ref int minValue)
    {
        return value <= maxValue && value >= minValue;
    }
}