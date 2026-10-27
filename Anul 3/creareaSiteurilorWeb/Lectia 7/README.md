# Lecția 7 - Catalogul grupei P-2433

Pagină cu un card pentru fiecare dintre cei 35 de elevi ai grupei P-2433.
Fiecare card conține o fotografie sau un avatar, numele, o descriere fictivă și un link „Despre” stilizat ca buton.

Deschide [index.html](index.html) în browser. Pagina folosește numai HTML, un fișier CSS și imagini locale.
Nu necesită instalare sau conexiune la internet. Cardurile folosesc întreaga lățime disponibilă și se așază pe coloane
în funcție de lățimea ecranului. Pagina afișează numai titlul grupei și cardurile, cu descrieri de câte trei propoziții.
Aranjarea folosește Flexbox cu trecere automată pe rândul următor. Toate dimensiunile CSS sunt în `rem`, fără media queries.

Numele și ordinea elevilor provin din [CEITI, Elevi actuali](https://ceiti.md/elevi-actuali/),
verificate la 26 octombrie 2026. În [directorul CEITI](https://api.ceiti.md/candidati/curenti),
alege „Programarea și testarea produselor program”, apoi „P-2433”.

Descrierile sunt texte generice inventate pentru exercițiu și nu prezintă informații reale despre elevi.
Fotografiile disponibile pentru 12 elevi se află în `images/students/`. Fotografia HEIC a fost convertită în JPEG
pentru afișare în browser. Ceilalți 23 de elevi folosesc `images/avatar-neutral.svg`, un avatar în nuanțe de gri.
Avatarul rămâne neutru și nu se recolorează când se schimbă paleta paginii.

Linkurile „Despre” deschid profilurile Moodle ale elevilor într-o filă nouă. Cele 34 de adrese au fost preluate din
[tabelul grupei](https://docs.google.com/spreadsheets/d/1e5ITyR6T-6L-hO9sByc5gbfLyJBE8lN_qzOkIsJBh1o/edit).
Secrii Vasile nu apare în tabel; butonul său păstrează `href="#profil"` până la completarea adresei.
Pentru a adăuga o fotografie, schimbă atributul `src` al imaginii din cardul respectiv.

Autor: Maxim Pricop, CEITI, anul III.
