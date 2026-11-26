# Tura Barbershop

Studiul individual nr. 2, Programare vizuală C#. Maxim Pricop, P-2433.

Aplicația desktop pentru programările unei frizerii continuă proiectul din studiul nr. 1.
Programările, serviciile și frizerii se salvează într-un fișier SQLite prin
`Microsoft.Data.Sqlite`.

## Pornire

Cu .NET SDK 10, din acest dosar:

```bash
dotnet run --project BarberDesk.csproj
```

Prima pornire creează `TuraBarbershop/barbershop.sqlite` în dosarul local de date al
utilizatorului și adaugă trei programări fictive pentru ziua respectivă. Pornirile următoare
folosesc înregistrările salvate. Din **Baza de date → Verifică conexiunea** se pot verifica
tabelele și integritatea fișierului. Calea fișierului activ apare în bara de stare.

`Data/barbershop.sqlite` este un exemplu SQLite cu date fictive, pentru a inspecta
tabelele sau a porni aplicația cu o copie a fișierului. Variabila `BARBERDESK_DATABASE`
indică fișierul care va fi deschis. De exemplu, pe Linux sau macOS:

```bash
cp Data/barbershop.sqlite /tmp/barbershop-demo.sqlite
BARBERDESK_DATABASE=/tmp/barbershop-demo.sqlite dotnet run --project BarberDesk.csproj
```

Bifați **Toate datele** pentru a vedea programările demonstrative din zilele precedente.

## Utilizare

- Adăugați, editați sau ștergeți programări. O programare anulată rămâne în listă,
  cu intervalul disponibil pentru alt client. Programările consecutive sunt permise.
- Căutați după numele sau telefonul clientului și combinați căutarea cu filtrele de dată,
  frizer și stare. Lista este ordonată după dată și oră.
- În **Administrare**, modificați catalogul sau lista frizerilor. Tariful, durata și denumirea
  rezervate rămân în programările existente după modificarea sau ștergerea unui serviciu.
  La editarea unei programări se poate alege explicit un tarif din catalogul curent.
- Corectarea numelui unui frizer se vede și în programările lui. Un frizer cu programări
  este protejat la ștergere. Catalogul păstrează cel puțin un serviciu și un frizer.
- În **Programări → Raport pe frizeri**, consultați totalurile pe stări și valoarea serviciilor
  finalizate pentru filtrele curente. Valoarea reprezintă tarifele rezervate pentru vizitele
  finalizate. **Exportă lista în CSV** salvează detaliile listei filtrate, inclusiv observațiile.

## Cod

- `Data/Schema.sql` definește cele trei tabele, restricțiile, indicii și datele inițiale.
- `Data/ShopDatabase.cs` gestionează conexiunile și tranzacțiile.
- `Data/ShopData.cs` citește și modifică datele prin interogări parametrizate.
- `Views/` conține ferestrele Avalonia, inclusiv `ReportWindow` pentru raportul pe frizeri.
- `Raport.pdf` continuă raportul studiului nr. 1 cu implementarea și verificarea bazei de date.
