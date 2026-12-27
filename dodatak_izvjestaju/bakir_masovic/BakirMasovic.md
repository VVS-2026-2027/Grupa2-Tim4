# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Bakir Mašović
* **Broj indeksa:** 19927
* **Tim / Grupa:** Grupa 2 - Tim 4
* **Analizirana metoda:** `OglasUslugeController.Detalji(int id)`

---

## 0. Proširenje metode

Metoda nije proširivana jer već ima grananja, petlje i računanje.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `3a02805`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Code Metrics (Visual Studio) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| Ciklomatska kompleksnost V(G) | 14 | 43 | alat broji i `?.`, `??` i izraze u lambdama |
| Broj linija koda (source/executable) | - | 85/24 | - |
| Indeks održavanja (MI) | - | 39 | - |
| Class coupling | - | 30 | - |

### 1.2. Kontrolni graf i Code Metrics

```mermaid
flowchart TD
    N1["1: Dohvati oglas"]
    N2{"2: Oglas je null"}
    N3["3: return NotFound"]
    N4["4: Inicijalizuj podatke"]
    N5{"5: Ponude nisu null"}
    N6{"6: Sljedeća ponuda"}
    N7["7: Mapiraj ponudu"]
    N8["8: Pripremi ID kategorija"]
    N9{"9: Ima kategorija"}
    N10["10: Dohvati prosjek"]
    N11["11: Prosjek = null"]
    N12{"12: Sljedeća ponuda s cijenom"}
    N13{"13: Prosjek ima vrijednost"}
    N14["14: Izračunaj razliku"]
    N15["15: Pripremi model"]
    N16{"16: Korisnik je vlasnik"}
    N17["17: Izračunaj drugi dio izraza"]
    N18{"18: Prvi dio disjunkcije"}
    N19{"19: Drugi dio disjunkcije"}
    N20["20: Izračunaj završni dio izraza"]
    N21["21: Popuni preostala polja"]
    N22{"22: JeVlasnik"}
    N23{"23: Status je isporučeno"}
    N24{"24: ID nije null"}
    N25["25: Pronađi izvršenu ponudu"]
    N26{"26: Ponuda je pronađena"}
    N27["27: Dohvati stanje recenzije"]
    N28["28: return View"]
    N29["29: Izlaz"]
    N1 --> N2
    N2 -->|da| N3
    N2 -->|ne| N4
    N3 --> N29
    N4 --> N5
    N5 -->|da| N6
    N5 -->|ne| N8
    N6 -->|da| N7
    N6 -->|ne| N8
    N7 --> N6
    N8 --> N9
    N9 -->|da| N10
    N9 -->|ne| N11
    N10 --> N12
    N11 --> N12
    N12 -->|da| N13
    N12 -->|ne| N15
    N13 -->|da| N14
    N13 -->|ne| N12
    N14 --> N12
    N15 --> N16
    N16 -->|da| N18
    N16 -->|ne| N17
    N17 --> N18
    N18 -->|da| N20
    N18 -->|ne| N19
    N19 -->|da| N20
    N19 -->|ne| N21
    N20 --> N21
    N21 --> N22
    N22 -->|da| N23
    N22 -->|ne| N28
    N23 -->|da| N24
    N23 -->|ne| N28
    N24 -->|da| N25
    N24 -->|ne| N28
    N25 --> N26
    N26 -->|da| N27
    N26 -->|ne| N28
    N27 --> N28
    N28 --> N29
```

![Code Metrics](metrike_v4.png)

E = 41, N = 29, pa je V(G) = 41 − 29 + 2 = 14; predikatnih čvorova je 13 (13 + 1 = 14), a regija 14.

| Put | Čvorovi |
|---|---|
| B1 | 1–2–3–29 |
| B2 | 1–2–4–5–8–9–10–12–15–16–18–20–21–22–28–29 |
| B3 | 1–2–4–5–6–8–9–10–12–15–16–18–20–21–22–28–29 |
| B4 | 1–2–4–5–6–7–6–8–9–10–12–15–16–18–20–21–22–28–29 |
| B5 | 1–2–4–5–8–9–11–12–15–16–18–20–21–22–28–29 |
| B6 | 1–2–4–5–8–9–10–12–13–12–15–16–18–20–21–22–28–29 |
| B7 | 1–2–4–5–8–9–10–12–13–14–12–15–16–18–20–21–22–28–29 |
| B8 | 1–2–4–5–8–9–10–12–15–16–17–18–20–21–22–28–29 |
| B9 | 1–2–4–5–8–9–10–12–15–16–18–19–21–22–28–29 |
| B10 | 1–2–4–5–8–9–10–12–15–16–18–19–20–21–22–28–29 |
| B11 | 1–2–4–5–8–9–10–12–15–16–18–20–21–22–23–28–29 |
| B12 | 1–2–4–5–8–9–10–12–15–16–18–20–21–22–23–24–28–29 |
| B13 | 1–2–4–5–8–9–10–12–15–16–18–20–21–22–23–24–25–26–28–29 |
| B14 | 1–2–4–5–8–9–10–12–15–16–18–20–21–22–23–24–25–26–27–28–29 |

### 1.3. Diskusija kvaliteta koda

Ručni V(G) = 14 prelazi preporučenih 10, a alat daje 43, pa je metoda teška za testiranje. MI 39 je u zelenoj zoni Visual Studio skale, a preračunat (39×171/100 ≈ 66,7) spada u umjereno održavanje. Metoda radi previše stvari (mapiranje, prosjek, prava korisnika, recenzija), pa ju je dobro podijeliti.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** ad1d553

### 2.1. Primijenjene tehnike

| Tehnika testiranja | Primjenjiva? | Obrazloženje | Testovi (prefiks `Detalji_`) |
| :--- | :---: | :--- | :--- |
| Statement coverage | Da | / | NemaOglasa, BrojPonuda, ZavrsenPosao |
| Branch (Decision) coverage | Da | / | PonudeIKategorijeNull, BrojPonuda, BezProsjekaIliCijene, Vlasnistvo, Uloga, ZavrsenPosao |
| Condition coverage | Da | / | BezProsjekaIliCijene, Vlasnistvo, Uloga, PostojecaPonuda, ZavrsenPosao |
| MC/DC coverage | Da | / | Vlasnistvo, Uloga, ZavrsenPosao |
| Loop coverage | Da | / | BrojPonuda (0, 1, 2, 5, 1000) |
| Data flow coverage | Da | / | BrojPonuda, BezProsjekaIliCijene, ZavrsenPosao |
| Path coverage | Da | / | svi navedeni testovi |

MC/DC parovi: `vlasnik || admin`: (T,–), (F,T), (F,F). `(Majstor || Firma) && nijeVlasnik`: četiri reda iz TC-06. `JeVlasnik && Isporuceno && id != null`: (T,T,T), (F,–,–), (T,F,–), (T,T,F) iz TC-08.

### 2.2. Testni slučajevi

| ID | Naziv testa (prefiks `Detalji_`) | Ulaz | Očekivano | Čvorovi |
| :--- | :--- | :--- | :--- | :--- |
| TC-01 | `NemaOglasa_VracaNotFound` | oglas ne postoji | NotFound | 1-2-3-29 |
| TC-02 | `PonudeIKategorijeNull_VracaPrazneListe` | Ponude i Kategorije null | prazna lista, prosjek null | 5 NE, 9 NE |
| TC-03 | `BrojPonuda_SveSuMapiraneSaRazlikom` | 0, 1, 2, 5, 1000 ponuda; cijena 120, prosjek 100 | razlika 20 | petlje 6 i 12 |
| TC-04 | `BezProsjekaIliCijene_RazlikaJeNull` | nema prosjeka ili cijene | razlika null | 13 NE / filter cijene |
| TC-05 | `Vlasnistvo_PostavljaJeVlasnik` | vlasnik; admin; drugi klijent | true, true, false | 16 |
| TC-06 | `Uloga_PostavljaMozeApplicirati` | Majstor; Firma; Klijent; vlasnik-majstor | true, true, false, false | 18, 19, 20 |
| TC-07 | `PostojecaPonuda_PostavljaVecApplicirao` | korisnik m1; drugi korisnik | true, false | 21 |
| TC-08 | `ZavrsenPosao_PostavljaVecOcijenjen` | 7 kombinacija vlasništva, statusa, ID-a i recenzije | vidi DataRow | 22–27 |

### 2.3. Dokaz izvršavanja i pokrivenosti

Izvršeno je 125 testova (V0–V4): 125 prošlo, 0 palo. Zavisnosti su zamijenjene ručno pisanim stubovima.

![Prolaznost testova](testovi.png)
![Pokrivenost koda testovima](pokrivenost.png)

Sve linije metoda Detalji–Detalji4 i pomoćnih metoda su izvršene (100% pokrivenost iskaza). Pokrivenost grana je 76,38% za V0–V3 i 81,81% za V4. Eksplicitne odluke (if, foreach, ?:, &&, ||) pokrivene su testovima, a djelimično pokrivene grane potiču od operatora ?. i ?? (null varijante podataka koje testovi ne provjeravaju).

---

## 3. Code Tuning

**Alat korišten za mjerenje:** Stopwatch i `GC.GetAllocatedBytesForCurrentThread` (Release, .NET 8.0.21, 12 logičkih procesora, prosjek 5 mjerenja)

### 3.1. Tehnike i rezultati (10 ponuda)

| Faza / Tehnika | Commit | Opis izmjene | Vrijeme (ns) | Memorija (B) | V(G) | MI |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| 0. Baseline | 3a02805 | original | 1466 | 3096 | 43 | 39 |
| 1. Unswitching | ad1d553 | provjera prosjeka izvučena ispred petlje | 1254 | 3096 | 43 | 39 |
| 2. Jamming | ad1d553 | dvije petlje spojene u jednu | 1093 | 3024 | 43 | 39 |
| 3. Eliminacija podizraza | ad1d553 | ponovljeni pristupi u lokalnim varijablama | 1104 | 3024 | 43 | 38 |

Za 1000 ponuda (ns): V0 56839, V1 61137, V2 56262, V3 55301.

### 3.2. Diskusija (performanse i kvalitet koda)

**Git commit hash sa implementiranim promjenama:** ad1d553

Na malom ulazu V2 i V3 su oko 25% brži od originala, a jamming je smanjio i alokaciju za 72 B. Na velikom ulazu V1 je bio sporiji, a ostale razlike su male, pa dobitak treba uzeti s rezervom. V(G) je ostao 43, a MI je u V3 pao za 1 zbog dodatnih linija.

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** ad1d553

### 4.1. Koraci po checklisti

| # | Tehnika | Smell | Opis promjene |
| :---: | :--- | :--- | :--- |
| 1 | Extract a routine | Rutina je preduga | `MapirajPonude`, `MapirajPonudu`, `DajProsjekKategorija`, `DajNaziveKategorija`, `JeVecOcijenjen` |
| 2 | Move a complex boolean expression into a well-named boolean function | Složen uslov | `JeVlasnikIliAdmin`, `SmijeSeApplicirati` |
| 3 | Substitute a simple algorithm for a complex algorithm | Nepotrebno grananje | `p.Cijena - prosjek` umjesto petlje s uslovom |
| 4 | Hide routines not intended to be used outside the class | Javni interfejs | pomoćne metode su `private` |

### 4.2. Poređenje metrika

| Metrika | Poslije tuninga (V3) | Poslije refaktoringa (V4) | Promjena |
| :--- | :---: | :---: | :---: |
| V(G) | 43 | 13 | −30 |
| Linije koda (source/executable) | 87/27 | 39/10 | −48/−17 |
| MI | 38 | 55 | +17 |
| Class coupling | 30 | 23 | −7 |

![Finalno stanje Code Metricsa](metrike_v4.png)

### 4.3. Zaključak o refaktoringu

Izdvajanjem metoda V(G) glavne metode pao je s 43 na 13, a MI porastao s 38 na 55. Zbir kompleksnosti na nivou klase raste jer svaka nova metoda dodaje svoju jedinicu. V4 je na malom ulazu nešto sporiji od V3 (1191 prema 1104 ns, 160 B više).
