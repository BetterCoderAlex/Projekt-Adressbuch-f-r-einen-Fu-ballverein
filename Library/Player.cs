// ========================================================
// Projekt:      Adressbuch für den Fußballverein Weiz
// Datei:        Player.cs
// Beschreibung: Verwaltet Daten von Spielern
// Autor:    	 BetterCoderAlex
// Erstellt:     04.11.2026
// 
// History: 	 04.11.2026 Grundbaustein des Spielers
// History: 	 25.11.2026 Möglichkeit hinzugefügt, Daten des Spielers zu speichern
// =========================================================

namespace Library;

public class Player
{
    public int SpielerID { get; set; }
    public string Vorname { get; set; } = "";
    public string Nachname { get; set; } = "";
    public string? Adresse { get; set; }
    public string? PLZ { get; set; }
    public string? Telefonnummer { get; set; }
    public string? Rückennummer { get; set; }
}