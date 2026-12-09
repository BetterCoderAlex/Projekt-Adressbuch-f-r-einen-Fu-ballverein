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
// History:      01.12.2026 Starting too build the loop for the User Interactions; to add / remove players etc (BCA)
// History:      02.12.2026 Implementing all the functions for the Trainers in the loop (BCA)   
// History:      09.12.2026 Implementing all the functions for the Players in the loop (BCA)
// =========================================================
using Library;
using System.Text;

public class Program1
{

    private static void LoadPlayers(string path, List<Player> players)
    {
        if (!File.Exists(path))
        {
            return;
        }

        string[] lines = File.ReadAllLines(path);

        // Zeile 1 ist die Überschrift. Das alte Dateiformat hatte feste Spaltenbreiten;
        // das neue Format verwendet | als Trennzeichen.
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields;
            if (line.Contains('|'))
            {
                fields = line.Split('|');
            }
            else
            {
                string GetPart(int start, int length) =>
                    line.Length > start
                        ? line.Substring(start, Math.Min(length, line.Length - start)).Trim()
                        : string.Empty;

                fields = new[]
                {
                    GetPart(0, 11),  // SpielerID
                    GetPart(11, 15), // Vorname
                    GetPart(26, 17), // Nachname
                    GetPart(43, 15), // Rückennummer
                    GetPart(58, 8),  // PLZ
                    GetPart(66, line.Length), // Adresse
                    string.Empty     // Im alten Format gab es keine Telefonnummer
                };
            }

            if (fields.Length < 7 || !int.TryParse(fields[0], out int id))
            {
                continue;
            }

            var player = new Player(id, fields[1], fields[2])
            {
                Rückennummer = fields[3],
                PLZ = fields[4],
                Adresse = fields[5],
                Telefonnummer = fields[6]
            };

            players.Add(player);
        }

        // Migriert beim ersten Laden das alte Tabellenformat ins neue Format.
        SavePlayers(path, players);
    }

    private static void SavePlayers(string path, List<Player> players)
    {
        var lines = new List<string>
        {
            "SpielerID|Vorname|Nachname|Rückennummer|PLZ|Adresse|Telefonnummer"
        };

        foreach (Player player in players)
        {
            lines.Add(string.Join("|",
                player.SpielerID,
                player.GetVorname(),
                player.GetNachname(),
                player.Rückennummer ?? string.Empty,
                player.PLZ,
                player.Adresse ?? string.Empty,
                player.Telefonnummer ?? string.Empty
            ));
        }

        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllLines(path, lines);
    }

    private static void LoadTrainers(string path, List<Trainer> trainers)
    {
        if (!File.Exists(path))
        {
            return;
        }

        string[] lines = File.ReadAllLines(path);

        // Das alte Trainer-Dateiformat hatte feste Spaltenbreiten;
        // das neue Format verwendet | als Trennzeichen.
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] fields;
            if (line.Contains('|'))
            {
                fields = line.Split('|');
            }
            else
            {
                string GetPart(int start, int length) =>
                    line.Length > start
                        ? line.Substring(start, Math.Min(length, line.Length - start)).Trim()
                        : string.Empty;

                fields = new[]
                {
                    GetPart(0, 12),  // TrainerID
                    GetPart(12, 15), // Vorname
                    GetPart(27, 18), // Nachname
                    GetPart(45, 18), // Adresse
                    GetPart(63, 8),  // PLZ
                    GetPart(71, 20), // Email
                    GetPart(91, line.Length) // Telefonnummer
                };
            }

            if (fields.Length < 7 || !int.TryParse(fields[0], out int id))
            {
                continue;
            }

            var trainer = new Trainer(id, fields[1], fields[2])
            {
                Adresse = fields[3],
                PLZ = fields[4],
                Email = fields[5],
                Telefonnummer = fields[6]
            };

            trainers.Add(trainer);
        }

        // Migriert beim ersten Laden das alte Tabellenformat ins neue Format.
        SaveTrainers(path, trainers);
    }

    private static void SaveTrainers(string path, List<Trainer> trainers)
    {
        var lines = new List<string>
        {
            "TrainerID".PadRight(12) + 
            "|".PadRight(2) + 
            "Vorname".PadRight(15) + 
            "|".PadRight(2) + 
            "Nachname".PadRight(15) + 
            "|".PadRight(2) + 
            "Adresse".PadRight(18) + 
            "|".PadRight(2) + 
            "PLZ".PadRight(6) + 
            "|".PadRight(2) + 
            "Email".PadRight(18) + 
            "|".PadRight(2) + 
            "Telefonnummer".PadRight(15)
        };

        foreach (Trainer trainer in trainers)
        {
            lines.Add(string.Join("|",
                $"{trainer.TrainerID}".PadRight(12),
                $"{trainer.getVorname()}".PadRight(15),
                $"{trainer.getNachname()}".PadRight(15),
                trainer.Adresse ?? string.Empty,
                $"{trainer.PLZ}".PadRight(6),
                trainer.Email ?? string.Empty,
                trainer.Telefonnummer ?? string.Empty
            ));
        }

        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllLines(path, lines);
    }


    public static int Main(string[] args)
    {
        // paths for the StringWriters
        string path_p = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../../Vereinskontakte/Players.txt")
        );
        string path_s = "../Vereinskontakte/Sponsors.txt";
        string path_t = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../../Vereinskontakte/Trainer.txt")
        );

        bool exit = false;

        // Options to navigate through the Addressbook
        // E for Exit; H for Help; At to Add a Trainer; As to Add a Sponsor;
        // Ap to Add a Player; Pp to Print all Players; Ps to Print all Sponsors;
        // Pt to Print all Trainers; Rt to remove a trainer; Rs to remove a sponsor;
        // Rp to remove a player
        string[] Options = { "E", "H", "At", "As", "Ap", "Pp", "Ps", "Pt", "Rp", "Rs", "Rt" };
        string choosenOption = string.Empty;
        List<Trainer> trainers = new();
        List<Player> players = new();
        LoadTrainers(path_t, trainers);
        LoadPlayers(path_p, players);

        var text_s = new StringBuilder(); //in eine Schleife versetzen

        System.Console.WriteLine("================");
        System.Console.WriteLine("   Adressbuch   ");
        System.Console.WriteLine("================");

        while (exit == false)
        {
            System.Console.WriteLine("\nWas möchtest du tun? (H für help): ");
            choosenOption = Console.ReadLine() ?? string.Empty;

            if (choosenOption == Options[1])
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
            if (choosenOption == Options[0]) // Exit
            {
                exit = true;
            }
            else if (choosenOption == Options[2]) // Add Trainer
            {
                System.Console.WriteLine("Vorname des Trainers: ");
                string trainerVorname = Console.ReadLine() ?? "";

                System.Console.WriteLine("Nachname des Trainers: ");
                string trainerNachname = Console.ReadLine() ?? "";

                System.Console.WriteLine("Adresse des Trainers: ");
                string trainerAdresse = Console.ReadLine() ?? "";

                System.Console.WriteLine("PLZ des Trainers: ");
                string trainerPLZ = Console.ReadLine() ?? "";

                System.Console.WriteLine("Email-Adresse des Trainers: ");
                string trainerEmailAdresse = Console.ReadLine() ?? "";

                System.Console.WriteLine("Telefonnummer des Trainers: ");
                string trainerTelefonnummer = Console.ReadLine() ?? "";

                Trainer newTrainer = new Trainer(trainerVorname, trainerNachname);
                newTrainer.Adresse = trainerAdresse;
                newTrainer.PLZ = trainerPLZ;
                newTrainer.Email = trainerEmailAdresse;
                newTrainer.Telefonnummer = trainerTelefonnummer;

                trainers.Add(newTrainer);
                SaveTrainers(path_t, trainers);

            }
            else if (choosenOption == Options[3]) // Add Sponsor
            {

            }
            else if (choosenOption == Options[4]) // Add Player
            {
                System.Console.WriteLine("Vorname des Spielers: ");
                string playerVorname = Console.ReadLine() ?? "";

                System.Console.WriteLine("Nachname des Spielers: ");
                string playerNachname = Console.ReadLine() ?? "";

                System.Console.WriteLine("Adresse des Spielers: ");
                string playerAdresse = Console.ReadLine() ?? "";

                System.Console.WriteLine("PLZ des Spielers: ");
                string playerPLZ = Console.ReadLine() ?? "";

                System.Console.WriteLine("Telefonnummer des Spielers");
                string playerTelefonnummer = Console.ReadLine() ?? "";

                System.Console.WriteLine("Rückennummer des Spielers: ");
                string playerRückkennummer = Console.ReadLine() ?? "";

                Player newPlayer = new Player(playerVorname, playerNachname);
                newPlayer.Adresse = playerAdresse;
                newPlayer.PLZ = playerPLZ;
                newPlayer.Telefonnummer = playerTelefonnummer;
                newPlayer.Rückennummer = playerRückkennummer;

                players.Add(newPlayer);
                SavePlayers(path_p, players);
            }
            else if (choosenOption == Options[5]) // Print Players in a seperate File
            {
                SavePlayers(path_p, players);
            }
            else if (choosenOption == Options[6]) // Print Sponsors in a seperate File
            {

            }
            else if (choosenOption == Options[7]) // Print Trainers in a seperate File
            {
                SaveTrainers(path_t, trainers);
            }
            else if (choosenOption == Options[8]) // Remove Player
            {
                System.Console.WriteLine("ID des Spielers der entfernt werden soll");
                string playerID = Console.ReadLine();
                if (int.TryParse(playerID, out int parsedPlayerID))
                {
                    int anzahlEntfernt = players.RemoveAll(
                    p => p.SpielerID == parsedPlayerID
                    );

                    if (anzahlEntfernt > 0)
                    {
                        SavePlayers(path_p, players);
                    }

                    if (anzahlEntfernt == 0)
                    {
                        System.Console.WriteLine("kein Spieler mit dieser ID gefunden");
                    }
                }
            }
            else if (choosenOption == Options[9]) // Remove Sponsor
            {

            }
            else if (choosenOption == Options[10]) // Remove Trainer
            {
                System.Console.WriteLine("ID of the Trainer you want to be removed");
                string trainerID = Console.ReadLine();
                if (int.TryParse(trainerID, out int parsedTrainerID))
                {
                    int anzahlEntfernt = trainers.RemoveAll(
                    t => t.TrainerID == parsedTrainerID
                    );

                    if (anzahlEntfernt > 0)
                    {
                        SaveTrainers(path_t, trainers);
                    }

                    if (anzahlEntfernt == 0)
                    {
                        System.Console.WriteLine("kein Trainer mit dieser ID gefunden");
                    }
                }
            }
        }

        Sponsors Knapp = new Sponsors("Knapp", "kin.office@knapp.com");
        Knapp.firmenAdresse = "Günter-Knapp-Straße 5-7";
        Knapp.firmenPLZ = "8075 Hart bei Graz";

        Sponsors Reifeisen = new Sponsors("Reifeisen", "direct@raiffeisen.ch");
        Reifeisen.firmenAdresse = "Stadtpark 9";
        Reifeisen.firmenPLZ = "1030 Wien";

        List<Sponsors> sponsors = new();
        sponsors.Add(Knapp);
        sponsors.Add(Reifeisen);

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
                $"{(s.firmenAdresse ?? "-").PadRight(20)}" +
                $"{s.firmenPLZ}"
            );
            text_s.AppendLine();
        }

        File.WriteAllText(path_s, text_s.ToString());

        return 0;
    }

}
