# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Ahmed Delić
* **Broj indeksa:** 19945
* **Tim / Grupa:** Grupa 2, Tim 4
* **Analizirana metoda:** `AdministratorStrategy.NapraviRadnoMjestoSpec()`

---

## 0. Proširenje metode

Metoda od filtera pretrage pravi specifikaciju (uslov) za oglase za posao. Originalna metoda je imala V(G) = 16, dakle više od 7, ali nije imala nijednu petlju niti obradu ulaza, pa je proširena:

1. **Dvije petlje** izbacuju nevalidne (≤ 0) i duple ID-eve iz `KategorijaId` i `Lokacija`. Ako nijedan ID nije validan, taj filter se ne dodaje.
2. **Zamjena granica plate** kad je `MinBudzet > MaxBudzet`. Ranije je takva pretraga uvijek vraćala prazan rezultat.

V(G) je porasla sa 16 na 23 (dvije petlje, dva `if` sa `&&`, jedan `if`), a MI je pao sa 47 na 42. Isto proširenje je uneseno i u `FirmaStrategy` i `MajstorStrategy`, jer je metoda u sve tri klase bila ista, pa pretraga ostaje jednaka za sve uloge.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `66e1e98`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 23 | 23 | Identično, jer su `&&` i `??` na grafu nacrtani kao zasebni čvorovi odluke |
| **Broj linija koda (LOC)** | - | 98 (izvršnih 31) | - |
| **Indeks održavanja (MI)** | - | 42 | - |
| **Dubina nasljeđivanja / Coupling** | - | 1 / 24 | Dubina se odnosi na klasu, coupling na metodu |

Ručni proračun (E = grane, N = čvorovi, P = povezane komponente, π = predikatni čvorovi, R = regije):

* V(G) = E − N + 2P = 64 − 43 + 2 = **23**
* V(G) = π + 1 = 22 + 1 = **23**
* V(G) = R = 22 zatvorene + 1 vanjska = **23**

### 1.2. Kontrolni graf i IDE Code Metrics

Brojevi čvorova odgovaraju komentarima `// čvor N` u kodu metode.

* **Rukom nacrtan kontrolni graf (CFG):**

  ![Kontrolni graf](slike/cfg.jpg)
* **Screenshot IDE Code Metrics alata:**

  ![Code Metrics, V0](slike/code-metrics-v0.png)
* **Raspisane putanje u kontrolnom grafu:** V(G) = 23 daje 23 nezavisna puta. Izvodljivo ih je 19, i svaki ima svoj test s istim brojem:

```text
TC-01: 1 → 2 → 43
TC-02: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-03: 1 → 3 → 4 → 5 → 6 → 7 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 18 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-04: 1 → 3 → 4 → 5 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-05: 1 → 3 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 18 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-06: 1 → 3 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 18 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-07: 1 → 3 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 13 → 14 → 16 → 17 → 19 → 20 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-08: 1 → 3 → 4 → 8 → 9 → 10 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-09: 1 → 3 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 10 → 11 → 9 → 13 → 14 → 16 → 17 → 19 → 20 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-10: 1 → 3 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 10 → 11 → 12 → 9 → 13 → 14 → 16 → 17 → 19 → 20 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-11: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 22 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-12: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 25 → 26 → 28 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-13: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-14: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 30 → 31 → 34 → 35 → 37 → 40 → 42 → 43
TC-15: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 33 → 34 → 37 → 38 → 40 → 42 → 43
TC-16: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 36 → 37 → 40 → 42 → 43
TC-17: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 34 → 37 → 38 → 39 → 40 → 42 → 43
TC-18: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 15 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 34 → 37 → 38 → 39 → 40 → 42 → 43
TC-19: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 41 → 42 → 43
```

Preostala 4 nezavisna puta su neizvodljiva, jer se uslovi u metodi ponavljaju ili isključuju:

```text
N1: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 25 → 26 → 27 → 28 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43   (27 se izvršava samo ako je GodineIskustva null, a tada je 25 = F)
N2: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 33 → 34 → 35 → 37 → 40 → 42 → 43   (31 = T i 34 = T, a uslovi su suprotni)
N3: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 38 → 40 → 42 → 43   (31 = F i 37 = T, a uslov je isti)
N4: 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 38 → 39 → 40 → 42 → 43   (31 = F i 37 = T, a uslov je isti)
```

### 1.3. Diskusija kvaliteta koda
**Kratka analiza (maksimalno 3 rečenice):** V(G) = 23 je iznad granice 20 (velika kompleksnost), pa metoda traži najmanje 23 bazna puta, od kojih su 4 neizvodljiva zbog ponovljenih provjera granica plate i iskustva. MI = 42 je „zelen” u Visual Studiju (20–100), ali na skali iz predavanja iznosi oko 72, što je tek umjerena održivost. MI najviše obaraju dužina metode i Halstead volumen, a ne V(G), dok visok coupling (24) dolazi od velikog broja klasa specifikacija.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `e2ebdfb`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

Testovi su u fajlu `PopravkaBa.Tests/Unit/Strategies/NapraviRadnoMjestoSpecWhiteBoxTests.cs`. Svi nazivi počinju s `NapraviRadnoMjestoSpec_`; puni nazivi su u tabeli 2.2.

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | Čvor 27 (`?? 0`) je neizvodljiv | TC-01, TC-15, TC-16, TC-19, TC-20 |
| **Branch (Decision) coverage** | Da | Sve grane osim 26 → 27 → 28 (neizvodljivo) | TC-01 do TC-19 |
| **Condition coverage** | Da | / | Petlje: TC-03, TC-04, TC-05, TC-07, TC-08, TC-09; plata: TC-02, TC-15, TC-16, TC-17 |
| **MCDC coverage** | Da | `id > 0 && !Contains`: (T,T), (F,-), (T,F); uslovi plate: ista četiri testa za sva tri `if`-a | Kategorije: TC-03, TC-04, TC-05; lokacije: TC-07, TC-08, TC-09; plata: TC-02, TC-15, TC-16, TC-17 |
| **Loop coverage** | Da | Lista nema gornju granicu, pa n−1, n, n+1 mijenja test s 10 000 prolaza | 0: TC-02; 1: TC-03, TC-07; 2: TC-05, TC-06, TC-09, TC-10; m: TC-23; veliki n: TC-24 |
| **Data flow coverage** | Da | / | `spec`: TC-02, TC-20; `minPlata`/`maxPlata`: TC-17 (def. 13 → upotreba 39), TC-18 (def. 15 → upotreba 39); `kategorije`: TC-05 (def. 7 → upotreba 6) |
| **Path coverage** | Da (bazni putevi) | Svi putevi nisu mogući jer petlje daju neograničen broj puteva | TC-01 do TC-19 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NapraviRadnoMjestoSpec_DrugiTab_VracaNull` | `AktivniTab = "Izvrsioci usluga"` | `null` | 1 → 2 → 43 |
| **TC-02** | `NapraviRadnoMjestoSpec_BezFiltera_PropustaSamoAktivneOglase` | samo `AktivniTab` | prolazi svaki aktivan oglas, neaktivan ne | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-03** | `NapraviRadnoMjestoSpec_JednaKategorija_FiltriraPoKategoriji` | `KategorijaId = [2]` | lista `[2]`, prolazi samo kategorija 2 | 1 → 3 → 4 → 5 → 6 → 7 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 18 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-04** | `NapraviRadnoMjestoSpec_NevalidnaKategorija_NeFiltriraPoKategoriji` | `KategorijaId = [0]`; `[-1]` | filter kategorije nije dodan | 1 → 3 → 4 → 5 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-05** | `NapraviRadnoMjestoSpec_DuplaKategorija_OstajeJednom` | `KategorijaId = [2, 2]` | lista `[2]` | 1 → 3 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 18 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-06** | `NapraviRadnoMjestoSpec_DvijeRazliciteKategorije_ObjeOstaju` | `KategorijaId = [2, 1]` | lista `[2, 1]` | 1 → 3 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 18 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-07** | `NapraviRadnoMjestoSpec_JednaLokacija_FiltriraPoLokaciji` | `Lokacija = [5]` | lista `[5]`, prolazi samo mjesto 5 | 1 → 3 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 13 → 14 → 16 → 17 → 19 → 20 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-08** | `NapraviRadnoMjestoSpec_NevalidnaLokacija_NeFiltriraPoLokaciji` | `Lokacija = [0]`; `[-1]` | filter lokacije nije dodan | 1 → 3 → 4 → 8 → 9 → 10 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-09** | `NapraviRadnoMjestoSpec_DuplaLokacija_OstajeJednom` | `Lokacija = [5, 5]` | lista `[5]` | 1 → 3 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 10 → 11 → 9 → 13 → 14 → 16 → 17 → 19 → 20 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-10** | `NapraviRadnoMjestoSpec_DvijeRazliciteLokacije_ObjeOstaju` | `Lokacija = [5, 6]` | lista `[5, 6]` | 1 → 3 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 10 → 11 → 12 → 9 → 13 → 14 → 16 → 17 → 19 → 20 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-11** | `NapraviRadnoMjestoSpec_KljucnaRijec_TraziUNaslovuIOpisu` | `"ELEKTRIČAR"`; `"gradilištu"`; `"vozač"` | prolazi; prolazi; ne prolazi | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 22 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-12** | `NapraviRadnoMjestoSpec_GodineIskustva_FiltriraPoIskustvu` | `GodineIskustva = 3`; `0` | prolazi iskustvo ≥ 3; ≥ 0 | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 25 → 26 → 28 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-13** | `NapraviRadnoMjestoSpec_NegativnoIskustvo_NeFiltriraPoIskustvu` | `GodineIskustva = -1` | filter iskustva nije dodan | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-14** | `NapraviRadnoMjestoSpec_TipZaposlenja_PropustaSamoTajTip` | `TipZaposlenja = Praksa` | prolazi samo `Praksa` | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 30 → 31 → 34 → 35 → 37 → 40 → 42 → 43 |
| **TC-15** | `NapraviRadnoMjestoSpec_SamoMinPlata_PoredisaMaxPrihodom` | `MinBudzet = 1000` | MaxPrihod 1000 prolazi, 999 ne | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 33 → 34 → 37 → 38 → 40 → 42 → 43 |
| **TC-16** | `NapraviRadnoMjestoSpec_SamoMaxPlata_PoredisaMinPrihodom` | `MaxBudzet = 1000` | MinPrihod 1000 prolazi, 1001 ne | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 36 → 37 → 40 → 42 → 43 |
| **TC-17** | `NapraviRadnoMjestoSpec_ObjeGranicePlate_PropustaPreklapanje` | `Min = 1200, Max = 2000` | 1000–1500 prolazi; 3000–4000 i 500–1100 ne | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 34 → 37 → 38 → 39 → 40 → 42 → 43 |
| **TC-18** | `NapraviRadnoMjestoSpec_MinVeciOdMax_ZamijeniGranice` | `Min = 2000, Max = 1200` | isto kao TC-17 | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 15 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 32 → 34 → 37 → 38 → 39 → 40 → 42 → 43 |
| **TC-19** | `NapraviRadnoMjestoSpec_SortiranjeNull_SortiraPoMinPrihoduSilazno` | `SortiranjeRadnoMjesto = null` | `MinPrihod` silazno | 1 → 3 → 4 → 8 → 9 → 13 → 14 → 16 → 17 → 19 → 21 → 23 → 24 → 25 → 29 → 31 → 34 → 35 → 37 → 40 → 41 → 42 → 43 |
| **TC-20** | `NapraviRadnoMjestoSpec_SviFilteri_SvakiFilterUticeNaRezultat` | svi filteri zadani, Min > Max | prolazi samo oglas koji zadovoljava sve; 7 redova krši po jedan filter | 1 → 3 → 4 → 5 → 6 → 7 → 4 → 8 → 9 → 10 → 11 → 12 → 9 → 13 → 14 → 15 → 16 → 17 → 18 → 19 → 20 → 21 → 22 → 23 → 25 → 26 → 28 → 29 → 30 → 31 → 32 → 34 → 37 → 38 → 39 → 40 → 42 → 43 |
| **TC-21** | `NapraviRadnoMjestoSpec_ZadanoSortiranje_KoristiIspravnoPoljeISmjer` | sve 4 vrijednosti sortiranja | odgovarajuće polje i smjer | put TC-02 (čvor 40 = F) |
| **TC-22** | `NapraviRadnoMjestoSpec_NepoznatoSortiranje_VracaSpecBezSortiranja` | `SortiranjeRadnoMjesto = 99` | specifikacija bez sortiranja | put TC-02; u V3 grana „nema u tabeli” |
| **TC-23** | `NapraviRadnoMjestoSpec_MijesaniIdevi_OstajuValidniIJedinstveni` | `[3, 0, 1, 3, -4, 2, 1]` za obje liste | liste `[3, 1, 2]` | petlje 4–7 i 9–12, 7 prolaza |
| **TC-24** | `NapraviRadnoMjestoSpec_DesetHiljadaIdeva_OstajePetstoRazlicitih` | 10 000 ID-eva, 500 različitih | liste od 500 ID-eva | petlje 4–7 i 9–12, 10 000 prolaza |

### 2.3. Dokaz izvršavanja i pokrivenosti
**Screenshot Test Runner-a i Code Coverage alata:**

![Test Explorer](slike/testovi.png)

![Code Coverage](slike/coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` i `GC.GetAllocatedBytesForCurrentThread()` u projektu `PopravkaBa.Benchmarks`, Release, 5 ponavljanja nakon zagrijavanja. Mali ulaz: 3 kategorije i 2 lokacije, 200 000 poziva; veliki ulaz: po 1000 ID-eva, 5 000 poziva.

**Okruženje:** Intel Xeon 2.30 GHz (2 logička procesora), Ubuntu 24.04, .NET 8.0.29

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

Vrijeme i memorija su prosjek po pozivu, u obliku mali ulaz / veliki ulaz.

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$) | Alocirana memorija (B) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `66e1e98` | Početno stanje metode | 2,42 / 30,22 | 2728 / 11192 | 23 | 42 |
| **1. Korištenje keširanja** | `06a958c` | Izrazi `o => o.MinPrihod`, `o => o.MaxPrihod` i `o => o.MinIskustvo` prave se jednom, u statičkim poljima | 1,12 / 30,85 | 1416 / 9880 | 23 | 43 |
| **2. Korištenje suplementarnog indeksa** | `fa02e15` | Provjera duplikata ide preko `HashSet` umjesto `List.Contains` | 1,22 / 15,18 | 1752 / 35784 | 23 | 43 |
| **3. Korištenje lookup tabele** | `9874e17 ` | `switch` za sortiranje zamijenjen je tabelom gotovih izraza | 0,40 / 13,44 | 1048 / 35080 | 24 | 42 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
**Git commit hash sa implementiranim promjenama:** `9874e17 `

**Kratka analiza (maksimalno 4 rečenice):** Ukupno je V3 brža od V0 za oko 84% na malom i 56% na velikom ulazu, a najviše su donijeli keširanje i lookup tabela, jer se skupa stabla izraza (expression trees) više ne prave pri svakom pozivu. `HashSet` prepolovi vrijeme tek na velikim listama (O(n) umjesto O(n²)), ali tamo utrostruči memoriju, dok na malom ulazu samo dodaje alokacije bez jasnog ubrzanja. V(G) je u V3 porasla s 23 na 24 jer je `TryGetValue` dodao jedan `if`. MI se gotovo nije promijenio (42–43), jer su dužina metode i Halstead volumen ostali skoro isti.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `9732284`

### 4.1. Pregled refaktoring koraka po checklisti

Polazna tačka je `NapraviRadnoMjestoSpec3`, a rezultat je `NapraviRadnoMjestoSpec4`. Nakon svakog koraka pokrenuti su isti testovi.

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace Magic Literal | Data Level: Replace a magic number with a named constant | Naziv taba i podrazumijevano sortiranje postaju `TabOglasiZaPosao` i `PodrazumijevanoSortiranje` (V(G) 24, MI 42) |
| **2.** | Extract Method | Routine Level: Extract a routine (smell: Code is duplicated) | Dvije iste petlje postaju jedna metoda `IzdvojiValidneIdeve` (V(G) 24 → 18, MI 42 → 46) |
| **3.** | Extract Method, rani return | Routine Level: Extract a routine; Statement Level: Return as soon as you know the answer | Tri uslova plate i zamjena granica idu u `DodajUslovPlate` (V(G) 18 → 11, MI 46 → 50) |
| **4.** | Extract Method | Routine Level: Extract a routine (smell: A routine is too long); Class Interface: Hide routines | Ostali filteri i sortiranje idu u `private` metode `DodajUslov...` i `DodajSortiranje` (V(G) 11 → 3, MI 50 → 61) |
| **5.** | Extract Superclass | Class Implementation: Combine similar code into a superclass (smell: Code is duplicated) | Metoda prelazi u `PretragaStrategyBase`, a `FirmaStrategy` i `MajstorStrategy` je pozivaju umjesto svojih kopija (V(G) 3, MI 61) |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 24 | 3 | -21 |
| **Broj linija koda (LOC)** | 103 | 16 | -87 |
| **Indeks održavanja (MI)** | 42 | 61 | +19 |

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics, V4](slike/code-metrics-v4.png)

### 4.3. Zaključak o refaktoringu
**Kratka analiza (maksimalno 3 rečenice):** Glavna metoda se sada čita kao spisak filtera, a svaka pomoćna metoda ima V(G) najviše 5 i MI najmanje 71. Kompleksnost nije nestala nego je raspoređena (metrika je aditivna, pa bazna klasa ima ukupno 25), ali su kopije u `FirmaStrategy` i `MajstorStrategy` uklonjene i V(G) svake od tih klasa je pala s 55 na 33. Dobitak iz tuninga je zadržan (V4: 0,40 / 13,34 µs, memorija ista kao u V3), a broj neizvodljivih baznih puteva pao je s 4 na 1.
