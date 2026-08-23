# Hochwärts Bibliothek

Webbasierte Bibliotheksverwaltung mit ASP.NET Core MVC, Entity Framework Core und Microsoft SQL Server LocalDB.

Die Anwendung verwaltet Bücher, physische Verleihobjekte, Ausleihen und Mahnungen. Zusätzlich werden Benutzerkonten über ASP.NET Core Identity verwaltet. Der Verleihprozess bildet verschiedene Buchzustände ab und berücksichtigt die Rückgabe, Prüfung, Beschädigung und Verschollenheit von Büchern.

## Funktionen

- Registrierung und Anmeldung von Benutzern
- Verwaltung von Büchern
- Verwaltung einzelner Verleihobjekte
- Ausleihe von verfügbaren Büchern
- Rückgabe ausgeliehener Bücher
- Prüfung zurückgegebener Bücher
- Statusverwaltung der Verleihobjekte
- Verwaltung von Mahnungen
- automatische Erzeugung von Mahnungen für überfällige Ausleihen
- Erfassung des Beschädigungsgrades eines Buches
- Behandlung verschollener Bücher
- Seed-Daten für eine initiale Büchersammlung
- Responsive Weboberfläche mit Bootstrap 5
- Navigation über ein Offcanvas-Menü

## Technologien

### Backend

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core 10
- ASP.NET Core Identity
- Microsoft SQL Server
- SQL Server LocalDB

### Frontend

- Razor Views
- HTML
- CSS
- Bootstrap 5
- JavaScript

### Entwicklung und Datenbank

- EF Core Migrationen
- `dotnet-ef` 10.0.3
- SQL Server LocalDB

## Architektur

```text
Browser
   │
   ▼
ASP.NET Core MVC
   │
   ├── Razor Views
   ├── Identity
   ├── Controller
   └── Services
          │
          ▼
   Entity Framework Core
          │
          ▼
   SQL Server / LocalDB
```

## Fachlicher Ablauf

Ein Verleihobjekt kann verschiedene Zustände durchlaufen:

```text
Ausleihbar
    │
    ▼
Verliehen
    │
    ▼
In Prüfung
   ├──────────────► Ausleihbar
   │
   └──────────────► Verkaufbar

Verliehen
    │
    ▼
Verschollen
```

Der aktuelle Status wird über das Enum `BuchStatus` abgebildet.

Zusätzlich wird ein Beschädigungsgrad über `Beschaedigungsgrad` gespeichert.

## Projektstruktur

```text
HochwaertsBibliothek/
├── HochwaertsBibliothek/
│   ├── Areas/
│   │   └── Identity/
│   ├── Controllers/
│   ├── Data/
│   │   └── Seed/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.json
│   └── HochwaertsBibliothek.csproj
│
├── dotnet-tools.json
└── HochwaertsBibliothek.slnx
```

## Datenmodell

Die wichtigsten Entitäten sind:

### Buch

Enthält bibliografische Informationen wie:

- Titel
- Autor
- Erscheinungsjahr
- ISBN
- Klappentext
- Inhalt

Ein Buch kann mehrere Verleihobjekte besitzen.

### Verleihobjekt

Repräsentiert ein konkretes ausleihbares Exemplar eines Buches.

Enthält unter anderem:

- Buchreferenz
- Status
- Beschädigungsgrad
- Datum, seit dem das Exemplar als verschollen gilt

### Ausleihe

Speichert:

- Benutzer
- Verleihobjekt
- Ausleihdatum
- Fälligkeitsdatum
- Rückgabedatum
- Abschlussstatus

### Mahnung

Speichert:

- zugehörige Ausleihe
- Mahnstufe
- Mahnbetrag
- Mahndatum

### Benutzer

Die Benutzerverwaltung basiert auf ASP.NET Core Identity.

Zusätzlich zum Identity-Konto besitzt `ApplicationUser` unter anderem:

- DisplayName
- IstSchueler
- Ausleihen des Benutzers

## Authentifizierung

Die Anwendung verwendet ASP.NET Core Identity.

Benutzer können sich registrieren und anmelden. Bei der Registrierung werden unter anderem Name, E-Mail-Adresse und Passwort erfasst.

Die Anwendung ist so konfiguriert, dass ein bestätigtes Konto für die Anmeldung erforderlich ist.

Bestimmte Bereiche, insbesondere die Ausleihverwaltung, sind nur für angemeldete Benutzer zugänglich.

## Services

Die Geschäftslogik des Verleihprozesses ist teilweise in Services ausgelagert.

### `VerleihService`

Der Service übernimmt unter anderem:

- Ausleihe
- Rückgabe
- Statusänderungen
- Prüfungsabläufe
- Verschollen-Markierung
- Abschreibungslogik
- Erzeugung von Mahnungen

### `VerleihobjektStateMachine`

Die State Machine kapselt die zulässigen Statusübergänge eines Verleihobjekts.

Dadurch wird beispielsweise verhindert, dass ein nicht ausgeliehenes Buch direkt zurückgegeben oder ein nicht geprüftes Buch wieder freigegeben wird.

## Datenbank

Die Anwendung verwendet SQL Server LocalDB.

Die Verbindung ist in `appsettings.json` konfiguriert:

```text
(localdb)\MSSQLLocalDB
```

Datenbankname:

```text
HochwaertsBibliothek
```

## Seed-Daten

Beim Erstellen des Datenbankmodells werden über `BuchSeed` initiale Buchdatensätze angelegt.

Die Seed-Daten werden in:

```text
Data/Seed/BuchSeed.cs
```

definiert.

## Voraussetzungen

Für die lokale Ausführung werden benötigt:

- Windows
- .NET 10 SDK
- SQL Server LocalDB
- eine IDE wie Visual Studio oder VS Code
- optional das installierte `dotnet-ef` Tool

Das Projekt enthält bereits eine lokale Tooldefinition:

```text
dotnet-tools.json
```

mit `dotnet-ef` Version 10.0.3.

## Datenbank einrichten

Im Projektverzeichnis:

```powershell
dotnet restore
```

Anschließend die Datenbank über die vorhandenen EF-Core-Migrationen erstellen:

```powershell
dotnet ef database update
```

## Anwendung starten

Im Projektordner des ASP.NET-Core-Projekts:

```powershell
dotnet run
```

Die Anwendung verwendet gemäß `launchSettings.json` standardmäßig:

```text
http://localhost:5259
https://localhost:7123
```

## Wichtige Bereiche der Anwendung

Über das Hauptmenü können unter anderem folgende Bereiche erreicht werden:

- Startseite
- Bücher
- Verleihobjekte
- Ausleih-Historie
- Bücher in Prüfung
- Anmeldung / Registrierung

## Projektstatus

Abgeschlossenes Ausbildungs- bzw. Schulprojekt.

## Lizenz

Für dieses Repository wurde keine Open-Source-Lizenz festgelegt.

Ohne ausdrücklich erteilte Lizenz gelten grundsätzlich die gesetzlichen Urheberrechte.
