# Lecția 12. Evidența colegiului cu filtre

Aplicație C# cu Avalonia și SQLite, bazată pe evidența colegiului din lecția 11. Din rădăcina repository-ului, rulează cu .NET 10.

```sh
dotnet run --project "Anul 3/programareaVizuala/Lectia 12/Lectia12.csproj"
```

`ColegiuDB.sql` creează baza de date cu cele opt grupe CEITI și cei 276 de elevi. Pe Linux, baza se află la
`~/.local/share/Lectia12/ColegiuDB.sqlite` sau `$XDG_DATA_HOME/Lectia12/ColegiuDB.sqlite` dacă ai setat `XDG_DATA_HOME`.
Aplicația încarcă fișierul SQL când creează baza. Pentru a reveni la catalogul inițial, închide aplicația și șterge
`ColegiuDB.sqlite` înainte de următoarea pornire.

- **Programare, anul 3** · P-2431c, P-2432c și P-2433
- **Programare, anul 2** · P-2521c
- **Programare, anul 1** · P-2611c
- **Dezvoltarea aplicațiilor web, anul 3** · W-2431 și W-2432c
- **Rețele de calculatoare, anul 3** · R-2431

Numele, prenumele și denumirile grupelor provin din directorul consultat la 4 decembrie 2026.
[CEITI, Elevi actuali](https://ceiti.md/elevi-actuali/) · [Lista grupelor](https://api.ceiti.md/candidati/curenti)

- Comută între **Grupe**, **Elevi** și **Specialități** folosind selectorul de sus.
- În **Grupe**, caută după grupă sau specialitate și filtrează după specialitate și an de studiu. În **Elevi**,
  caută după nume sau prenume și filtrează după grupă. În **Specialități**, caută după denumire.
- Tabelul se actualizează automat la 250 ms după ultima schimbare a filtrelor. **Resetează** afișează din nou toate
  rândurile tabelului curent. Bara de stare afișează numărul de rezultate și timpul interogării.
- Selectează un rând pentru a încărca datele în formularul din dreapta. **Modifică** și **Șterge** folosesc ID-ul rândului
  selectat. **Adaugă** creează o înregistrare nouă.
- Pentru o grupă, alege specialitatea din listă și introdu un an de studiu între 1 și 4. Pentru un elev, introdu ID-ul afișat în tabelul **Grupe**.
- Formularul se golește după o modificare reușită a bazei de date, când schimbi tabelul sau când filtrele ascund
  rândul selectat. Cât timp rândul rămâne vizibil, formularul păstrează valorile în curs de editare.
- Ștergerea unei grupe șterge și elevii ei, după confirmare. Pentru a șterge o specialitate folosită, schimbă mai întâi specialitatea grupelor care o folosesc.

`ConectareaBD.cs` construiește șirul de conexiune privat, activează cheile străine pentru fiecare conexiune și execută comenzile SQL parametrizate. SQLite folosește permisiunile sistemului de fișiere. Aplicația creează directorul bazei de date pe Linux cu acces limitat la utilizatorul curent.

[Enunțul lecției 11](https://docs.google.com/document/d/1uCRooXZXwANq2nZCwYIuCZv9uo7byzH7/edit)
