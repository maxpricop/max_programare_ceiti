# Lecția 9: Gestionarea produselor

Aplicație desktop C# cu Avalonia 12.1.2 și .NET 10, realizată după lucrarea
de laborator nr. 10. Aplicația folosește Avalonia și acceptă fișiere CSV, TXT, XML și JSON.
Interfața este în română și folosește controalele standard din tema Simple.

Din rădăcina repository-ului:

```sh
dotnet run --project "Anul 3/programareaVizuala/Lectia 9/ProductManagement.csproj"
```

Introduceți ID-ul, denumirea, categoria, prețul și cantitatea, apoi apăsați
„Adaugă produs”. Pentru ștergere, selectați un rând și apăsați
„Șterge produsul selectat”. Tabelul nu permite editarea directă a celulelor.

În câmpul „Calea fișierului” puteți introduce o cale absolută sau una relativă la
folderul executabilului. Valoarea inițială este `Data/produse.csv`.
La compilare, fișierele de exemplu din `Data` sunt copiate lângă executabil,
în `bin/Debug/net10.0/Data`. Apăsați „Importă CSV” pentru a încărca exemplul CSV.
Pentru exemplul TXT, introduceți `Data/produse.txt` și apăsați „Importă TXT”.
Pentru XML și JSON, folosiți `Data/produse.xml` sau `Data/produse.json` și butonul de import aferent.
Alegeți butonul de import sau export corespunzător formatului fișierului.
Exportul salvează lista în calea indicată și suprascrie conținutul fișierului.
Folderul destinație trebuie să existe.

După import sau export, câmpul și mesajul afișează calea completă folosită.
De exemplu, `Data/produse_noi.csv` se află în
`bin/Debug/net10.0/Data/produse_noi.csv`, iar `produse_noi.csv` direct în
`bin/Debug/net10.0`. Pentru alt folder, introduceți calea absolută completă,
inclusiv numele fișierului. Importul citește un fișier existent. Exportul creează
fișierul dacă lipsește sau îl suprascrie dacă există, fără să creeze foldere.
Butonul stabilește formatul datelor, indiferent de extensia introdusă în cale.

Lista începe goală. Importul reușit înlocuiește lista curentă. Un import invalid
păstrează toate produsele existente. Modificările se salvează numai prin export.

Formatul CSV este UTF-8, cu acest antet și cinci câmpuri pe fiecare rând:

```csv
Id,Denumire,Categorie,Pret,Cantitate
1,Tastatură,Periferice,450,12
2,Mouse,Periferice,250.50,20
3,Monitor,Ecrane,3200,5
```

Formatul TXT este UTF-8, fără antet, cu câmpurile separate prin punct și virgulă:

```text
1;Tastatură;Periferice;450;12
2;Mouse;Periferice;250.50;20
3;Monitor;Ecrane;3200;5
```

Fișierul XML are rădăcina `Products` și câte un element `Product` pentru
fiecare produs. Fișierul JSON conține un tablou de obiecte. Ambele formate
folosesc câmpurile `Id`, `Name`, `Category`, `Price` și `Quantity`.

ID-ul trebuie să fie pozitiv și unic, denumirea și categoria sunt obligatorii,
prețul trebuie să fie pozitiv, iar cantitatea trebuie să fie un întreg nenegativ.
Formularul, CSV și TXT folosesc setările numerice ale sistemului. XML și JSON
folosesc punctul ca separator zecimal.

Ca în varianta simplificată din enunț, denumirea și categoria nu pot conține
virgule, ghilimele sau linii noi. Aplicația respinge aceste caractere.
La exportul TXT, denumirea și categoria nu pot conține nici punct și virgulă,
deoarece acesta separă câmpurile. Aplicația verifică lista înainte de a scrie.
Un fișier fără conținut este respins la import. Un fișier CSV care conține numai
antetul reprezintă o listă goală și poate fi importat. Exportul unei liste goale
în TXT produce un fișier gol.

`Models/Product.cs` conține modelul și validarea. `ProductCsv.cs` citește și scrie
fișierele CSV. `ProductTxt.cs`, `ProductXml.cs` și `ProductJson.cs` se ocupă de celelalte formate.
`MainWindow.axaml` definește interfața, iar `MainWindow.axaml.cs`
gestionează butoanele și colecția `ObservableCollection<Product>`.
Produsele se creează prin constructorul `Product`, care citește și validează valorile.
`Data/produse_invalide.csv` și `Data/produse_invalide.txt` sunt exemple de import
respins, cu preț negativ pe linia 3 în CSV și pe linia 2 în TXT.

Fereastra tratează erorile de acces la fișiere și afișează mesaje în română.
Erorile din rândurile CSV și TXT indică linia. Importul XML și JSON respinge
structura incorectă, câmpurile lipsă, valorile invalide și ID-urile duplicate.

## Testare locală

Testele folosesc Avalonia.Headless și acționează butoanele ferestrei reale,
verificând lista, mesajele și fișierele. Fișierele temporare sunt șterse la final.
Proiectul de teste este o aplicație console, fără un framework de teste separat.

```sh
dotnet run --project "Anul 3/programareaVizuala/Lectia 9/Tests/ProductManagement.Tests.csproj"
```

Rezultate obținute local pe Linux la 20 noiembrie 2026.

Compilarea aplicației și a testelor a reușit fără avertismente sau erori.
Fereastra desktop a fost pornită local, iar afișarea produselor importate
și încadrarea controalelor la dimensiunea minimă au fost verificate vizual.

| Scenariu | Rezultat |
| --- | --- |
| Adăugare validă și afișare în DataGrid | Promovat |
| ID duplicat | Promovat |
| 16 cazuri cu valori invalide în formular | Promovat |
| Import CSV valid și înlocuirea listei | Promovat |
| Export și reimport CSV | Promovat |
| 10 cazuri CSV invalide, fără pierderea listei existente | Promovat |
| Eroarea CSV include linia și cauza inițială | Promovat |
| Import TXT valid și înlocuirea listei | Promovat |
| Export și reimport TXT, fără antet, cu punct și virgulă | Promovat |
| 9 cazuri TXT invalide, fără pierderea listei existente | Promovat |
| Eroarea TXT include linia și cauza inițială | Promovat |
| Export TXT invalid, cu ID duplicat sau separator în text, fără modificarea fișierului | Promovat |
| Import și export pe căi personalizate CSV/TXT, cu afișarea locației complete | Promovat |
| Import, export și reimport XML și JSON cu toate câmpurile păstrate | Promovat |
| Import XML și JSON cu structură sau date invalide, fără modificarea listei | Promovat |
| Export XML și JSON cu date invalide sau ID duplicat, fără modificarea fișierului | Promovat |
| Fișier inexistent | Promovat |
| Folder inexistent la import și export | Promovat |
| Cale goală la import și export | Promovat |
| Permisiuni refuzate la import și export | Promovat |
| Export invalid sau cu ID duplicat, fără modificarea fișierului | Promovat |
| Ștergere cu și fără selecție | Promovat |
| Export și import pentru o listă goală în CSV, XML și JSON | Promovat |

## Întrebări de reflecție

- TXT conține text liber. CSV organizează datele în rânduri și coloane delimitate.
- Validarea după citire respinge fișierele cu date incomplete, valori greșite sau
  ID-uri duplicate, înainte de a modifica lista.
- Citirea unui fișier inexistent produce `FileNotFoundException`. Aplicația
  o tratează și afișează „Fișierul nu a fost găsit.”
- Verificarea înainte de afișare sau salvare împiedică introducerea datelor
  incorecte în tabel și în fișiere.

## Concluzie

Aplicația citește și scrie aceeași listă de produse în CSV, TXT, XML și JSON.
Validarea împiedică adăugarea datelor greșite și a ID-urilor duplicate.
Testele au confirmat că datele se păstrează la export și reimport, iar o
eroare de import lasă lista curentă intactă.
