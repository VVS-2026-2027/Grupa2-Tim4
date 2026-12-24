# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** [Tarik Redžić]
* **Broj indeksa:** [20072]
* **Tim / Grupa:** [Grupa 2 - Tim 4]
* **Analizirana metoda:** `AdministratorStrategy.NapraviIzvrsilacUslugeSpec()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Metoda je proširena prije početka rada iz razloga što nije imala dovoljno stvari koje se dešavaju unutar nje i pored dovoljno velike ciklomatske kompleksnosti, tako da je proširena unaprijeđenom pretragom ključnih riječi te mogućnošću dodavanja tolerancije cijenovnih vrijednosti prilikom pretrage.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `3a02805` ili nakon proširenja `7c5f671`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `22` | `26` | `Razlika zbog tretiranja operatora ??` |
| **Broj linija koda (LOC)** | - | `37/98` | - |
| **Indeks održavanja (MI)** | - | `39` | - |
| **Dubina nasljeđivanja / Coupling** | - | `-/25` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![CFG](graf_metode.png)
  **NAPOMENA** Ovo je ručno crtano u programu na linku https://abpaudel.com/fsm-designer/ zbog preglednosti, kako je u teci totalno nepregledno.
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](prosireno_stanje_code_metrics.png)
* **Raspisane putanje u kontrolnom grafu:**

Graf ima E = 58 grana i N = 38 čvorova, pa je V(G) = 58 − 38 + 2 = 22. Zbog petlje broj svih mogućih putanja nije ograničen (svaki dodatni prolaz kroz petlju daje novu putanju), pa je raspisan bazni skup od 22 nezavisne putanje.

| Put | Putanja | Ulaz (razlika u odnosu na P1) |
|-----|---------|-------------------------------|
| P1 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | AktivniTab "Izvrsioci usluga", KategorijaId=[1], Lokacija=[1], KljucneRijeci="bojler", MinBudzet=100, MaxBudzet=300, FleksibilanBudzet=true, MinOcjena=1, MaxOcjena=5 |
| P2 | 1-2-38 | AktivniTab="Oglasi za posao" |
| P3 | 1-3-4-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | KategorijaId=[] |
| P4 | 1-3-4-5-6-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | Lokacija=[] |
| P5 | 1-3-4-5-6-7-8-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | KljucneRijeci=null |
| P6 | 1-3-4-5-6-7-8-9-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | KljucneRijeci="   " (samo razmaci, nijedna riječ) |
| P7 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-11-12-13-14-15-10-11-12-13-14-15-10-11-12-13-14-15-10-11-12-13-14-15-10-11-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | KljucneRijeci sa 6 različitih riječi (šesta aktivira break) |
| P8 | 1-3-4-5-6-7-8-9-10-11-12-13-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | KljucneRijeci="a bojler" (kratka riječ, continue) |
| P9 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-11-12-13-14-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | KljucneRijeci="bojler bojler" (duplikat, continue) |
| P10 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-24-25-27-30-31-32-33-34-35-36-37-38 | MinBudzet=500, MaxBudzet=100 (obrnut raspon) |
| P11 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-21-24-25-27-30-31-32-33-34-35-36-37-38 | FleksibilanBudzet=false |
| P12 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-24-27-28-29-30-33-34-35-36-37-38 | MinBudzet=null, MaxBudzet=300 |
| P13 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-24-25-26-27-30-31-33-34-35-36-37-38 | MinBudzet=100, MaxBudzet=null |
| P14 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-24-27-28-30-33-34-35-36-37-38 | MinBudzet=null, MaxBudzet=null |
| P15 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-37-38 | MinOcjena=null |
| P16 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-37-38 | MinOcjena=2, MaxOcjena=null |
| P17 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | neizvodiv: 17 DA znači da su min i max uneseni, pa 19 NE (min nema vrijednost) nije moguć |
| P18 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-24-25-27-30-31-32-33-34-35-36-37-38 | neizvodiv: poslije 17 DA, 22 NE (max nema vrijednost) nije moguć |
| P19 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-24-25-27-30-31-32-33-34-35-36-37-38 | neizvodiv: 18 i 21 provjeravaju isti FleksibilanBudzet, pa ne mogu dati različit ishod |
| P20 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-26-27-30-31-32-33-34-35-36-37-38 | neizvodiv: 25 DA traži da max nema vrijednost, a 17 DA traži da je ima |
| P21 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-27-28-30-31-32-33-34-35-36-37-38 | neizvodiv: 24 NE traži da min nema vrijednost, a 17 DA traži da je ima |
| P22 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-27-30-31-32-33-34-35-36-37-38 | neizvodiv: 24 NE (min nema vrijednost) i 27 NE (min ima vrijednost) su kontradiktorni |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost od 22 prelazi granicu od 20 tako da spada u visoku kompleksnost, što znači da je za pokrivenost baznih putanja potrebno 22 nezavisne putanje, od kojih je 6 neizvodivo zbog međusobno zavisnih uslova, pa testabilnost metode nije dobra. Indeks održavanja od 48 u Visual Studiju je u zelenoj zoni (20–100), ali preračunat na skalu iz predavanja (48×171/100 = 82,08) pada u kategoriju srednje održivog koda. Metoda radi previše stvari odjednom (filtriranje, petlju ključnih riječi, toleranciju budžeta, sortiranje), pa je dobar kandidat za izdvajanje dijelova u zasebne metode, čime bi se smanjili CC i broj putanja koje treba testirati.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `ed6c7cf`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull<br>NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise<br>NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije |
| **Branch (Decision) coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull<br>NapraviIzvrsilacUslugeSpec_BezKategorija_PropustaSvakuKategoriju<br>NapraviIzvrsilacUslugeSpec_BezLokacija_PropustaSvakuLokaciju<br>NapraviIzvrsilacUslugeSpec_BezKljucnihRijeci_PropustaBiloKojiOpis<br>NapraviIzvrsilacUslugeSpec_SamoRazmaci_NePrimjenjujeFilterRijeci<br>NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise<br>NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_ObrnutRasponBudzeta_NePropustaNikoga<br>NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet<br>NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija |
| **Condition coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet<br>NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_BezBudzeta_PropustaSvakuCijenu<br>NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija<br>NapraviIzvrsilacUslugeSpec_SamoMinOcjena_FilterOcjeneSeIgnorise |
| **MCDC coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet<br>NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_BezBudzeta_PropustaSvakuCijenu<br>NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija<br>NapraviIzvrsilacUslugeSpec_SamoMinOcjena_FilterOcjeneSeIgnorise |
| **Loop coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SamoRazmaci_NePrimjenjujeFilterRijeci<br>NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci (dodati)<br>NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise |
| **Data flow coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise<br>NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet<br>NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoTab_PropustaSvakogIzvrsioca (dodati) |
| **Path coverage** | Da | / | NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta<br>NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull<br>NapraviIzvrsilacUslugeSpec_BezKategorija_PropustaSvakuKategoriju<br>NapraviIzvrsilacUslugeSpec_BezLokacija_PropustaSvakuLokaciju<br>NapraviIzvrsilacUslugeSpec_BezKljucnihRijeci_PropustaBiloKojiOpis<br>NapraviIzvrsilacUslugeSpec_SamoRazmaci_NePrimjenjujeFilterRijeci<br>NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise<br>NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace<br>NapraviIzvrsilacUslugeSpec_ObrnutRasponBudzeta_NePropustaNikoga<br>NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet<br>NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije<br>NapraviIzvrsilacUslugeSpec_BezBudzeta_PropustaSvakuCijenu<br>NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija<br>NapraviIzvrsilacUslugeSpec_SamoMinOcjena_FilterOcjeneSeIgnorise |

**Napomena o pokrivenosti:** Unutar uslova `if (minBudzet < maxBudzet)` obje vrijednosti budžeta uvijek postoje, pa provjere `minBudzet.HasValue` i `maxBudzet.HasValue` u uslovima tolerancije ne mogu biti false. Zbog toga dvije grane u grafu (19→21 i 22→24) i odgovarajući MC/DC parovi nisu izvodivi, pa pokrivenost grana u Code Coverage izvještaju nije 100%. Pokrivenost puteva nije potpuna jer petlja daje beskonačan broj putanja, pa je pokriveno 16 izvodivih baznih puteva od V(G) = 22 (P17–P22 su neizvodivi).

### 2.2. Dizajnirani testni slučajevi (Pregled)

Osnovni filter (TC-01): AktivniTab = "Izvrsioci usluga", KategorijaId = [1], Lokacija = [1], KljucneRijeci = "bojler", MinBudzet = 100, MaxBudzet = 300, FleksibilanBudzet = true, MinOcjena = 1, MaxOcjena = 5. Ostali testovi koriste isti filter i mijenjaju samo navedeno. Testni izvršilac ima kategoriju 1, mjesto 1, opis "Popravka bojlera", ime Amar Hodžić, cijenu 200 i ocjenu 4, osim gdje je navedeno drugačije.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NapraviIzvrsilacUslugeSpec_SviFilteriSaTolerancijom_PropustaUnutarProsirenogBudzeta` | osnovni filter | budžet se proširuje na 90–330: cijene 90 i 330 prolaze, a 89 i 331 ne prolaze | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-02** | `NapraviIzvrsilacUslugeSpec_DrugiTab_VracaNull` | AktivniTab = "Oglasi za posao" | metoda vraća null | 1 -> 2 -> 38 |
| **TC-03** | `NapraviIzvrsilacUslugeSpec_BezKategorija_PropustaSvakuKategoriju` | KategorijaId = [] | izvršilac s kategorijom 99 prolazi | 1 -> 3 -> 4 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-04** | `NapraviIzvrsilacUslugeSpec_BezLokacija_PropustaSvakuLokaciju` | Lokacija = [] | izvršilac s mjestom 99 prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-05** | `NapraviIzvrsilacUslugeSpec_BezKljucnihRijeci_PropustaBiloKojiOpis` | KljucneRijeci = null | izvršilac s opisom "Moleraj" prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-06** | `NapraviIzvrsilacUslugeSpec_SamoRazmaci_NePrimjenjujeFilterRijeci` | KljucneRijeci = "   " | petlja se ne izvrši, a izvršilac s opisom "Moleraj" prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-07** | `NapraviIzvrsilacUslugeSpec_SestRijeci_SestaSeIgnorise` | KljucneRijeci = "popravka bojlera amar hodžić majstor nepostojeca" | prvih 5 riječi se prihvata, šesta se ignoriše (break); izvršilac s opisom "Popravka bojlera, majstor" prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-08** | `NapraviIzvrsilacUslugeSpec_KratkaRijec_Preskace` | KljucneRijeci = "a bojler" | "a" se preskače (continue); izvršilac prolazi iako nema slovo "a" | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-09** | `NapraviIzvrsilacUslugeSpec_PonovljenaRijec_Preskace` | KljucneRijeci = "bojler bojler" | druga riječ se preskače (continue); izvršilac s "bojler" prolazi, s opisom "Moleraj" ne prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-10** | `NapraviIzvrsilacUslugeSpec_ObrnutRasponBudzeta_NePropustaNikoga` | MinBudzet = 500, MaxBudzet = 100 | nijedan izvršilac ne prolazi (cijene 100, 300 i 500) | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-11** | `NapraviIzvrsilacUslugeSpec_BezTolerancije_TacanBudzet` | FleksibilanBudzet = false | budžet ostaje 100–300: cijene 100 i 300 prolaze, 99 i 301 ne prolaze | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 21 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-12** | `NapraviIzvrsilacUslugeSpec_SamoMaxBudzet_GornjaGranicaBezTolerancije` | MinBudzet = null | samo gornja granica 300, bez tolerancije: 300 prolazi, 301 ne prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 24 -> 27 -> 28 -> 29 -> 30 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-13** | `NapraviIzvrsilacUslugeSpec_SamoMinBudzet_DonjaGranicaBezTolerancije` | MaxBudzet = null | samo donja granica 100, bez tolerancije: 100 prolazi, 99 ne prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 24 -> 25 -> 26 -> 27 -> 30 -> 31 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-14** | `NapraviIzvrsilacUslugeSpec_BezBudzeta_PropustaSvakuCijenu` | MinBudzet = null, MaxBudzet = null | nema filtera po cijeni; izvršilac s cijenom 5000 prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 24 -> 27 -> 28 -> 30 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-15** | `NapraviIzvrsilacUslugeSpec_BezMinOcjene_PropustaIzvrsiocaBezRecenzija` | MinOcjena = null | nema filtera po ocjeni; izvršilac s ocjenom 0 prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 37 -> 38 |
| **TC-16** | `NapraviIzvrsilacUslugeSpec_SamoMinOcjena_FilterOcjeneSeIgnorise` | MinOcjena = 2, MaxOcjena = null | filter po ocjeni se ne primjenjuje; izvršilac s ocjenom 1 prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 37 -> 38 |
| **TC-17** | `NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci` (DataRow 1) | KljucneRijeci = "popravka bojlera" | 2 prolaza; izvršilac s opisom "Popravka bojlera, majstor" prolazi, s opisom "Moleraj" i imenom Mirza ne prolazi | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-18** | `NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci` (DataRow 2) | KljucneRijeci = "popravka bojlera amar" | 3 prolaza; isto kao TC-17 | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-19** | `NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci` (DataRow 3) | KljucneRijeci = "popravka bojlera amar hodžić" | 4 prolaza (n−1); isto kao TC-17 | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-20** | `NapraviIzvrsilacUslugeSpec_BrojRijeciDoGranice_PrihvataSveRijeci` (DataRow 4) | KljucneRijeci = "popravka bojlera amar hodžić majstor" | 5 prolaza (n), petlja završi bez break; isto kao TC-17 | 1 -> 3 -> 4 -> 5 -> 6 -> 7 -> 8 -> 9 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 11 -> 12 -> 13 -> 14 -> 15 -> 10 -> 16 -> 17 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 25 -> 27 -> 30 -> 31 -> 32 -> 33 -> 34 -> 35 -> 36 -> 37 -> 38 |
| **TC-21** | `NapraviIzvrsilacUslugeSpec_SamoTab_PropustaSvakogIzvrsioca` | samo AktivniTab = "Izvrsioci usluga" (ostalo zadano) | nijedan filter se ne primjenjuje; izvršilac s kategorijom 99, mjestom 99, opisom "Moleraj", cijenom 5000 i ocjenom 0 prolazi | 1 -> 3 -> 4 -> 6 -> 8 -> 16 -> 17 -> 24 -> 27 -> 28 -> 30 -> 33 -> 34 -> 37 -> 38 |


### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![Prolaznost testova](pokretanje_white_box_testova.png)
  ![Pokrivenost koda testovima](code_coverage_white_box.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `BenchmarkDotNet`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `ed6c7cf` | Početno stanje metode | 2,606 μs | 2,97 KB | 26 | 39 |
| **1. Minimiziranje rada unutar petlje** | `60da7fd` | Umjesto da se ToLower() poziva u petlji za svaku iteraciju kroz riječi, to je izvršeno prije poziva Split().  | 2,373 μs | 2,97 KB` | 26 | 40 |
| **2. Korištenje keširanja** | `3a541b1` | Umjesto tipa List<string> korišten je HashSet<string> radi brže pretrage prethodne iskorištenosti trenutnog stringa. | 2,374 μs | 3,05 KB | 26 | 40 |
| **3. Integer umjesto floating point tipa** | `118d427` | Tolerancije budžeta se računaju korištenjem integera umjesto decimal, tako da se postupak ubrzava | 2,307 μs | 3,05 KB | 26 | 40 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `118d427`
 **Kratka analiza (maksimalno 4 rečenice):** Nakon sve tri tehnike metoda je brža, tako da je trajanje spalo s 2,606 μs na 2,307 μs. Najviše su pomogli prebacivanje ToLower() izvan petlje i računanje tolerancije cijelim brojevima umjesto decimal tipa, dok HashSet nije donio vidljivu razliku jer se obrađuje najviše 5 riječi, što je premalo da bi se pokazala značajnija razlika ovom optimizacijom. Potrošnja memorije ostala je praktično ista: 2,97 KB prema 3,05 KB. McCabe metrika ostala je 26 u svim verzijama jer nijedna izmjena nije dodala ni uklonila uslov u kodu, a indeks održavanja je porastao sa 39 na 40 jer je kod u petlji i u računanju tolerancije postao nešto kraći i jednostavniji.


## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `60bf3a3`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Consolidate fragments that are duplicated within different parts of a conditional | Ponovljen kod | Unutrašnji if uslovi prebačeni u vanjski if uz izbacivanje jednog od uslova koji je zapravo podrazumijevan |
| **2.** | Replace Magic Number | Magični brojevi | Uvedene konstante za koeficijente |
| **3.** | Extract a routine | Rutina je preduga | U metodi ima jako puno stvari, koje se rade tako da su radi bolje čitljivosti dijelovi izdvojeni u zasebne metode |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 26 | 7 | -19 |
| **Broj linija koda (LOC)** | 96/34 | 41/15 | -55/-19 |
| **Indeks održavanja (MI)** | 40 | 54 | +14 |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Finalno stanje Code Metricsa](finalni_code_metrics.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Po rezultatima alata Code Metrics vidimo značajnu razliku po pitanju praćenih metrika, tako da su se LOC i V(G) i više nego prepolovili, a indeks održavanja značajno porastao. Ovome je značajno pridonijela činjenica da je upotrijebljena tehnike refaktoringa izvajanja rutine, koja je dobar dio koda metode prebacila u zasebne privatne metode i delegirala posao sa praćene metode na nove, manje dijelove. Možemo zaključiti da je refaktoring bio i više nego uspješan na ovoj metodi.
