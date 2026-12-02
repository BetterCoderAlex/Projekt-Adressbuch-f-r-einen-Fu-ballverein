// ========================================================
// Projekt:      Adressbuch für den Fußballverein Weiz
// Datei:        PlayerRepository.cs
// Beschreibung: Datenbankverwaltung von Spielern
// Autor:    	 andrej240062
// Erstellt:     25.11.2026
// 
// History: 	 25.11.2026 Erstellung der Datenbankverwaltung für Spieler des Fußballvereins Weiz
// =========================================================

using Microsoft.Data.Sqlite;

namespace Library;

public class PlayerRepository
{
    private readonly string _cs = "Data Source=verein.db";

    public PlayerRepository()
    {
        using var con = new SqliteConnection(_cs);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS players (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            vorname TEXT NOT NULL,
            nachname TEXT NOT NULL,
            adresse TEXT,
            plz TEXT,
            telefonnummer TEXT,
            rueckennummer TEXT)";
        cmd.ExecuteNonQuery();
    }

    public List<Player> GetAll()
    {
        var list = new List<Player>();
        using var con = new SqliteConnection(_cs);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT id, vorname, nachname, adresse, plz, telefonnummer, rueckennummer FROM players";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Player
            {
                SpielerID = r.GetInt32(0),
                Vorname = r.GetString(1),
                Nachname = r.GetString(2),
                Adresse = r.IsDBNull(3) ? null : r.GetString(3),
                PLZ = r.IsDBNull(4) ? null : r.GetString(4),
                Telefonnummer = r.IsDBNull(5) ? null : r.GetString(5),
                Rückennummer = r.IsDBNull(6) ? null : r.GetString(6)
            });
        }
        return list;
    }

    public void Add(Player p)
    {
        using var con = new SqliteConnection(_cs);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO players (vorname, nachname, adresse, plz, telefonnummer, rueckennummer)
                            VALUES ($v, $n, $a, $p, $t, $r)";
        cmd.Parameters.AddWithValue("$v", p.Vorname);
        cmd.Parameters.AddWithValue("$n", p.Nachname);
        cmd.Parameters.AddWithValue("$a", (object?)p.Adresse ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$p", (object?)p.PLZ ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$t", (object?)p.Telefonnummer ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$r", (object?)p.Rückennummer ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var con = new SqliteConnection(_cs);
        con.Open();
        var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM players WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}