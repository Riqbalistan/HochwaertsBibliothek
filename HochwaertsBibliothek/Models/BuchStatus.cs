namespace HochwaertsBibliothek.Models
{
    public enum BuchStatus
    {
        Ausleihbar = 0,   // frisch registriert
        Verliehen = 1,    // aktuell ausgeliehen
        InPruefung = 2,   // nach Rückgabe
        Verschollen = 3,  // nach 3. Mahnung
        Verkaufbar = 4,   // beschädigt nach Prüfung
        Abschreibbar = 5  // länger als 1 Jahr verschollen
    }
}