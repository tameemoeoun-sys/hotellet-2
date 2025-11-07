// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.IO;

namespace hotell
{
    //det skapar en uppräkning alltså enum för rumsstatus
    // här använder jag mig av enum för rumsstatus, den underlättar även när jag skriver koden alltså när man gör stav fel och gör även switch-case / if-satser mer läsbara (lättare). och enum ger tydliga och begränsade möjliga värden alltså (ledigt,upptaget/otillgängligt).
    enum RoomStatus
    {
        Ledigt,
        Upptaget,
        Otillgängligt
    }

    class Room //denna klassen har jag gjort för att representera rummet det för att samla rumsdata alltså rum nummer namnet på gästen och rummet nuvarande status ifall den är ledigt eller upptaget.
    {
        public int Roomnummer { get; set; } //rummets nummer 
        public string Gästnamn { get; set; } // namnet på gästen som bor i rummet 
        public RoomStatus Status { get; set; } // rummets nuvarande status alltså om den är ledigt eller upptaget

        public Room(int nummer, string gäst, RoomStatus status)
        {
            Roomnummer = nummer; // sätter rummets nummer 
            Gästnamn = gäst;// sätter gästerns namn vem det är 
            Status = status;// sättert rummets status 
        }
    }

    class Program
    {
        const string RoomsFile = "rooms.txt"; //filen lagrar rums data 
        const string UsersFile = "users.txt"; // samma sak här men lagrar användare för loginsysytem

        static void Main(string[] args) // och detta är huvudmotoden som kör programmet 
        {
            if (!LoginSystem.Login()) return; // anroppning login-sysytem innan programet startar

            List<Room> rooms = LoadRooms(); // ladda rum från fil

            bool running = true; // variablen för huvudloopen 
            while (running) // och detta vad den skriver ut senaden switchen där man kan välja i menyn
            {
                Console.WriteLine("Hej!\nVälkommen till hotellet!"); // n\ denna lägger jag till så att det hamnar i ny rad
                Console.WriteLine("\n--- Hotellmeny ---");
                Console.WriteLine("1. Visa alla rum");
                Console.WriteLine("2. Visa upptagna rum");
                Console.WriteLine("3. Visa lediga rum");
                Console.WriteLine("4. Boka in en gäst");
                Console.WriteLine("5. Checka ut en gäst");
                Console.WriteLine("6. Markera rum som otillgängligt");
                Console.WriteLine("7. Markera rum som tillgängligt");
                Console.WriteLine("8. Avsluta");
                Console.Write("Välj (1-8): ");
                string val = Console.ReadLine();
                // här kollar jag vad användaren har valt i menyn
                switch (val)
                {
                    case "1": VisaAllaRum(rooms); break;
                    case "2": VisaUpptagnaRum(rooms); break;
                    case "3": VisaLedigaRum(rooms); break;
                    case "4": BokaRum(rooms); break;
                    case "5": CheckaUtGäst(rooms); break;
                    case "6": MarkeraOtillgängligt(rooms); break;
                    case "7": MarkeraTillgängligt(rooms); break;
                    case "8": running = false; break; // och här avslutar loopen
                    default: Console.WriteLine("Ogiltigt val."); break;
                }
            }

            SaveRooms(rooms); // sparar rummets data innan programmet avlutas
            Console.WriteLine("Programmet avslutas. Hej då!");
        }


        static List<Room> LoadRooms()// metod som laddar rumetsdata från fil
        {
            List<Room> rooms = new List<Room>();

            if (!File.Exists(RoomsFile))
            {
                // om filen inte finns Skapa exempelrum och spara dem 
                rooms.Add(new Room(17, "Ali", RoomStatus.Upptaget)); // här lägger jag ett rum som är upptagen bokad till ali 
                rooms.Add(new Room(18, null, RoomStatus.Ledigt));// och denna rummet är ledigt som amn ser null.
                rooms.Add(new Room(19, "Lucas", RoomStatus.Upptaget));
                rooms.Add(new Room(20, null, RoomStatus.Ledigt));
                rooms.Add(new Room(21, "Ridvan", RoomStatus.Upptaget));
                SaveRooms(rooms); // här la jag till denna för att spara de nya rummen i filen 
                return rooms;// och den skickar tillbaka listan 
            }

            string[] lines = File.ReadAllLines(RoomsFile); // läser in filen rad för rad och sparar de i en array
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(';'); // delar upp rad i nummer, status och gäst
                if (parts.Length >= 2) // kollar att det finns minst nummer och status
                {
                    int nummer; // här gör jag en variabel för rumsnumret 
                    if (!int.TryParse(parts[0], out nummer)) continue;//här hoppar vi över otiltiga rader 
                    RoomStatus status = RoomStatus.Ledigt; // konvertera status från text till enum
                    if (parts[1] == "Upptaget") status = RoomStatus.Upptaget;// om texten är upptaget sätts det till upptaget
                    else if (parts[1] == "Otillgängligt") status = RoomStatus.Otillgängligt;// annars kollar jag om det står otillgängligt
                    string gast = null;// gästens namn, kan vara tomt
                    if (parts.Length >= 3 && parts[2] != "") gast = parts[2];// om det finns ett namn så sparar jag det

                    rooms.Add(new Room(nummer, gast, status));// lägger till rummet i listan
                }
            }

            return rooms;// returnerar listan med alla rum
        }

        static void SaveRooms(List<Room> rooms)// metoden sparar rumsdata till fil 
        {
            List<string> lines = new List<string>(); // gör en lista för alla rader som ska skrivas i filen
            foreach (Room r in rooms) // går igenom varje rum 
            { //konvertera status till text
                string statusText = r.Status == RoomStatus.Upptaget ? "Upptaget"
                                   : r.Status == RoomStatus.Otillgängligt ? "Otillgängligt"
                                   : "Ledigt"; // här gör jag om enum till text
                string guestText = string.IsNullOrEmpty(r.Gästnamn) ? "" : r.Gästnamn;// om gästen är null då blir det tomt
                lines.Add(r.Roomnummer + ";" + statusText + ";" + guestText); // skriver ihop allt till en rad med semikolon
            }
            File.WriteAllLines(RoomsFile, lines.ToArray());
        }

        static void VisaAllaRum(List<Room> rooms) // metod som visar alla rum och även deras status 
        {
            Console.WriteLine("Alla rum:"); // igen!! går igenom alla rum
            foreach (Room r in rooms)
            {
                string status = r.Status == RoomStatus.Upptaget ? "Upptaget (" + r.Gästnamn + ")"
                             : r.Status == RoomStatus.Otillgängligt ? "Otillgängligt"
                             : "Ledigt"; // bestämmer vad som ska stå beroende på status
                Console.WriteLine("Rum " + r.Roomnummer + ": " + status);
            }
        }

        static void VisaUpptagnaRum(List<Room> rooms) // och denna metoden gör så att det visar endast upptagna rum
        {
            Console.WriteLine("\nUpptagna rum:");
            bool found = false; // den här håller koll på om vi hittar något
            foreach (Room r in rooms)
            {
                if (r.Status == RoomStatus.Upptaget) // om rummet är upptaget då
                {
                    Console.WriteLine("Rum " + r.Roomnummer + " - Gäst: " + r.Gästnamn); // skriver ut vilket rum och vem som bor där
                    found = true; // markerar att vi hittade minst ett
                }
            }
            if (!found) Console.WriteLine("Inga upptagna rum."); // om inga rum var upptagna då!!
        }

        static void VisaLedigaRum(List<Room> rooms) // och här visar endast lediga rum
        {
            Console.WriteLine("\nLediga rum:");
            bool found = false; // håller koll om vi hittar något
            foreach (Room r in rooms)
            {
                if (r.Status == RoomStatus.Ledigt) // om rummet är ledigt
                {
                    Console.WriteLine("Rum " + r.Roomnummer + " är ledigt."); // skriver ut vilket rum som är ledigt
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Inga lediga rum."); //och detta om det inte hittar lediga rum alltså false
        }

        static void BokaRum(List<Room> rooms) // för att boka rum
        {
            Console.Write("Ange rumsnummer att boka: "); // ber användaren skriva rumsnummer
            string input = Console.ReadLine(); // kollar vad användaren skrev 
            int nummer;
            if (!int.TryParse(input, out nummer)) // kollar att det är ett giltigt tal
            {
                Console.WriteLine("Skriv ett giltigt tal."); // felmeddelande om det inte är det
                return;
            }

            foreach (Room r in rooms) // igen går igenom alla rum 
            {
                if (r.Roomnummer == nummer) // kollar om rummet finns 
                {
                    if (r.Status == RoomStatus.Otillgängligt) // och här kollar man om den är otillgänligt 
                    {
                        Console.WriteLine("Rummet är temporärt otillgängligt."); // då kan man inte boka den 
                        return;
                    }
                    if (r.Status == RoomStatus.Upptaget) // om rummet är upptaget 
                    {
                        Console.WriteLine("Rummet är redan upptaget.");
                        return;
                    }

                    Console.Write("Ange gästens namn: "); // ber om gästens namn
                    string namn = Console.ReadLine(); // läser in det 
                    if (string.IsNullOrEmpty(namn)) // detta är för att bara kolla om namnet är tomt 
                    {
                        Console.WriteLine("Ogiltigt namn."); // så skriver den ut så
                        return;
                    }

                    r.Gästnamn = namn;// sätter gästens namn på rummet 
                    r.Status = RoomStatus.Upptaget; // ändrar statusen till upptaget
                    SaveRooms(rooms);// sparar ändringen i filen
                    Console.WriteLine("Rum " + r.Roomnummer + " bokat för " + r.Gästnamn + "."); // skriver ut bekräftelse
                    return;
                }
            }

            Console.WriteLine("Rummet hittades inte."); // om rummet ine finns då skriver den ut rummet hittades inte 
        }

        static void CheckaUtGäst(List<Room> rooms) // och denna metoden gör så att checka ut en gäst
        {
            Console.Write("Ange rumsnummer att checka ut: "); // ber om rummets nummer 
            string input = Console.ReadLine(); // läser in svaret 
            int nummer;
            if (!int.TryParse(input, out nummer)) //kollar om det är ett tal
            {
                Console.WriteLine("Skriv ett giltigt tal.");
                return;
            }

            foreach (Room r in rooms) // går igenom alla rum 
            {
                if (r.Roomnummer == nummer) // och om rummet finns 
                {
                    if (r.Status != RoomStatus.Upptaget) // om rummet inte är upptaget
                    {
                        Console.WriteLine("Det finns ingen gäst i detta rum.");
                        return;
                    }

                    Console.WriteLine("Gäst " + r.Gästnamn + " har checkat ut från rum " + r.Roomnummer + ".");
                    r.Gästnamn = null; // tar bort gäst namn
                    r.Status = RoomStatus.Ledigt; // ändrar statuset till ledigt ist
                    SaveRooms(rooms);// sparar ändringar 
                    return;
                }
            }

            Console.WriteLine("Rummet hittades inte."); // om rummet inte finns 
        }

        static void MarkeraOtillgängligt(List<Room> rooms) // och denna metoden är för att markera ett rum som otillgängligt
        {
            Console.Write("Ange rumsnummer att markera otillgängligt: "); // ber om rumnummer först
            string input = Console.ReadLine(); // läser in svaret
            int nummer;
            if (!int.TryParse(input, out nummer)) // kollar att det är ett tal 
            {
                Console.WriteLine("Skriv ett giltigt tal.");
                return;
            }

            foreach (Room r in rooms) // går igenom alla rum 
            {
                if (r.Roomnummer == nummer) // om rummet finns 
                {
                    if (r.Status == RoomStatus.Otillgängligt) // om det redan är otillgängligt 
                    {
                        Console.WriteLine("Rummet är redan otillgängligt.");
                        return;
                    }

                    r.Gästnamn = null; // tar bort eventuell gäst 
                    r.Status = RoomStatus.Otillgängligt; // ändrar status till otillgängligt
                    SaveRooms(rooms);
                    Console.WriteLine("Rum " + r.Roomnummer + " markerat som otillgängligt."); // skriver ut bekräftelse då 
                    return;
                }
            }

            Console.WriteLine("Rummet hittades inte."); // om rummet inte finns 
        }

        static void MarkeraTillgängligt(List<Room> rooms) // metoden gör så att man kan ändra och gör rummet tillgängligt igen 
        {
            Console.Write("Ange rumsnummer att göra tillgängligt: ");
            string input = Console.ReadLine();
            int nummer;
            if (!int.TryParse(input, out nummer))
            {
                Console.WriteLine("Skriv ett giltigt tal.");
                return;
            }

            foreach (Room r in rooms) // går igenom alla rum 
            {
                if (r.Roomnummer == nummer) // kollar om rummet finns 
                {
                    if (r.Status != RoomStatus.Otillgängligt) // om rummet redan är tillgängligt eller upptaget
                    {
                        Console.WriteLine("Rummet är redan tillgängligt eller upptaget.");
                        return;
                    }

                    r.Status = RoomStatus.Ledigt;// ändrar status till ledigt
                    SaveRooms(rooms);
                    Console.WriteLine("Rum " + r.Roomnummer + " är nu tillgängligt."); // skriver ut bekräftelse 
                    return;
                }
            }

            Console.WriteLine("Rummet hittades inte."); // och sissst om rummet unte finns 
        }
    }
}