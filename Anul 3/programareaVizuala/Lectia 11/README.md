# Lecția 11. Evidența colegiului

Aplicație C# cu Avalonia și SQLite pentru laboratorul de operații CRUD. Din rădăcina repository-ului, rulează cu .NET 10 pe Linux.

```sh
dotnet run --project "Anul 3/programareaVizuala/Lectia 11/Lectia11.csproj"
```

La prima pornire, aplicația creează `~/.local/share/Lectia11/ColegiuDB.sqlite` și încarcă datele din `ColegiuDB.sql`. Dacă ai setat `XDG_DATA_HOME`, folosește acel director în loc de `~/.local/share`. Datele rămân în fișier între porniri.

- Comută între **Grupe**, **Elevi** și **Specialități** folosind selectorul de sus.
- Selectează un rând pentru a încărca datele în formular. **Modifică** și **Șterge** folosesc ID-ul rândului selectat. **Adaugă** creează o înregistrare nouă.
- Pentru o grupă, alege specialitatea din listă și introdu un an de studiu între 1 și 4. Pentru un elev, introdu ID-ul afișat în tabelul **Grupe**.
- Formularul se golește după o operație reușită, inclusiv **Afișează**, sau când schimbi tabelul. Dacă datele sunt invalide sau **Afișează** nu poate încărca tabelul, formularul păstrează valorile introduse.
- Ștergerea unei grupe șterge și elevii ei, după confirmare. Pentru a șterge o specialitate folosită, schimbă mai întâi specialitatea grupelor care o folosesc.

`ConectareaBD.cs` construiește șirul de conexiune privat, activează cheile străine pentru fiecare conexiune și execută comenzile SQL parametrizate. SQLite folosește permisiunile sistemului de fișiere. Aplicația creează directorul bazei de date pe Linux cu acces limitat la utilizatorul curent.

[Enunțul laboratorului](https://docs.google.com/document/d/1uCRooXZXwANq2nZCwYIuCZv9uo7byzH7/edit)
