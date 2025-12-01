
public class Program
{
    public static void Main()
    {
        const string InsertValue = "Insereix un valor";
        const string InsertError = "El valor inserit no és valid.";

        int value;
        string result = "{0} = 1";

        try
        {
            Console.WriteLine(InsertValue);
            value = int.Parse(Console.ReadLine());
            if (value < 0)
            {
                Console.WriteLine(InsertError);
            } else
            {
                Descomposition(value, ref result);
                Console.WriteLine(result, value);
            }
        } catch (FormatException)
        {
            Console.WriteLine(InsertError);
        }
    }

    public static void Descomposition(int value, ref string result)
    {
        
        string addDivider = "";
        string addSpace = " * ";
        int divider = 2;
        int dividerCount = 0;
        int data = value;
        do
        {
            if (data % divider == 0)
            {
                data = data / divider;
                dividerCount++;
            } else
            {
                if (dividerCount != 0)
                {
                    addDivider = divider + " ^" + dividerCount;
                    result = result + addSpace + addDivider;
                }
                divider++;
                dividerCount = 0;
            }
        } while (data > 1);
        addDivider = divider + " ^" + dividerCount;
        result = result + addSpace + addDivider;
    }
}