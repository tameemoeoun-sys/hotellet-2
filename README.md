# Hotell
vad programmet gör!
det här programmet är till att hantera hotellrum. det man kan göra som du bad om är att kunna se alla run ,se vilka rum som är upptagna, se vilka rum som är lediga, boka en gäst, checka ut en gäst, markera rum som är otillgängligt och även markera rum som tillgängligt igen 

och allt info sparas i filen room.txt så man inte tappar något när man stänger programmet.




Jag gjorde en enum som du nämnde att man bör göra, för RoomStatus för att ett rum bara ska kunna vara Ledigt, Upptaget eller Otillgängligt. Då minskar risken att jag skriver fel det blev enklare genom det mindre fel då själva data förstår enklare.  
Och gjorde en Room-klass för att samla nummer, gäst och status på ett ställe så det blir lättare att hålla koll på rummen.  

Men från hela början har jag planerat alltså hur jag bör börja och sendan började jag men jag la tid en i taget för marje metod det blev enklare och även medans jag codar har jag plaserat allt i ordning också så är det tydligar vilken till vad osv. 

Även använder en lista med alla rum för att lätt kunna gå igenom dem när jag vill visa, boka eller checka ut.  
Jag sparar direkt efter ändring för att jag inte vill tappa information om programmet stängs så att allting sparas.


Och la in exempelrum om filen saknas så att programmet funkar direkt utan att behöva skapa filen själv.  
Använder TryParse för rumsnummer så att programmet inte kraschar om någon skriver fel.  
Jag kollar alltid status innan bokning eller utcheckning för att undvika konstiga fel, t.ex. boka ett redan upptaget rum.  
Jag tar bort gästen automatiskt när ett rum blir otillgängligt så det inte står en gäst i ett rum som inte går att boka.  
Och jag visar gästens namn när rummet är upptaget så man ser direkt vem som bor där.  
Jag använde en loop med meny så programmet fortsätter tills man väljer att avsluta.  
och även använder switch för menyval istället för många if-satser för att det blir lättare att läsa och lägga till fler alternativ.  
Jag delar upp filrader med semikolon för att separera nummer, status och gäst för att filen ska vara enkel att läsa och förstå.  
Jag sparar null i gästfältet om rummet är ledigt eller otillgängligt för att det ska vara tydligt att ingen bor där.  
Jag sparar status som text i filen så man kan läsa filen manuellt och förstå direkt.  
Jag skriver alltid ut felmeddelanden om något går fel så användaren vet vad som hände.  
Jag delar upp koden i olika metoder för visa, boka, checka ut osv. så att koden blir lättare att läsa och ändra senare.  


Console.Write("Ange gästens namn: "); // ber om gästens namn
                    string namn = Console.ReadLine(); // läser in det 
                    if (string.IsNullOrEmpty(namn)) // detta är för att bara kolla om namnet är tomt 
                    {
                        Console.WriteLine("Ogiltigt namn."); // så skriver den ut så
                        return;
                    }

när det gäller denna stycket alltså spesefikt (                    if (string.IsNullOrEmpty(namn)) // detta är för att bara kolla om namnet är tomt 
                    {
                        Console.WriteLine("Ogiltigt namn."); // så skriver den ut så
                        return;
                    }) så menar jag ifall man har råkat att bara trycka enter alltså inte gav ett namn så programmet skriva ut ogiltigt namn annars inget mer, man behövde inte ha den med men det blir bättre tänkte jag så att man när man väl bokar in en gäst så bokar man då en verkligen en namn alltså att namnet finnas annrs om jag skriver inget och gå vidare utan den så kommer den boka ett rum för ingen namn då. 

Och detta har jag använt mig av --> foreach (Room r in rooms) // går igenom alla rum  varje gång jag börjar en ny metod när det gäller att boka, avboka osv den här var väldigt viktig så att den chackar rummen och sedan vidare i coden ser man om rummet alltså är upptaget eller inte, oftast har jag påbörjat alltså inte riktigt börjat med det men menar efter man har ställt frågan tex ange gästens namn osv, men den har jag använt miga va också så att det blir rätt. 

if (r.Roomnummer == nummer) sedan har jag den efter åt ocskå så att det blir rätt, annars om rummet inte finns och man kör programmet utan if (r.Roomnummer == nummer) så kommer det blir fel ( den kommer inte äns köras utan den men om! den körs).

if (r.Status != RoomStatus.Otillgängligt) och även den har jag använt för att kolla tex om rummet/gästen finns ellr inte alttså Om rummets status inte är lika med Otillgängligt, d.vs att den ser om rummet är upptaget ellr tillgänlig. 
                    
