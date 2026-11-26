# Lecțiile 10 și 11. Evidența persoanelor

Aplicație C# cu Avalonia și SQLite. Pornește proiectul din rădăcina repository-ului cu .NET 10:

```sh
dotnet run --project "Anul 3/programareaVizuala/Lectia 10/Lectia10.csproj"
```

## Lecția 10

Apasă **Conectează** pentru a deschide `test.sqlite` și pentru a afișa datele din tabelul `Persoane`.
La prima conectare, aplicația creează fișierul lângă executabil și inserează trei persoane de exemplu.
În modul Debug, fișierul se află în `bin/Debug/net10.0/test.sqlite`.

## Lecția 11

- Completează numele și vârsta, apoi apasă **Adaugă** pentru a insera un rând nou, chiar dacă ai selectat deja un rând.
- Selectează un rând pentru a încărca datele în formular. Apasă **Modifică** pentru a salva
  sau **Șterge** pentru a elimina persoana.
- Caută după un fragment din nume. Căutarea ignoră majusculele. **Arată toate** elimină filtrul.

Modificările se salvează imediat în fișier. `PersonDatabase.cs` conține comenzile SQL cu parametri,
iar `MainWindow.axaml.cs` validează formularul și actualizează grila.
