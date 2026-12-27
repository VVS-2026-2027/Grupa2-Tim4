# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)
Ime i prezime studenta: Adnan Tutić
Broj indeksa: 19317
Tim / Grupa: Grupa 2 – Tim 4
Analizirana metoda: VerifikacijaFirmeService.ObradiZahtjevAsync(int verifikacioniId, bool odobri)
Dokazi: dodatak_izvjestaju/AdnanTutic/.

## 0. Proširenje metode
Originalna metoda imala je CC 11, ali nije sadržavala petlju i preračunavanje. Dodani su niz dva obavezna dokumenta, foreach petlja i izračun procenta kompletiranosti, čime je CC porastao na 15 (V0).

Originalni commit: `3a02805`; proširenje: `11961aa`. Dokazi: [originalne metrike](dodatak_izvjestaju/AdnanTutic/01_Original_Metrics.xml), [proširene metrike](dodatak_izvjestaju/AdnanTutic/02_Extended_Metrics.xml).

## 1. McCabe metrika i kontrolni graf
Početni Git commit hash (baseline): 11961aa (proširena metoda V0; prije tuninga). Mjerenje performansi baselinea: 21dce91.

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| --- | --- | --- | --- |
| Ciklomatska kompleksnost (V(G)) | 15 | 15 | Poklapa se: 14 predikatnih odluka + 1. |
| Broj linija koda (LOC) | – | 73 | Source lines proširene metode; 28 izvršnih linija. |
| Indeks održavanja (MI) | – | 45 | Visual Studio skala 0–100. |
| Dubina nasljeđivanja / Coupling | – | 9 | Izmjeren class coupling, ne dubina nasljeđivanja. |

Ručni proračun: N = 29, E = 42, P = 14, R = 15 (sa vanjskom regijom).

- V(G) = E − N + 2 = 42 − 29 + 2 = 15.
- V(G) = P + 1 = 14 + 1 = 15.
- V(G) = R = 15.

### 1.2. Kontrolni graf i IDE Code Metrics
![Kontrolni graf V0](dodatak_izvjestaju/AdnanTutic/23_Kontrolni_Graf.png)

[Code Metrics – XML izvoz](dodatak_izvjestaju/AdnanTutic/02_Extended_Metrics.xml) (screenshot IDE alata nije potvrđen).

Čvorovi odluke: 2, 4, 5, 7, 8, 10, 12, 13, 15, 19, 20, 22, 24 i 26 (D1–D14 redom); čvor 3 je povrat null, a 29 virtualni izlaz. L(x,y) označava ishode provjere dva dokumenta u petlji.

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

Prikazano je 15 testnih putanja, ali nisu sve linearno nezavisne: P4/P5 imaju jednake vektore prolazaka kroz grane, a P15 je kombinacija P11–P14. Odluke o odobravanju i odbijanju su korelirane, a petlja ima 0 ili 2 prolaza; potpuna nezavisna baza nije dokazana.

### 1.3. Diskusija kvaliteta koda
Kompleksnost 15 ukazuje na veći broj odluka i otežano testiranje proširene metode. Indeks održavanja 45 i 73 izvorne linije opravdavaju izdvajanje poslovnih koraka u manje cjeline. Class coupling 9 pokazuje dodatne tipove sa kojima metoda sarađuje, pri čemu metrika sama po sebi ne dokazuje loš dizajn.

## 2. White-box testiranje
Git commit hash: `11961aa` (početni testovi), `3c190d9` (dopuna testova), `3c845cd` (rezultati).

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

MC/DC: za početni OR ostvarivi su (T, nije evaluiran), (F,T), (F,F); P1/P3 ilustrira masking prvog uslova, P2/P3 uticaj drugog. MCC za dokumente obuhvata (F,F), (T,F), (F,T), (T,T); u V0 to su ishodi iteracija, a u kasnijim verzijama ulazi složenog uslova. Petlja ima 0 ili 2 prolaza, dok su 1 i više od 2 neostvarivi.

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

**Data flow (def-use):**

| Varijabla | Definicija | Korištenje | Testni slučajevi |
| --- | --- | --- | --- |
| zahtjev | 1 | 2, 4, 6, 11, 12, 14–17, 20–28 | P1, P2, P6–P15 |
| odobri | parametar metode | 5, 11, 13, 19 | P6–P10 |
| obavezniDokumenti | 6 | 7, 10 | P3–P8 |
| dokument | 7 | 8 | P3–P8 |
| brojPrilozenih | 6, 9 | 9, 10 | P3–P6 (vrijednosti 0, 1, 2) |
| procenatKompletiranosti | 10 | 10 (uslov) | P3–P6 (0%, 50%, 100%) |

Def-use parovi su analizirani ručno. Testovi provjeravaju vidljive rezultate, ne direktno lokalne varijable. Potpuna all-uses pokrivenost nije izmjerena.

### 2.3. Dokaz izvršavanja i pokrivenosti
Nakon dodavanja 11 slučajeva za V0 izvršeno je 69/69 testova (0 neuspješnih, 0 preskočenih), u odnosu na ranijih 58/58.

![Raniji regresijski testovi (58/58)](dodatak_izvjestaju/AdnanTutic/regresijski_testovi.png)

| Metoda | Line Coverage (novo) | Branch Coverage (novo) |
| --- | ---: | ---: |
| ObradiZahtjevAsync0 | 100% | 100% |
| ObradiZahtjevAsync1 | 98% | 96,42% |
| ObradiZahtjevAsync2 | 97,50% | 96,15% |
| ObradiZahtjevAsync3 | 97,82% | 96,15% |
| ObradiZahtjevAsync (finalna) | 100% | 100% |

Dokazi: [novi Cobertura XML](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/38_Prosireni_Regresijski_Coverage.xml), [raniji Coverage](dodatak_izvjestaju/AdnanTutic/Detaljni_dokazi/Regresijski_Coverage_Results.png). Vrijednosti su za async state-machine zapise navedenih metoda, ne cijelu aplikaciju.

## 3. Code Tuning (Optimizacija performansi)
Alat: Stopwatch.GetTimestamp(), GC.GetAllocatedBytesForCurrentThread(), MSTest i Moq; tri odvojena pokretanja, po 1000 warm-up i 100000 mjerenih iteracija za svaku verziju (Release, net8.0). Računar: Intel Core i7-12700H (14 jezgri, 20 logičkih procesora), 15,73 GB RAM, Windows 11 Home (build 26300), .NET SDK 10.0.405. Korišten je isti scenarij odobravanja s mock zavisnostima; nisu mjereni različiti ulazi ni produkcijski I/O.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (µs) | Alocirana memorija (B) | McCabe (V(G)) | Indeks održavanja (MI) |
| --- | --- | --- | --- | --- | --- | --- |
| 0. Baseline (V0) | 21dce91 | Početna proširena metoda s nizom, petljom i procentom. | 3,3011 | 1940,06 | 15 | 45 |
| 1. Eliminacija niza i petlje (V1) | 189969a | Dva dokumenta se provjeravaju direktno bez privremenog niza. | 2,1006 | 1680,00 | 15 | 45 |
| 2. Eliminacija računanja procenta (V2) | 51a34e6 | Brojač i procenat zamijenjeni su kratkospojnim logičkim OR uslovom. | 2,0717 | 1680,00 | 14 | 48 |
| 3. Čuvanje vrijednosti lokalno (V3) | 1d969df | Ponovljeni pristupi objektima i nazivima datoteka zamijenjeni su lokalnim varijablama. | 2,1098 | 1680,00 | 14 | 46 |
| 4. Refaktoring (V4) | 7ede0f0 | Izdvajanje pomoćnih metoda. | 2,1135 | 1680,00 | 6 | 64 |

### Vrijeme izvršavanja (µs)

| Verzija | Mjerenje 1 | Mjerenje 2 | Mjerenje 3 | Prosjek |
|---|---:|---:|---:|---:|
| V0 - Baseline | 2,6897 | 2,7762 | 4,4375 | 3,3011 |
| V1 - Tuning 1 | 2,3526 | 2,4613 | 1,4878 | 2,1006 |
| V2 - Tuning 2 | 2,3097 | 2,4466 | 1,4587 | 2,0717 |
| V3 - Tuning 3 | 2,4167 | 2,4758 | 1,4370 | 2,1098 |
| V4 - Refaktoring | 2,4080 | 2,5176 | 1,4148 | 2,1135 |

### Memorijske alokacije (B po iteraciji)

| Verzija | Mjerenje 1 | Mjerenje 2 | Mjerenje 3 | Prosjek |
|---|---:|---:|---:|---:|
| V0 | 2053,96 | 1998,82 | 1767,39 | 1940,06 |
| V1 | 1680 | 1680 | 1680 | 1680 |
| V2 | 1680 | 1680 | 1680 | 1680 |
| V3 | 1680 | 1680 | 1680 | 1680 |
| V4 | 1680 | 1680 | 1680 | 1680 |

[Dokaz ranije zajedničke serije mjerenja](dodatak_izvjestaju/AdnanTutic/27_Comparative_Performance.png) (nije dokaz novih prosjeka).

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
Git commit hash: `1d969df`. Svih 15 izvršavanja performansnih testova je uspješno; V2 ima najkraće prosječno vrijeme, a V4 ima oko 35,98% kraće vrijeme od V0 i alocira 13,40% manje memorije. CC je nakon tuninga pao sa 15 na 14, a MI porastao sa 45 na 46. Zbog oscilacija između serija i mock okruženja rezultate ne treba generalizovati na produkciju.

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
Izdvajanjem pomoćnih metoda CC glavne metode smanjen je sa 14 na 6, LOC sa 68 na 23, a MI povećan sa 46 na 64. Finalna metoda ima prosjek 2,1135 µs uz 1680 B alokacija po pozivu. Svih 69 regresijskih testova je uspješno, uz 100% line i branch pokrivenost finalne metode prema novom XML izvještaju.
