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

**Početni Git commit hash (baseline):** `3a02805` ili nakon proširenja ``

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
| P1 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | tab „Izvrsioci usluga“, KategorijaId=[1], Lokacija=[1], KljucneRijeci="bojler", MinBudzet=100, MaxBudzet=300, FleksibilanBudzet=true, MinOcjena=1, MaxOcjena=5 |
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
| P17 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-21-22-23-24-25-27-30-31-32-33-34-35-36-37-38 | neizvodljiv: 17 DA znači da su min i max uneseni, pa 19 NE (min nema vrijednost) nije moguć |
| P18 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-24-25-27-30-31-32-33-34-35-36-37-38 | neizvodljiv: poslije 17 DA, 22 NE (max nema vrijednost) nije moguć |
| P19 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-24-25-27-30-31-32-33-34-35-36-37-38 | neizvodljiv: 18 i 21 provjeravaju isti FleksibilanBudzet, pa ne mogu dati različit ishod |
| P20 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-25-26-27-30-31-32-33-34-35-36-37-38 | neizvodljiv: 25 DA traži da max nema vrijednost, a 17 DA traži da je ima |
| P21 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-27-28-30-31-32-33-34-35-36-37-38 | neizvodljiv: 24 NE traži da min nema vrijednost, a 17 DA traži da je ima |
| P22 | 1-3-4-5-6-7-8-9-10-11-12-13-14-15-10-16-17-18-19-20-21-22-23-24-27-30-31-32-33-34-35-36-37-38 | neizvodljiv: 24 NE (min nema vrijednost) i 27 NE (min ima vrijednost) su kontradiktorni |

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost od 22 prelazi granicu od 20 tako da spada u visoku kompleksnost, što znači da je za pokrivenost baznih putanja potrebno 22 nezavisne putanje, od kojih je 6 neizvodljivo zbog međusobno zavisnih uslova, pa testabilnost metode nije dobra. Indeks održavanja od 48 u Visual Studiju je u zelenoj zoni (20–100), ali preračunat na skalu iz predavanja (48×171/100 = 82,08) pada u kategoriju srednje održivog koda. Metoda radi previše stvari odjednom (filtriranje, petlju ključnih riječi, toleranciju budžeta, sortiranje), pa je dobar kandidat za izdvajanje dijelova u zasebne metode, čime bi se smanjili CC i broj putanja koje treba testirati.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `[unijeti hash]`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `[Da/Ne]` | `[npr. /]` |  
| **Branch (Decision) coverage** | `[Da/Ne]` | `[npr. /]` |  |
| **Condition coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **MCDC coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Loop coverage** | `[Da/Ne]` | `[npr. Nema petlji]` | |
| **Data flow coverage** | `[Da/Ne]` | `[npr. Nema složenih uslova ili primijenjeno]` | |
| **Path coverage** | `[Da/Ne]` | `[npr. Beskonačan broj puteva zbog petlje]` |  |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NazivTesta_1` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 4 -> 8]` |
| **TC-02** | `NazivTesta_2` | `[ulaz]` | `[izlaz]` | `[npr. 1 -> 2 -> 3 -> 5 -> 8]` |
| **TC-03** | `[...]` | `[...]` | `[...]` | `[...]` |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  `(slika)`

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `[npr. BenchmarkDotNet / Stopwatch (navesti broj iteracija)]`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `[hash]` | Početno stanje metode | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **1. [Naziv tehnike 1]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **2. [Naziv tehnike 2]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |
| **3. [Naziv tehnike 3]** | `[hash]` | `[šta je urađeno]` | `[vrijeme]` | `[memorija]` | `[broj]` | `[broj]` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `[unijeti hash]`
 **Kratka analiza (maksimalno 4 rečenice):** `[Prokomentarisati utjecaj tuninga na brzinu/memoriju i objasniti zašto je došlo do promjene McCabe metrike i Indeksa održavanja.]`

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `[unijeti hash]`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `[npr. Extract Method]` | `[npr. Stavka 4 - Preduga metoda]` | `[Izdvojen blok za validaciju u zasebnu metodu]` |
| **2.** | `[npr. Replace Magic Number]` | `[npr. Stavka 12 - Magični brojevi]` | `[Uvedene konstante za koeficijente]` |
| **3.** | `[...]` | `[...]` | `[...]` |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `[broj]` | `[broj]` | `[npr. -4]` |
| **Broj linija koda (LOC)** | `[broj]` | `[broj]` | `[npr. -12]` |
| **Indeks održavanja (MI)** | `[broj]` | `[broj]` | `[npr. +15]` |

 **Screenshot finalnog stanja Code Metrics alata:**
  `(slika)`

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** `[Kako je refaktoring utjecao na čitljivost i metrike?]`
