using System;

public class TestRunner
{

    // Metod för att köra alla tester
    public static void Run()
    {
        int[] test1 = { 4, 2, 4, 3, 2, 4, 5, 2, 2 };
        int[] test2 = { 8, 6, 8, 6, 1, 1, 6 };
        int[] test3 = { 9, 9, 3, 3, 2, 2, 2 };

        RunTest(test1, 1);
        RunTest(test2, 2);
        RunTest(test3, 3);
    }

    // Metod för att köra en enskild test och visa resultatet
    private static void RunTest(int[] arr, int testNumber)
    {
        Console.WriteLine("Test " + testNumber);
        Console.WriteLine("Array: [" + string.Join(", ", arr) + "]");

        // Anropa metoden för att hitta den mest frekventa siffran
        int resultat = FrequencyCalculator.MestFrekventSiffra(arr);
        int antal = RaknaForekomster(arr, resultat);

        Console.WriteLine(resultat + "  (Siffra " + resultat + " förekommer " + antal + " gånger, vilket är mest)");
        Console.WriteLine();
    }


    // Hjälpmetod för att räkna hur många gånger en siffra förekommer i arrayen
    private static int RaknaForekomster(int[] arr, int siffra)
    {
        int count = 0;
        
        // Räkna hur många gånger siffra förekommer i arr
        foreach (int tal in arr)
        {
            // Om talet är lika med siffra, öka count
            if (tal == siffra)
            {
                count++;
            }
        }

        return count;
    }
}