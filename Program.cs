// Variabler för temperatur, vindhastighet och WCT

double temperatur;
double vindhastighet;
double wct;
bool körProgrammet = true;

while (körProgrammet)
{
    // Visa menyn
    Console.WriteLine();
    Console.WriteLine("=== Wind chill-kalkylator ===");
    Console.WriteLine("1. Beräkna wind chill-faktor");
    Console.WriteLine("2. Avsluta");
    Console.Write("Välj: ");
    string val = Console.ReadLine();

    switch (val)
    {
        case "1":

// Läs in temperaturen

            Console.Write("Vad är temperaturen? ");
            while (!double.TryParse(Console.ReadLine(), out temperatur))
            {
                Console.Write("Felaktig inmatning, skriv ett nummer: ");
            }

// Fråga om vindhastigheten anges i km/h eller m/s
            Console.Write("Skriv 1 för km/h eller 2 för m/s: ");
            string enhet = Console.ReadLine();
            while (enhet != "1" && enhet != "2")
            {
                Console.Write("Ogiltigt val, skriv 1 eller 2: ");
                enhet = Console.ReadLine();
            }

// Läs in vindhastigheten
            Console.Write("Vad är vindhastigheten? ");
            while (!double.TryParse(Console.ReadLine(), out vindhastighet))
            {
                Console.Write("Felaktig inmatning, skriv ett nummer: ");
            }

// Om användaren valde m/s, räkna om till km/h
            if (enhet == "2")
            {
                vindhastighet = vindhastighet * 3.6;
            }

// Räkna ut WCT
            wct = 13.12 + 0.6215 * temperatur - 11.37 * Math.Pow(vindhastighet, 0.16) +
                  0.3965 * temperatur * Math.Pow(vindhastighet, 0.16);

// Skriv ut resultatet 

            Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");
            // Klassificera WCT-värdet
            if (wct > -25)
            {
                Console.WriteLine("Kallt");
            }
            else if (wct >= -35)
            {
                Console.WriteLine("Mycket kallt");
            }
            else if (wct >= -60)
            {
                Console.WriteLine("Risk för frostskada");
            }
            else
            {
                Console.WriteLine("Stor risk för frostskada");
            }
            
            break;

        case "2":
            Console.WriteLine("Hej då!");
            körProgrammet = false;
            break;

        default:
            Console.WriteLine("Ogiltigt val, försök igen.");
            break;
    }
}