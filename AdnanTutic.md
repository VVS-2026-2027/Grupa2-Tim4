# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)
Ime i prezime studenta: Adnan Tutić
Broj indeksa: 19317
Tim / Grupa: Grupa 2 – Tim 4
Analizirana metoda: VerifikacijaFirmeService.ObradiZahtjevAsync(int verifikacioniId, bool odobri)
Dokazi: dodatak_izvjestaju/AdnanTutic/.

## 0. Proširenje metode
Izvorna metoda već je imala ciklomatsku kompleksnost 11, ali nije sadržavala petlju i algoritam preračunavanja, što su traženi elementi zadatka. Zato je prije optimizacije dodan niz dva obavezna dokumenta (Rjesenje, PoreznoUvjerenje), foreach petlja koja broji popunjene dokumente i izračun procenta kompletiranosti, uz zabranu odobravanja kada procenat nije 100%. Time je kompleksnost porasla na 15, a proširena verzija je sačuvana kao ObradiZahtjevAsync0 (V0); originalno stanje ima zaseban dokaz.

Dokaz originala: [01_Original_Metrics.xml](dodatak_izvjestaju/AdnanTutic/01_Original_Metrics.xml)
Dokaz proširenja: [02_Extended_Metrics.xml](dodatak_izvjestaju/AdnanTutic/02_Extended_Metrics.xml)
Commit proširenja: 11961aa.
## 1. McCabe metrika i kontrolni graf
Početni Git commit hash (baseline): 11961aa (proširena metoda V0; prije tuninga). Mjerenje performansi baselinea: 21dce91.

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| --- | --- | --- | --- |
| Ciklomatska kompleksnost (V(G)) | 15 | 15 | Poklapa se: 14 predikatnih odluka + 1. |
| Broj linija koda (LOC) | – | 73 | Source lines proširene metode; 28 izvršnih linija. |
| Indeks održavanja (MI) | – | 45 | Visual Studio skala 0–100. |
| Dubina nasljeđivanja / Coupling | – | 9 | Izmjeren class coupling, ne dubina nasljeđivanja. |
#### Ručni proračun McCabe metrike na tri načina
Na osnovu kontrolnog grafa proširene metode V0:

Broj čvorova (N): 29
Broj grana (E): 42
Broj predikatnih čvorova (P): 14
Broj regija (R): 15, uključujući vanjsku regiju.
1. Preko broja grana i čvorova:

V(G) = E - N + 2 = 42 - 29 + 2 = 15

2. Preko predikatnih čvorova:

V(G) = P + 1 = 14 + 1 = 15

Predikatni čvorovi su: 2, 4, 5, 7, 8, 10, 12, 13, 15, 19, 20, 22, 24 i 26.

3. Preko broja regija:

V(G) = R = 15

Sva tri načina daju rezultat 15, što se poklapa sa rezultatom Visual Studio Code Metrics alata.

### 1.2. Kontrolni graf i IDE Code Metrics
Kontrolni graf (CFG):

![Kontrolni graf proširene metode V0](dodatak_izvjestaju/AdnanTutic/23_Kontrolni_Graf.png)

IDE Code Metrics: Izvorno sačuvani rezultati su [01_Original_Metrics.xml](dodatak_izvjestaju/AdnanTutic/01_Original_Metrics.xml) i [02_Extended_Metrics.xml](dodatak_izvjestaju/AdnanTutic/02_Extended_Metrics.xml). Za početnu fazu prilažem XML izvoz metrika umjesto screenshota.

Raspisane putanje u kontrolnom grafu: oznake čvorova odluke D1–D14 odgovaraju redom: D1 zahtjev null, D2 status različit od NaCekanju, D3 odobravanje, D4 sljedeći dokument, D5 neprazan dokument, D6 procenat ispod 100%, D7 firma postoji, D8 odobravanje, D9 logotip za firmu, D10 odbijanje, D11–D14 prisustvo četiri datoteke za brisanje. T/F znače da/ne, a L(x,y) znači da petlja prolazi kroz oba dokumenta s ishodima D5 = x,y.

| Putanja | Odluke i grane na CFG-u | Scenarij |
| --- | --- | --- |
| P1 | D1=T → povratak null | Zahtjev ne postoji. |
| P2 | D1=F → D2=T → povratak null | Zahtjev već obrađen. |
| P3 | D1=F, D2=F, D3=T → L(F,F) → D6=T → null | Nijedan dokument. |
| P4 | Kao P3, ali L(T,F) | Samo rješenje. |
| P5 | Kao P3, ali L(F,T) | Samo porezno uvjerenje. |
| P6 | D1=F,D2=F,D3=T → L(T,T) → D6=F,D7=F,D10=F | Odobrenje, firma ne postoji. |
| P7 | Kao P6, ali D7=T,D8=T,D9=F | Odobrenje firme bez logotipa. |
| P8 | Kao P7, ali D9=T | Odobrenje firme s logotipom. |
| P9 | D1=F,D2=F,D3=F,D7=T,D8=F,D10=T,D11–D14=F | Odbijanje s firmom, bez datoteka. |
| P10 | Kao P9, ali D7=F | Odbijanje bez povezane firme. |
| P11–P14 | Kao P10, uz pojedinačni T na D11, D12, D13 odnosno D14 | Varijacije brisanja pojedinačnih datoteka. |
| P15 | Kao P10, D11=D12=D13=D14=T | Odbijanje sa sva četiri dokumenta. |
Ovaj pregled opisuje realizabilne vrste putanja i grane, ali ne predstavlja dokaz da je svih 15 putanja linearno nezavisno: D3, D8 i D10 zavise od istog ulaza, a petlja uvijek ima dvije iteracije kada se uđe u nju. Za P11–P14 naknadno su dodani pojedinačni testovi; njihovo uspješno izvršavanje potvrđeno je proširenim regresijskim testiranjem.. P15 je obuhvaćen ranijim regresijskim testovima.

Sve ostvarive kombinacije odluka: P1 i P2 završavaju prije obrade; pri odobrenju postoje tri kombinacije nepotpune dokumentacije i tri završne putanje s potpunom dokumentacijom (bez firme, firma bez logotipa, firma s logotipom). Pri odbijanju postoje dvije mogućnosti za prisustvo firme i 16 kombinacija prisustva četiri datoteke (D11–D14), odnosno 32 putanje. Ukupno je 40 ostvarivih putanja na ovom nivou CFG-a; nisu sve pojedinačno testirane.

### 1.3. Diskusija kvaliteta koda
Kompleksnost 15 ukazuje na veći broj odluka i otežano testiranje proširene metode. Indeks održavanja 45 i 73 izvorne linije opravdavaju izdvajanje poslovnih koraka u manje cjeline. Class coupling 9 pokazuje dodatne tipove sa kojima metoda sarađuje, pri čemu metrika sama po sebi ne dokazuje loš dizajn.

## 2. White-box testiranje
Git commit hash s implementiranim početnim testovima: 11961aa; završni raniji testovi: 437699f. Ranije regresijsko izvršavanje: 58/58 uspješnih. Naknadno je dodano 11 testnih slučajeva za V0; novo izvršavanje dokumentovano je sa 69/69 uspješnih testova.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metode u kodu |
| --- | --- | --- | --- |
| Statement coverage | Da | Pozitivne, negativne i rane povratne grane. | ObradiZahtjevAsync_Odobren_PrenosiPodatkeNaFirmu, ObradiZahtjevAsync_Odbijen_BriseSveDokumente |
| Branch (Decision) coverage | Da | Oba ishoda odluka; završna metoda ima 100% prijavljen Branch Coverage. | ObradiZahtjevAsync_NepostojeciZahtjev_VracaNull, ObradiZahtjevAsync_OdbijenBezDokumenata_NistaNeBrise |
| Condition coverage | Da | Oba prosta uslova početnog OR izraza i ishodi provjere dokumentacije. | SveVerzije_NepostojeciZahtjev_VracaNull, SveVerzije_ZahtjevVecObradjen_VracaNullINeSprema, SveVerzije_NepotpunaDokumentacija_VracaNull |
| MCDC coverage | Da – analizirano | Za složene uslove postoje masking parovi; nije zasebno mjeren MC/DC alatom. | ObradiZahtjevAsync_NepotpunaDokumentacija_VracaNull, ObradiZahtjevAsync_PotpunaDokumentacija_OdobravaZahtjev |
| Loop coverage | Da (V0) | Dva prolaza kroz niz od dva dokumenta ili preskakanje provjere pri odbijanju; 1 i >2 prolaza su neostvarivi. | SveVerzije_NepotpunaDokumentacija_VracaNull, SveVerzije_PotpunaDokumentacija_OdobravaZahtjev |
| Data flow coverage | Da – djelimično | Provjereni ključni def-use tokovi, ali nije dokazano potpuno all-uses pokrivanje. | ObradiZahtjevAsync_NepotpunaDokumentacija_VracaNull, ObradiZahtjevAsync_Odobren_PrenosiPodatkeNaFirmu |
| Path coverage | Da – bazni scenariji | CFG ima V(G)=15; potpunost nezavisne baze nije formalno dokazana. | SveVerzije_NepostojeciZahtjev_VracaNull, SveVerzije_Odbijen_BriseSveDokumente |
Multiple Condition Coverage (dodatno): za dvije obavezne datoteke u testovima su zastupljene kombinacije (prazno,prazno), (popunjeno,prazno), (prazno,popunjeno) i (popunjeno,popunjeno). Dvije nezavisne booleanske varijable daju četiri kombinacije ulaza, uz kratkospojnu evaluaciju u kasnijim verzijama.

MC/DC parovi: za A = zahtjev == null, B = status != NaCekanju i uslov A || B, nepostojeći/postojeći zahtjev na čekanju ilustruju uticaj A (masking, jer se B ne provjerava kad je A istinito), a već obrađen/postojeći zahtjev na čekanju uticaj B; za potpunost dokumenata (A,B) koristimo (F,T) naspram (T,T) i (T,F) naspram (T,T). Ova analiza se zasniva na ishodima i ulaznim stanjima, ne na posebnom MC/DC izvještaju.

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| --- | --- | --- | --- | --- |
| TC-01 | SveVerzije_NepostojeciZahtjev_VracaNull | ID=99, repo vraća null | null, bez spremanja | P1: D1=T |
| TC-02 | SveVerzije_ZahtjevVecObradjen_VracaNullINeSprema | Zahtjev obrađen, odobri=true | null, bez spremanja | P2: D1=F,D2=T |
| TC-03 | SveVerzije_NepotpunaDokumentacija_VracaNull | odobri=true, oba dokumenta prazna | null, status ostaje na čekanju | P3: D3=T,L(F,F),D6=T |
| TC-04 | SveVerzije_NepotpunaDokumentacija_VracaNull | Samo rjesenje.pdf | null, bez spremanja | P4: L(T,F),D6=T |
| TC-05 | SveVerzije_NepotpunaDokumentacija_VracaNull | Samo porezno.pdf | null, bez spremanja | P5: L(F,T),D6=T |
| TC-06 | SveVerzije_PotpunaDokumentacija_OdobravaZahtjev | Oba dokumenta i firma | Firma verificirana, zahtjev sačuvan | P7: L(T,T),D6=F,D7=T,D8=T,D9=F |
| TC-07 | V0_Odobrenje_FirmaILogotip | Oba dokumenta, firma null | Zahtjev vraćen i spremljen | P6: D7=F |
| TC-08 | V0_Odobrenje_FirmaILogotip | Odobrenje, bez novog logotipa | Postojeća slika ostaje | P7: D9=F |
| TC-09 | V0_Odbijanje_SelektivnoBrisanjeDokumenata | odobri=false, datoteke prazne | Bez poziva storage brisanja | P9/P10: D10=T,D11–D14=F |
| TC-10 | SveVerzije_Odbijen_BriseSveDokumente | odobri=false, sve datoteke | Četiri poziva storage brisanja | P15: D11–D14=T |
| TC-11 | V0_DokumentSamoRazmaci_VracaNull | Rješenje samo razmaci | null | D5=F, D6=T |
| TC-12 | V0_Odobrenje_FirmaILogotip | odobri=true, potpuna dokumentacija | Bez poziva brisanja | D10=F |
U tabeli je prikazan reprezentativan izbor testova, a puni skup testova nalazi se u src/Popravka.ba/PopravkaBa.Tests/Unit/Services/VerifikacijaFirmeServiceTests.cs. Testovi SveVerzije_... imaju MSTest [DataRow] za verzije V0–V4.

### 2.2.1. Veza testova V0 sa numerisanim čvorovima

U metodi ObradiZahtjevAsync0 komentari označavaju čvorove 1–29. Čvor 3 objedinjuje povrat null, a 29 je virtualni izlaz. Oznake D1–D14 odgovaraju čvorovima 2, 4, 5, 7, 8, 10, 12, 13, 15, 19, 20, 22, 24 i 26.

| Putanja | Test za V0 | Niz čvorova |
| --- | --- | --- |
| P1 | SveVerzije_NepostojeciZahtjev_VracaNull | 1–2–3–29 |
| P2 | SveVerzije_ZahtjevVecObradjen_VracaNullINeSprema | 1–2–4–3–29 |
| P3 | SveVerzije_NepotpunaDokumentacija_VracaNull (oba prazna) | 1–2–4–5–6–7–8–7–8–7–10–3–29 |
| P4 | Isti test (samo rješenje) | 1–2–4–5–6–7–8–9–7–8–7–10–3–29 |
| P5 | Isti test (samo porezno) | 1–2–4–5–6–7–8–7–8–9–7–10–3–29 |
| P6 | V0_Odobrenje_FirmaILogotip (false,false) | 1–2–4–5–6–7–8–9–7–8–9–7–10–11–12–18–19–28–29 |
| P7 | V0_Odobrenje_FirmaILogotip (true,false) | Kao P6 do 12, zatim 13–14–15–17–18–19–28–29 |
| P8 | V0_Odobrenje_FirmaILogotip (true,true) | Kao P7, uz 16 između 15 i 17 |
| P9 | V0_Odbijanje_SelektivnoBrisanjeDokumenata (firma postoji, bez datoteka) | 1–2–4–5–11–12–13–17–18–19–20–22–24–26–28–29 |
| P10 | Isti test (bez firme i datoteka) | 1–2–4–5–11–12–18–19–20–22–24–26–28–29 |
| P11 | Isti test (samo logo) | Kao P10, uz 21 nakon 20 |
| P12 | Isti test (samo licenca) | Kao P10, uz 23 nakon 22 |
| P13 | Isti test (samo porezno) | Kao P10, uz 25 nakon 24 |
| P14 | Isti test (samo rješenje) | Kao P10, uz 27 nakon 26 |
| P15 | SveVerzije_Odbijen_BriseSveDokumente | Kao P10, uz 21, 23, 25 i 27 |

Dizajnirani testni putevi povezani su sa testovima koji su uspješno izvršeni. P4 i P5 imaju jednake vektore broja prolazaka kroz grane, a P15 je kombinacija pojedinačnih odstupanja P11–P14 od P10. Zbog toga svih 15 nisu linearno nezavisni. McCabe 15 opisuje strukturu grafa, a ne broj nužno ostvarivih nezavisnih puteva. 

### 2.2.2. Data Flow Coverage (def-use analiza)

| Varijabla | Definicija | Korištenje | Testni slučajevi |
| --- | --- | --- | --- |
| zahtjev | 1 | 2, 4, 6, 11, 12, 14–17, 20–28 | P1, P2, P6–P15 |
| odobri | parametar metode | 5, 11, 13, 19 | P6–P10 |
| obavezniDokumenti | 6 | 7, 10 | P3–P8 |
| dokument | 7 | 8 | P3–P8 |
| brojPrilozenih | 6, 9 | 9, 10 | P3–P6 (vrijednosti 0, 1, 2) |
| procenatKompletiranosti | 10 | 10 (uslov) | P3–P6 (0%, 50%, 100%) |

Def-use parovi su analizirani ručno. Testovi provjeravaju vidljive rezultate, ne direktno lokalne varijable. Potpuna all-uses pokrivenost nije izmjerena.

### 2.2.3. Dodatna analiza uslova i petlje

Za početni OR uslov ostvarivi ishodi evaluacije su (T, nije evaluiran), (F,T) i (F,F), pokriveni dizajnom P1, P2 i P3. Kada je zahtjev null, status nije definisan; ne može se zahtijevati evaluacija oba uslova. Par P2/P3 pokazuje nezavisni uticaj drugog uslova, a P1/P3 ilustrira masking prvog. Za dokumentaciju četiri kombinacije prisustva pokrivaju P3–P6; u V0 to su ishodi dvije iteracije, a ne jedan složeni predikat. U V2/V3 i finalnoj pomoćnoj metodi te kombinacije služe analizi složenog uslova i MC/DC parova. Petlja V0 se preskače pri odbijanju ili izvršava tačno dva puta pri odobrenju validnog zahtjeva. Jedna i više od dvije iteracije nisu ostvarive.

### 2.3. Dokaz izvršavanja i pokrivenosti
Ranije izvršeni regresijski testovi (prije dopune): 58/58 uspješnih; 0 neuspješnih, 0 preskočenih. Code Coverage je izmjeren po svakoj verziji u Cobertura izvještaju.

![Rezultat regresijskih testova](dodatak_izvjestaju/AdnanTutic/regresijski_testovi.png)

![Pokrivenost pet verzija](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/Regresijski_Coverage_Results.png)

| Metoda | Line Coverage | Branch Coverage |
| --- | --- | --- |
| ObradiZahtjevAsync0 | 97,56% | 96,42% |
| ObradiZahtjevAsync1 | 97,29% | 96,42% |
| ObradiZahtjevAsync2 | 96,77% | 96,15% |
| ObradiZahtjevAsync3 | 97,29% | 96,15% |
| ObradiZahtjevAsync (finalna) | 100% | 100% |
[35_Regresijski_Coverage.xml](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/35_Regresijski_Coverage.xml) – rezultat ranijeg dokumentovanog pokretanja; ukupna pokrivenost aplikacije nije 100%.

## 3. Code Tuning (Optimizacija performansi)
Alat korišten za mjerenje: Stopwatch.GetTimestamp() i GC.GetAllocatedBytesForCurrentThread(); 1.000 warm-up + 100.000 mjerenih izvršavanja po verziji, konfiguracija Release, .NET 8.0, MSTest + Moq. Ulaz je isti uspješni scenarij odobravanja; mjeri se procesiranje s mock repozitorijem/skladištem, a ne produkcijski I/O. Nisu dokumentovane 3–5 nezavisne serije pod identičnim uslovima.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (µs) | Alocirana memorija (B) | McCabe (V(G)) | Indeks održavanja (MI) |
| --- | --- | --- | --- | --- | --- | --- |
| 0. Baseline (V0) | 21dce91 | Početna proširena metoda s nizom, petljom i procentom. | 3,4037 | 1948,97 | 15 | 45 |
| 1. Eliminacija niza i petlje (V1) | 189969a | Dva dokumenta se provjeravaju direktno bez privremenog niza. | 3,2692 | 1680,00 | 15 | 45 |
| 2. Eliminacija računanja procenta (V2) | 51a34e6 | Brojač i procenat zamijenjeni su kratkospojnim logičkim OR uslovom. | 3,4850 | 1680,00 | 14 | 48 |
| 3. Čuvanje vrijednosti lokalno (V3) | 1d969df | Ponovljeni pristupi objektima i nazivima datoteka zamijenjeni su lokalnim varijablama. | 3,8330 | 1680,00 | 14 | 46 |
Uporedno mjerenje svih verzija:

![Uporedne performanse](dodatak_izvjestaju/AdnanTutic/27_Comparative_Performance.png)

Raniji pojedinačni izvještaji dostupni su kao [V0](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/04_Baseline_Performance.png), [V1](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/05_Tuning1_Performance.png), [V2](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/08_Tuning2_Performance.png), [V3](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/11_Tuning3_Performance.png) i [finalna metoda](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/15_Refactoring_Performance.png). Vrijednosti se razlikuju jer mjerenja nisu identična; za međusobno poređenje koristi se jedna zajednička serija iz tabele.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
Git commit hash sa implementiranim promjenama: 1d969df (V3), zatim zasebno 7ede0f0 (refaktoring).

V1 je u uporednom mjerenju smanjio vrijeme za oko 3,95% i alokacije za 13,80% u odnosu na V0. V2 i V3 su u istoj seriji bili sporiji od V0 (oko 2,39% i 12,61%), pa u ovom mjerenju nisu donijeli ubrzanje. Pojednostavljenje V2 smanjilo je CC sa 15 na 14 i povećalo MI sa 45 na 48, dok je V3 zadržao CC 14 uz MI 46. Mjerenje je osjetljivo na JIT, GC i Moq režiju, pa bi za pouzdaniju generalizaciju trebalo više nezavisnih ponavljanja.

## 4. Refaktoring
Finalni Git commit hash (nakon refaktoringa): 7ede0f0 (Extract Method); naredni commitovi dopunjavaju testiranje, verzije metoda i poređenja.

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| --- | --- | --- | --- |
| 1. | Extract Method | Extract a routine (Routine Level) – izdvajanje zasebne odgovornosti | Provjera dva obavezna dokumenta izdvojena u DokumentacijaKompletna. |
| 2. | Extract Method | Extract a routine (Routine Level) – duga metoda i miješanje odgovornosti | Prenos podataka i osvježavanje statusa izdvojeni u AzurirajFirmu. |
| 3. | Extract Method | Extract a routine (Routine Level) – logika brisanja dokumentacije | Četiri uslovna brisanja izdvojena u ObrisiDokumentacijuAsync. |
### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena (Δ) |
| --- | --- | --- | --- |
| Ciklomatska kompleksnost (V(G)) | 14 | 6 | −8 |
| Broj linija koda (LOC) | 68 | 23 | −45 |
| Indeks održavanja (MI) | 46 | 64 | +18 |
Dodatno: coupling 8 → 5 (−3), broj izvršnih linija 28 → 8 (−20). Metrike su za glavnu metodu, jer su dijelovi koda premješteni u privatne pomoćne metode, a nisu uklonjeni iz ukupne klase.

Screenshot finalnog stanja Code Metrics alata:

![Finalno Code Metrics stanje](dodatak_izvjestaju/AdnanTutic/16_Refactoring_Metrics.png)

[Direktni XML dokaz finalnih metrika](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/17_Refactoring_Metrics.xml).

### 4.3. Zaključak o refaktoringu
Refaktoring je podijelio dugu metodu na manje cjeline, bez namjerne promjene poslovnog ponašanja. CC glavne metode smanjen je sa 14 na 6, a MI porastao sa 46 na 64; time je čitljivost glavne metode poboljšana. U uporednom mjerenju refaktorisana metoda izvršavala se prosječno 2,2108 µs uz 1680 B alokacija po pozivu, ali rezultat važi za mjerene mock uslove.

## 5. Završni zaključak

Proširena metoda V0 analizirana je kontrolnim grafom i McCabe metrikom na tri načina. Nakon tuninga i refaktoringa kompleksnost glavne metode smanjena je sa 15 na 6, a indeks održavanja porastao sa 45 na 64. U ranijoj zajedničkoj seriji mjerenja vrijeme je smanjeno sa 3,4037 na 2,2108 µs, odnosno približno 35,05%, a alokacije sa 1948,97 na 1680 B. Raniji regresijski rezultati pokazuju 58 uspješnih izvršenja i 100% line i branch pokrivenosti finalne metode, ne cijele aplikacije. Dodatnih 11 testnih slučajeva za V0 proširuje dizajn testiranja; svih 11 dodatnih testova uspješno je izvršeno i generisan je novi Code Coverage izvještaj. Za pouzdanije zaključke o performansama potrebno je dokumentovati nezavisna ponavljanja i konfiguraciju računara. Početni Code Metrics dokazi trenutno su XML izvozi.


## Dopuna regresijskog testiranja

Nakon dopune White Box analize implementirano je 11 dodatnih
testnih slučajeva. Ponovnim izvršavanjem testova ostvareni su
sljedeći rezultati:

| Metrika | Prije dopune | Nakon dopune |
|---|---:|---:|
| Ukupan broj testova | 58 | 69 |
| Uspješni testovi | 58 | 69 |
| Neuspješni testovi | 0 | 0 |
| Prolaznost | 100% | 100% |

Svi dodatni testni slučajevi uspješno su izvršeni.
Prošireno testiranje obuhvata dodatne kombinacije dokumentacije,
postojanja firme i selektivnog brisanja dokumenata.

- [Novi Code Coverage XML](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/38_Prosireni_Regresijski_Coverage.xml)
