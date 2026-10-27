# Lecția 8: Graficul funcției

Aplicație Avalonia cu .NET 10 pentru desenarea funcțiilor de gradul I și II.
Interfața și mesajele sunt în română. Exemplul din PDF este adaptat pentru Avalonia,
cu un singur grafic afișat la un moment dat.
Interfața folosește tema Simple, fontul Arial și controale obișnuite,
cu coeficienții și butoanele alăturate. Rezultatele sunt grupate sub grafic.

Din rădăcina repository-ului:

```sh
dotnet run --project "Anul 3/programareaVizuala/Lectia 8/Lectia8.csproj"
```

Selectați **Gradul I: ax + b** sau **Gradul II: ax² + bx + c**.
Introduceți coeficienții și apăsați **Desenează** sau Enter. La schimbarea
tipului funcției, aplicația redesenează graficul folosind câmpurile vizibile.
Pentru gradul I, câmpul `c` este ascuns și ignorat.

Coeficienții pot avea valori între −1 000 000 și 1 000 000. Citirea și afișarea
numerelor folosesc setările sistemului, prin `double.TryParse` și `ToString`.
**Șterge** golește desenul și rezultatele, păstrând coeficienții și axele.

- În modul gradul I, `a` este panta, iar `b` este termenul liber.
- În modul gradul II, `a ≠ 0` produce o parabolă, cu discriminant, soluții reale
  și coordonatele vârfului. Dacă `a = 0`, graficul este o dreaptă sau o constantă.
- Pentru o constantă nenulă, ecuația nu are soluții. Pentru funcția nulă,
  orice număr real este soluție.
- La date invalide, graficul și rezultatele sunt șterse și apare un mesaj.

Fiecare pătrățel reprezintă 1 unitate pe ambele axe.
Graficul afișează `x` între `-14` și `14`, respectiv `y` între `-7` și `7`.
Numerele se afișează cu până la patru zecimale; valorile foarte mici sau mari
folosesc notație științifică.
La calculul discriminantului se ignoră diferențele foarte mici de rotunjire.

Exemple de încercat:

| Mod | a | b | c | Rezultat |
| --- | --- | --- | --- | --- |
| Gradul II | 1 | -2 | -3 | Parabolă cu rădăcinile −1 și 3, vârful V(1; −4) |
| Gradul II | -1 | 0 | 4 | Parabolă deschisă în jos, rădăcinile −2 și 2 |
| Gradul I | 2 | -4 | | Dreaptă cu rădăcina 2 |
| Gradul II | 0 | 2 | -4 | Aceeași dreaptă, cu a = 0 |
| Gradul II | 1 | 2 | 1 | Parabolă cu soluția dublă −1 |
| Gradul II | 1 | 0 | 2 | Parabolă fără rădăcini reale |

Interfața este în `MainWindow.axaml`, iar calculele și desenarea sunt în
`MainWindow.axaml.cs`. Un singur `Canvas` de 900 x 480 conține grila, axele,
etichetele și curba. Originea matematică este în punctul (450, 240).
`DrawAxes` golește canvasul și adaugă liniile și etichetele.
`DrawCurve` calculează câte un punct pentru fiecare pixel orizontal și le unește
printr-un `Polyline`, cu desenarea limitată la zona grilei prin `Clip`.
La ștergere sau la date invalide, `DrawAxes` reface grila și axele, fără curbă.
Un `Viewbox` adaptează desenul la fereastră, cu aceeași scară pe ambele axe.
`ShowResults` aplică formulele pentru ecuațiile de gradul I și II.
Coeficienții sunt variabile locale în `Draw` și sunt transmiși ca parametri
către `ShowResults` și `DrawCurve`.

Cele două animații sunt declarate în AXAML: apariția curbei în 0,25 secunde
și tranziția opacității butoanelor în 0,12 secunde.
