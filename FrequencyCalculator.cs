using System.Collections.Generic;

public class FrequencyCalculator
{
    public static int MestFrekventSiffra(int[] arr)
    {

        // Skapa en ordbok för att lagra frekvensen av varje siffra
        Dictionary<int, int> frekvens = new Dictionary<int, int>();

        // Räkna frekvensen av varje siffra i arrayen
        foreach (int tal in arr)
        {

            // Om talet redan finns i ordboken, öka dess frekvens
            if (frekvens.ContainsKey(tal))
            {
                frekvens[tal]++;
            }
            // Annars, lägg till talet i ordboken med en frekvens på 1
            else
            {
                frekvens[tal] = 1;
            }
        }
        // Hitta den mest frekventa siffran
        int mestFrekvent = int.MaxValue;
        int maxAntal = 0;

        // Gå igenom ordboken för att hitta den siffra som har högst frekvens
        foreach (var par in frekvens)
        {
            int siffra = par.Key;
            int antal = par.Value;

            // Om den aktuella siffran har en högre frekvens än den tidigare mest frekventa siffran, uppdatera mestFrekvent och maxAntal
            if (antal > maxAntal)
            {
                // Uppdatera maxAntal och mestFrekvent
                maxAntal = antal;
                mestFrekvent = siffra;
            }

            // Om den aktuella siffran har samma frekvens som den tidigare mest frekventa siffran, jämför dem och uppdatera mestFrekvent om den aktuella siffran är mindre
            else if (antal == maxAntal && siffra < mestFrekvent)
            {
                mestFrekvent = siffra;
            }
        }

        // Returnera den mest frekventa siffran
        return mestFrekvent;
    }
}