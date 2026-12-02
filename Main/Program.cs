// ========================================================
// Projekt:      Adressbuch für den Fußballverein Weiz
// Datei:        Main.cs
// Beschreibung: Verwaltet Kunden und deren Daten.
// Autor:    	 BetterCoderAlex
// Erstellt:     04.11.2026
// 
// History: 	 04.11.2026 Testing Player Base (BCA)
// History:      11.11.2026 Testing the Sponsors Base (BCA)
// History:      18.11.2026 Testing the File Writing (BCA)
// History:      25.11.2026 Branched from Main to test User inputs (BCA)
// History:      02.12.2026 Starting too build the loop for the User Interactions; to add / remove players etc (BCA)
// =========================================================
using Library;
using System.Text;

public class Program1
{
    public static int Main(string[] args)
    {

        bool exit = false;
    
        // Options to navigate through the Addressbook
        // E for Exit; H for Help; At to Add a Trainer; As to Add a Sponsor;
        // Ap to Add a Player; Pp to Print all Players; Ps to Print all Sponsors;
        // Pt to Print all Trainers; Rt to remove a trainer; Rs to remove a sponsor;
        // Rp to remove a player
        string[] Options = {"E", "H", "At", "As", "Ap", "Pp", "Ps", "Pt", "Rp", "Rs", "Rt"};
        string choosenOption;

        System.Console.WriteLine("================");
        System.Console.WriteLine("   Adressbuch   ");
        System.Console.WriteLine("================");

        while (exit == false)
        {
            System.Console.WriteLine("\nWas möchtest du tun? (H für help): ");
            choosenOption = Console.ReadLine();

            if(choosenOption == Options[1])
            {
                System.Console.WriteLine(
                    "H -- Help\n" +
                    "E -- Exit Apllication\n" +
                    "At -- Add a Trainer\n" +
                    "Ap -- Add a Player\n" +
                    "As -- Add a Sponsor\n" +
                    "Rt -- Remove a Trainer\n" +
                    "Rp -- Remove a Player\n" +
                    "Rs -- Remove a Sponsor\n" +
                    "Pt -- Print the Trainer List\n" +
                    "Pp -- Print the Player List\n" +
                    "Ps -- Print the Sponsors List" 
                );
            }
            if(choosenOption == Options[0]) // Exit
            {
                exit = true;
            }
            else if (choosenOption == Options[2]) // Add Trainer
            {
                System.Console.WriteLine("Vorname des Trainers: ");
                string vorname = Console.ReadLine() ?? "";

                System.Console.WriteLine("Nachname des Trainers: ");
                string nachname = Console.ReadLine() ?? "";

                System.Console.WriteLine("Adresse des Trainers: ");
                string adresse = Console.ReadLine() ?? "";

                System.Console.WriteLine("PLZ des Trainers: ");
                string PLZ = Console.ReadLine() ?? "";

                System.Console.WriteLine("");
            }
            else if (choosenOption == Options[3]) // Add Sponsor
            {
                
            }
            else if (choosenOption == Options[4]) // Add Player
            {
                
            }
            else if (choosenOption == Options[5]) // Print Players
            {
                
            }
            else if (choosenOption == Options[6]) // Print Sponsors
            {
                
            }
            else if (choosenOption == Options[7]) // Print Trainers
            {
                
            }
            else if (choosenOption == Options[8]) // Remove Player
                    {
                
            }
            else if (choosenOption == Options[9]) // Remove Sponsor
            {
                
            }
            else if (choosenOption == Options[10]) // Remove Trainer
            {
                
            }
        }  
        // path to where the information gets saved
        string path_p = "../Vereinskontakte/Players.txt";
        string path_s = "../Vereinskontakte/Sponsors.txt";
        string path_t = "../Vereinskontakte/Trainer.txt";

        // Player are created here
        Player player_1 = new Player("Alexander", "Preinsberger");
        player_1.Adresse = "Musterstraße 123";
        player_1.PLZ = "8224";
        player_1.Rückennummer = "10";
        player_1.Telefonnummer = "+43 664 12345678";

        Player player_2 = new Player("Nikolai", "Andrejek");
        player_2.Adresse = "Musterstraße 321";
        player_2.PLZ = "8243";
        player_2.Rückennummer = "11";
        player_2.Telefonnummer = "+43 664 21345678";

        List<Player> players = new();
        players.Add(player_1);
        players.Add(player_2);

        Sponsors Knapp = new Sponsors("Knapp", "kin.office@knapp.com");
        Knapp.firmenAdresse = "Günter-Knapp-Straße 5-7";
        Knapp.firmenPLZ = "8075 Hart bei Graz";

        Sponsors Reifeisen = new Sponsors("Reifeisen", "direct@raiffeisen.ch");
        Reifeisen.firmenAdresse = "Stadtpark 9";
        Reifeisen.firmenPLZ = "1030 Wien";

        List<Sponsors> sponsors = new();
        sponsors.Add(Knapp);
        sponsors.Add(Reifeisen);

        Trainer trainer_1 = new Trainer("Adolf", "Brückler");
        trainer_1.Adresse = "Straße Muster 91";
        trainer_1.PLZ = "8364";
        trainer_1.Telefonnummer = "+43 664 7654312";

        Trainer trainer_2 = new Trainer("Eva", "Teichtal");
        trainer_2.Adresse = "Baumweg 12";
        trainer_2.PLZ = "1982";
        trainer_2.Email = "eva.teichtal@example.com";

        List<Trainer> trainers = new();

        trainers.Add(trainer_1);
        trainers.Add(trainer_2);

        var text_t = new StringBuilder();

        text_t.AppendLine(
            "TrainerID".PadRight(12) +
            "Vorname".PadRight(15) +
            "Nachname".PadRight(18) +
            "Adresse".PadRight(18) +
            "PLZ".PadRight(8) +
            "Email".PadRight(20) +
            "Telefonnummer".PadRight(15)
            );

        foreach (Trainer t in trainers)
        {
            text_t.AppendLine(
                $"{t.TrainerID}".PadRight(12) +
                $"{t.getVorname()}".PadRight(15) +
                $"{t.getNachname()}".PadRight(18) +
                $"{t.Adresse}".PadRight(18) +
                $"{t.PLZ}".PadRight(8) +
                $"{t.Email}".PadRight(20) +
                $"{t.Telefonnummer}".PadRight(15)
            );
        }

        var text_s = new StringBuilder();

        text_s.AppendLine(
            "SponsorID".PadRight(11) +
            "Firmenname".PadRight(15) +
            "Firmenemail".PadRight(25) +
            "Firmenadresse".PadRight(20) +
            "FirmenPLZ"
        );

        text_s.AppendLine();

        foreach (Sponsors s in sponsors)
        {
            text_s.AppendLine(
                $"{s.SponsorID.ToString().PadRight(11)}" +
                $"{s.getFirmenname().PadRight(15)}" +
                $"{s.getFirmenEmail().PadRight(25)}" +
                $"{s.firmenAdresse.PadRight(20)}" +
                $"{s.firmenPLZ}"
            );
            text_s.AppendLine();
        }

        var text_p = new StringBuilder();

        text_p.AppendLine(
            "SpielerID".PadRight(11) +
            "Vorname".PadRight(15) +
            "Nachname".PadRight(17) +
            "Rückennummer".PadRight(15) +
            "PLZ".PadRight(8) +
            "Adresse"
        );

        text_p.AppendLine();

        foreach (Player player in players)
        {
            text_p.AppendLine(
                $"{player.SpielerID.ToString().PadRight(11)}" +
                $"{(player.GetVorname() ?? "-").PadRight(15)}" +
                $"{(player.GetNachname() ?? "-").PadRight(17)}" +
                $"{(player.Rückennummer ?? "-").PadRight(15)}" +
                $"{(player.PLZ ?? "-").PadRight(8)}" +
                $"{player.Adresse ?? "-"}"
            );
            text_p.AppendLine();
        }

        File.WriteAllText(path_p, text_p.ToString());
        File.WriteAllText(path_s, text_s.ToString());
        File.WriteAllText(path_t, text_t.ToString());
        return 0;
    }

}
