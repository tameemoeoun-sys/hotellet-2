using System;
using System.Collections.Generic;
using System.IO;

namespace hotell
{
    public static class LoginSystem
    {
        const string UsersFile = "users.txt"; 
        // Filen där användarnamn och lösenord sparas Om filen inte finns används en standardanvändare

        // Metod som hanterar själva inloggningen och även Returnerar true om användaren lyckas logga in, annars false

        public static bool Login()
        {
            List<string> users = new List<string>(); // lista som lagrar alla användare från filen 
            if (File.Exists(UsersFile)) // och denna kollar om filen finns 
            {
                string[] lines = File.ReadAllLines(UsersFile); // det gör så att den läsr in alla rader från filen
                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line)) users.Add(line.Trim()); // ignorerar tomma eller whitespace rader så det ser finare ut 
                }
            }
            else
            {
                users.Add("tameem;2004"); // så att om filen inte finns skapa en standard användare 
            }

            Console.Write("Ange användarnamn: "); // frågar i terminalen användaren om användarens namn och kollar om det stämmer 
            string user = Console.ReadLine();
            Console.Write("Ange lösenord: ");
            string pass = Console.ReadLine();

            foreach (string entry in users)
            {
                string[] parts = entry.Split(';'); // delar upp raden i användernamn och lösenord
                if (parts.Length >= 2)
                {
                    if (parts[0] == user && parts[1] == pass) // och här kontrolerar den om inloggningsuppgifter matchar alltså rätt 
                    {
                        Console.WriteLine("Inloggning lyckades!");
                        return true;
                    }
                }
            }

            Console.WriteLine("Fel användarnamn eller lösenord."); // och om inget matchar då - misslyckad inloggning
            return false;
        }
    }
}