
public class Program
{
    public static void Main()
    {
        const string InputError = "Aquest valor no és valid.";
        const string InputValue = "Introduiu el número: ";

        int data; 

        try
        {
            Console.WriteLine(InputValue);
            data = int.Parse(Console.ReadLine());
            Unit(data);
        } 
        catch (FormatException)
        {
            Console.WriteLine(InputError);
        }
    }

    public static void Unit(int data)
    {
        const string SumaParells = "La suma de tots els números en posicions parells és: {0}";
        const string MultiSenars = "El producte de tots el números en posicions senars és: {0}";
        const string XifraMajorMenor = "La xifra més gran és {0} i la més petita és {1}.";

        int index = 1;
        int sumParells = 0;
        int multSenars = 1;
        int xifraMajor = 0;
        int xifraMenor = 10;
        int figure;

        foreach (char c in data.ToString())
        {
            figure = c - '0';
            if (index % 2 == 0)
            {
                sumParells = sumParells + figure;
            } else
            {
                multSenars = multSenars * figure;
            }
            if (figure > xifraMajor)
            {
                xifraMajor = figure;
            } else if (figure < xifraMenor)
            {
                xifraMenor = figure;
            }
            index++;
        }

        Console.WriteLine(SumaParells,sumParells);
        Console.WriteLine(MultiSenars,multSenars);
        Console.WriteLine(XifraMajorMenor,xifraMajor,xifraMenor);
    }
}