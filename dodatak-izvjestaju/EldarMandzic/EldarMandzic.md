# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** [Eldar Mandžić]
* **Broj indeksa:** [19569]
* **Tim / Grupa:** [Grupa 2 - Tim 4]
* **Analizirana metoda:** `AdministratorStrategy.NapraviUslugeSpec()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `3a02805`(prvobitno), a nakon proširenja `4ddddc5`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `17` | `17` | `Identično` |
| **Broj linija koda (LOC)** | - | `27/73` | - |
| **Indeks održavanja (MI)** | - | `45` | - |
| **Dubina nasljeđivanja / Coupling** | - | `27` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  ![CFG](Kontrolni_graf.png)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics](Prosireno_stanje_code_metrics.png)
* **Raspisane putanje u kontrolom grafu:** 

Graf ima E=42 grane i N=27 čvorova iz čega slijedi da je V(G)=42-27+2=17 .

| Put | Čvorovi | Ulaz koji ga izaziva |
| :--- | :--- | :--- |
| P1 | 1-3-5-7-Z | samo `AktivniTab = "Oglasi za popravke"`, ostali filteri prazni |
| P2 | 1-2-27 | `AktivniTab = "Oglasi za posao"` |
| P3 | 1-3-4-5-7-Z | `KategorijaId = [1]` |
| P4 | 1-3-5-6-7-Z | `Lokacija = [1]` |
| P5 | 1-3-5-7-8-9-Z | `KljucneRijeci = "   "` (nije prazan string, ali Split daje 0 riječi) |
| P6 | 1-3-5-7-8-9-10-9-Z | `KljucneRijeci = "a"` (prekratka riječ) |
| P7 | 1-3-5-7-8-9-10-11-12-9-Z | `KljucneRijeci = "slavina"` |
| P8 | 1-3-5-7-8-9-10-11-12-9-10-11-9-Z | `KljucneRijeci = "slavina Slavina"` (duplikat) |
| P9 | 1-3-5-7-8-(9-10-11-12)×5-13-15-18-19-21-24-26-27 | `KljucneRijeci = "slavina cijev bojler kupatilo plocice"` (break na 5. riječi) |
| P10 | 1-3-5-7-13-15-16-17-18-21-22-24-26-27 | `MinBudzet = 100` |
| P11 | 1-3-5-7-13-15-18-19-20-21-24-26-27 | `MaxBudzet = 500` |
| P12 | 1-3-5-7-13-15-16-18-21-22-23-24-26-27 | `MinBudzet = 100, MaxBudzet = 500` |
| P13 | 1-3-5-7-13-14-15-16-18-21-22-23-24-26-27 | `MinBudzet = 500, MaxBudzet = 100` (zamjena) |
| P14 | 1-3-5-7-13-15-18-19-21-24-25-26-27 | `SortiranjeUsluge = null` |
| N1 | 1-3-5-7-13-15-16-17-18-19-20-21-24-26-27 | **neizvodljiv**: 15 DA znači da min postoji, a 18 DA traži da min ne postoji |
| N2 | 1-3-5-7-13-15-18-19-20-21-22-23-24-26-27 | **neizvodljiv**: 15 NE znači da min ne postoji, a 21 DA traži da postoji |
| N3 | 1-3-5-7-13-15-16-17-18-21-22-23-24-26-27 | **neizvodljiv**: 16 DA znači da max ne postoji, a 22 DA traži da postoji |



### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** V(G) = 17 je u zoni alarma, pa je metoda kandidat za podjelu, a za pokrivenost baznih puteva treba 17 testova, od kojih su 3 puta neizvodljiva zbog koreliranih uslova budžeta. MI u VS-u je pao s 51 na 45 (raspon 20–100), što je na originalnoj skali oko 77, tj. umjereno održivo. Pad dolazi najviše od broja linija (54 → 73) i Halstead volumena, dok povećanje V(G) za 5 po formuli spušta MI za samo oko 0,7. McCabe ne razlikuje petlju od if-a i ne mjeri ugniježđenost, pa ne vidi da je petlja s `continue` i `break` teža za razumijevanje od tri sekvencijalna if-a s istim doprinosom CC-u.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `d486ae7`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / |`NapraviUslugeSpec_DrugiTab_VracaNull`<br>`NapraviUslugeSpec_FilterKategorije_VracaSamoOglaseIzKategorije`<br>`NapraviUslugeSpec_FilterLokacije_VracaSamoOglaseSaLokacije`<br>`NapraviUslugeSpec_PrekratkaRijec_PreskaceSe`<br>`NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu`<br>`NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad`<br>`NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod`<br>`NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene`<br>`NapraviUslugeSpec_SortiranjeNull_KoristiPodrazumijevanoSortiranje` |
| **Branch (Decision) coverage** | Da | / | `NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase`<br>`NapraviUslugeSpec_DrugiTab_VracaNull`<br>`NapraviUslugeSpec_FilterKategorije_VracaSamoOglaseIzKategorije`<br>`NapraviUslugeSpec_FilterLokacije_VracaSamoOglaseSaLokacije`<br>`NapraviUslugeSpec_KljucneRijeciSamoRazmaci_PetljaSeNeIzvrsava`<br>`NapraviUslugeSpec_PrekratkaRijec_PreskaceSe`<br>`NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju`<br>`NapraviUslugeSpec_DuplikatRijeci_PreskaceSe`<br>`NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu`<br>`NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad`<br>`NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod`<br>`NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu`<br>`NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene`<br>`NapraviUslugeSpec_SortiranjeNull_KoristiPodrazumijevanoSortiranje` |
| **Condition coverage** | Da | Primijenjeno na 4 složena uslova; svaki prost uslov je bar jednom TRUE i FALSE | `NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase`<br>`NapraviUslugeSpec_PrekratkaRijec_PreskaceSe`<br>`NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju`<br>`NapraviUslugeSpec_DuplikatRijeci_PreskaceSe`<br>`NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad`<br>`NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod`<br>`NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu`<br>`NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene` |
| **MCDC coverage** | Da | Za svaki uslov par testova u kojem samo on mijenja ishod (N+1 = 3 testa po uslovu); kod `&&`/`\|\|` drugi uslov se ne računa kad je ishod već poznat | `NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase`<br>`NapraviUslugeSpec_PrekratkaRijec_PreskaceSe`<br>`NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju`<br>`NapraviUslugeSpec_DuplikatRijeci_PreskaceSe`<br>`NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad`<br>`NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod`<br>`NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu` |
| **Loop coverage** | Da | Granica petlje je n = 5 iskorištenih riječi (`MaxBrojRijeci`) | `NapraviUslugeSpec_KljucneRijeciSamoRazmaci_PetljaSeNeIzvrsava`<br>`NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju`<br>`NapraviUslugeSpec_DuplikatRijeci_PreskaceSe`<br>`NapraviUslugeSpec_TriRijeci_SveMorajuBitiUOglasu`<br>`NapraviUslugeSpec_CetiriRijeci_PetljaZavrsavaBezBreaka`<br>`NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu`<br>`NapraviUslugeSpec_SestRijeci_SestaRijecSeIgnorise`<br>`NapraviUslugeSpec_ViseOdPetProlazaSaPreskocenimRijecima_NemaPrekida` |
| **Data flow coverage** | Da |DU parovi za `spec`, `minBudzet`/`maxBudzet`, `brojRijeci`, `iskoristene` i `sortiranje` | `NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase`<br>`NapraviUslugeSpec_FilterKategorije_VracaSamoOglaseIzKategorije`<br>`NapraviUslugeSpec_FilterLokacije_VracaSamoOglaseSaLokacije`<br>`NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju`<br>`NapraviUslugeSpec_DuplikatRijeci_PreskaceSe`<br>`NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu`<br>`NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad`<br>`NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod`<br>`NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu`<br>`NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene`<br>`NapraviUslugeSpec_SortiranjeNull_KoristiPodrazumijevanoSortiranje` |
| **Path coverage** | Da |  Primijenjen *basis path coverage*: V(G) = 17 linearno nezavisnih puteva, od kojih su 3 neizvodljiva (N1–N3, korelirani uslovi budžeta), pa je testirano 14 puteva. Puni path coverage nije izvodljiv jer petlja nema gornju granicu broja prolaza (preskočene riječi se ne broje). |`NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase`<br>`NapraviUslugeSpec_DrugiTab_VracaNull`<br>`NapraviUslugeSpec_FilterKategorije_VracaSamoOglaseIzKategorije`<br>`NapraviUslugeSpec_FilterLokacije_VracaSamoOglaseSaLokacije`<br>`NapraviUslugeSpec_KljucneRijeciSamoRazmaci_PetljaSeNeIzvrsava`<br>`NapraviUslugeSpec_PrekratkaRijec_PreskaceSe`<br>`NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju`<br>`NapraviUslugeSpec_DuplikatRijeci_PreskaceSe`<br>`NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu`<br>`NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad`<br>`NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod`<br>`NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu`<br>`NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene`<br>`NapraviUslugeSpec_SortiranjeNull_KoristiPodrazumijevanoSortiranje` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

Svi ulazi imaju `AktivniTab = "Oglasi za popravke"`, osim TC-02. Izlaz je skup ID-eva oglasa.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `NapraviUslugeSpec_BezFiltera_VracaSveAktivneOglase` | bez filtera | {1, 2, 3, 5, 6} (oglas 4 je neaktivan) | P1: 1-3-5-7-13-15-18-19-21-24-26-27 |
| **TC-02** | `NapraviUslugeSpec_DrugiTab_VracaNull` | `AktivniTab = "Oglasi za posao"` | `null` | P2: 1-2-27 |
| **TC-03** | `NapraviUslugeSpec_FilterKategorije_VracaSamoOglaseIzKategorije` | `KategorijaId = [3]` | {3} | P3: 1-3-4-5-7-… |
| **TC-04** | `NapraviUslugeSpec_FilterLokacije_VracaSamoOglaseSaLokacije` | `Lokacija = [3]` | {5} | P4: 1-3-5-6-7-… |
| **TC-05** | `NapraviUslugeSpec_KljucneRijeciSamoRazmaci_PetljaSeNeIzvrsava` | `KljucneRijeci = "   "` | {1, 2, 3, 5, 6} | P5: …7-8-9-13… |
| **TC-06** | `NapraviUslugeSpec_PrekratkaRijec_PreskaceSe` | `KljucneRijeci = "a"` | {1, 2, 3, 5, 6} | P6: …8-9-10-9-13… |
| **TC-07** | `NapraviUslugeSpec_JednaKljucnaRijec_VracaOglaseSaRijecju` | `KljucneRijeci = "slavina"` | {1, 6} | P7: …8-9-10-11-12-9-13… |
| **TC-08** | `NapraviUslugeSpec_DuplikatRijeci_PreskaceSe` | `KljucneRijeci = "slavina Slavina"` | {1, 6} | P8: …9-10-11-12-9-10-11-9-13… |
| **TC-09** | `NapraviUslugeSpec_PetRijeci_PetljaSePrekidaNaMaksimumu` | `"slavina cijev bojler kupatilo plocice"` | {6} | P9: …8-(9-10-11-12)×5-13… (break) |
| **TC-10** | `NapraviUslugeSpec_SamoMinBudzet_VracaOglaseSaMaxBudzetomIznad` | `MinBudzet = 250` | {2, 3, 5, 6} | P10: …13-15-16-17-18-21-22-24… |
| **TC-11** | `NapraviUslugeSpec_SamoMaxBudzet_VracaOglaseSaMinBudzetomIspod` | `MaxBudzet = 150` | {1} | P11: …13-15-18-19-20-21-24… |
| **TC-12** | `NapraviUslugeSpec_ObjeGraniceBudzeta_VracaOglaseUOpsegu` | `MinBudzet = 250, MaxBudzet = 500` | {2, 3} | P12: …13-15-16-18-21-22-23-24… |
| **TC-13** | `NapraviUslugeSpec_MinVeciOdMax_GraniceSeZamijene` | `MinBudzet = 500, MaxBudzet = 250` | {2, 3} (granice zamijenjene) | P13: …13-14-15-16-18-21-22-23-24… |
| **TC-14** | `NapraviUslugeSpec_SortiranjeNull_KoristiPodrazumijevanoSortiranje` | `SortiranjeUsluge = null` | isti redoslijed kao uz `MinBudzet_Desc` | P14: …21-24-25-26-27 |
| **TC-15** | `NapraviUslugeSpec_TriRijeci_SveMorajuBitiUOglasu` | `"slavina cijev kupatilo"` | {6} | petlja, m = 3 prolaza |
| **TC-16** | `NapraviUslugeSpec_CetiriRijeci_PetljaZavrsavaBezBreaka` | `"slavina cijev bojler kupatilo"` | {6} | petlja, n−1 = 4 prolaza, izlaz 9 → 13 |
| **TC-17** | `NapraviUslugeSpec_SestRijeci_SestaRijecSeIgnorise` | `"slavina cijev bojler kupatilo plocice krecenje"` | {6} (šesta riječ ignorisana) | petlja, n+1, izlaz 12 → 13 |
| **TC-18** | `NapraviUslugeSpec_ViseOdPetProlazaSaPreskocenimRijecima_NemaPrekida` | `"a b c d e f slavina"` | {1, 6} | petlja, 7 prolaza, 1 iskorištena riječ |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

 ![Test Explorer](White_box_pokretanje.png)
 
 ![Code Coverage](White_box_Code_coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `BenchmarkDotNet`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `d486ae7` | Početno stanje metode | 0,812 µs | 2,25 KB | 17 | 45 |
| **1. Prekid provjere čim je rezultat poznat (logički iskazi)** | `3f7678d` | Tri nezavisna if-a za budžet (do 6 provjera `HasValue`) zamijenjena su ugniježđenim `if / else`, koji odluči nakon najviše 2 provjere. | 0,819 µs | 2,25 KB | 14 | 45 |
| **2. Lazy evaluacija + tuning stringova** | `8560e74` | Umjesto `Split`, koji odmah pravi niz i string za svaku riječ, riječi se čitaju jedna po jedna (`IndexOf`), a `Substring` se pravi tek za riječ dovoljne dužine. | 0,718 µs | 2,00 KB | 15 | 43 |
| **3. Sentinel vrijednost (petlje)** | `f10ed2a` | `HashSet` za duplikate zamijenjen je nizom od 5 mjesta, a tražena riječ se upiše kao sentinel, pa petlja pretrage ima jedan test umjesto dva. | 0,607 µs | 1,70 KB | 16 | 41 |


U tabeli su rezultati za **dugu** pretragu (11 riječi s prekratkim riječima i duplikatom), jer ona prolazi kroz sve dijelove metode.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `f10ed2a`
  Nakon sve tri tehnike metoda je brža: na dugoj pretrazi trajanje je palo s 0,812 µs na 0,607 µs, a alocirana memorija s 2,25 KB na 1,70 KB. Najviše je pomogla zamjena `HashSet`-a nizom sa sentinelom (V3), jer više nema alokacije i računanja hash-a, a izbacivanje `Split`-a (V2) pomaže samo kad u pretrazi ima riječi koje se preskaču; prekid provjere budžeta (V1) nije donio vidljivu razliku, jer se uštedi tek par provjera `HasValue`. McCabe metrika je u V1 pala sa 17 na 14, jer su tri nezavisna if-a s `&&` zamijenjena jednim `if / else`, a u V2 i V3 porasla je na 15 i 16, jer nova petlja i provjere dodaju odluke. Indeks održavanja je pao sa 45 na 41, jer su V2 i V3 duže (73 → 96 linija), što pokazuje da tuning ubrzava kod, ali ga čini težim za čitanje.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `0f27861`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace a magic number with a named constant | Magični brojevi (Data Level) | String `"Oglasi za popravke"` zamijenjen je konstantom `TabOglasiZaPopravke`. |
| **2.** | Move a complex boolean expression into a well-named boolean function | Složen logički izraz (Statement Level) | Pretraga duplikata sa sentinelom (petlja i poređenje `j == brojRijeci`) izdvojena je u funkciju `VecIskoristena(iskoristene, brojRijeci, rijec)`. |
| **3.** | Extract a routine | Rutina je preduga (Routine Level) | Petlja po ključnim riječima izdvojena je u privatnu metodu `DodajFilterKljucnihRijeci`, a zamjena granica i filter budžeta u privatnu metodu `DodajFilterBudzeta`, pa glavna metoda samo redom dodaje filtere. |
 

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 16 | 6 | −10 |
| **Broj linija koda (LOC)** | 96 | 31 | −65 |
| **Indeks održavanja (MI)** |  41 | 59 | +18 |

 **Screenshot finalnog stanja Code Metrics alata:**
  
   ![Code Metrics nakon refaktoringa](Code_metrics_refaktoring.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Refaktoring je glavnu metodu skratio s 96 na 31 liniju i spustio V(G) sa 16 na 6, pa je MI porastao sa 41 na 59, a metoda se sada čita kao niz koraka: tab, kategorija, lokacija, ključne riječi, budžet, sortiranje. Ukupna kompleksnost se nije smanjila nego preraspodijelila: zbir V(G) glavne i tri pomoćne metode je 19 (6 + 6 + 5 + 2), za 3 više nego prije, jer svaka nova metoda donosi +1, ali je svaka pojedinačna metoda ispod granice 10 i lakša za razumijevanje. Ponašanje je ostalo isto (svih 90 testova prolazi nad svih 5 verzija), a logika iz code tuninga (sentinel i čitanje riječi bez `Split`) je zadržana, samo premještena u pomoćne metode.
 
