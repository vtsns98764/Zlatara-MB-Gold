# Funkcionalna Specifikacija za Online Zlataru MB-Gold

Ova specifikacija opisuje funkcionalnosti web aplikacije za online zlataru MB-Gold iz perspektive korisnika. Fokus je na tome šta korisnik vidi, kako interaguje sa aplikacijom i koje korake prati tokom korišćenja. Specifikacija ne uključuje tehničke detalje implementacije.

## 1. Katalog

### User Stories
- **Kao kupac**, želim pregledati katalog proizvoda da bih otkrio dostupne nakitne predmete i izabrao one koji me zanimaju.
- **Kao kupac**, želim filtrirati i sortirati proizvode po kategorijama (npr. prstenje, ogrlice, narukvice) da bih brže našao relevantne stavke.
- **Kao kupac**, želim videti detalje o svakom proizvodu (slike, cene, opisi) da bih doneo informisanu odluku o kupovini.

### Opis Ekrana
Na ekranu kataloga korisnik vidi:
- Zaglavlje sa logotipom MB-Gold i navigacionom trakom (Katalog, Korpa, Moj Profil).
- Traka za pretragu sa poljem za unos teksta i dugmetom "Pretraži".
- Filteri sa padajućim menijima za kategoriju, cenu (od-do) i materijal (zlato, srebro).
- Sortiranje sa opcijama kao "Cena rastuće", "Cena opadajuće", "Najnoviji".
- Grid ili lista proizvoda, gde svaki proizvod ima: sliku, naziv, cenu, kratak opis i dugme "Dodaj u korpu".
- Dugmad za paginaciju (Prethodna, Sledeća) ako ima više stranica.
- Footer sa kontakt informacijama i linkovima ka uslovima korišćenja.

### User Flows
#### Happy Path
1. Korisnik otvara aplikaciju i vidi početni ekran sa katalogom.
2. Korisnik unosi termin u polje za pretragu i klikne "Pretraži" – rezultati se ažuriraju.
3. Korisnik bira filtere (npr. kategorija "prstenje") – lista se filtrira.
4. Korisnik klikne na sliku proizvoda da vidi detalje (novi ekran sa uvećanom slikom, punim opisom i dugmetom "Dodaj u korpu").
5. Korisnik klikne "Dodaj u korpu" – pojavi se poruka "Proizvod dodat u korpu" i korisnik nastavlja pregled.

#### Error Path
1. Korisnik unosi termin koji ne postoji – prikazuje se poruka "Nema rezultata za ovu pretragu. Pokušajte drugačije."
2. Korisnik bira filtere koji ne daju rezultate – prikazuje se prazna lista sa porukom "Nema proizvoda koji odgovaraju filterima."

### Edge Cases i Error Stanja
- **Prazan katalog**: Ako nema proizvoda, prikazuje se poruka "Katalog je trenutno prazan. Proverite kasnije."
- **Greška u učitavanju**: Ako se slike ne učitaju, prikazuju se placeholder slike sa tekstom "Slika se učitava..."
- **Nedostupni proizvodi**: Proizvodi van zaliha imaju oznaku "Rasprodato" i dugme "Dodaj u korpu" je onemogućeno.
- **Spori internet**: Korisnik vidi indikator učitavanja (spinner) dok se rezultati učitavaju.

## 2. Korpa

### User Stories
- **Kao kupac**, želim videti sve stavke koje sam dodao u korpu da bih pregledao svoju selekciju pre kupovine.
- **Kao kupac**, želim izmeniti količinu ili ukloniti stavke iz korpe da bih prilagodio svoju kupovinu.
- **Kao kupac**, želim videti ukupnu cenu i eventualne popuste da bih znao koliko ću platiti.

### Opis Ekrana
Na ekranu korpe korisnik vidi:
- Zaglavlje sa navigacijom (Katalog, Korpa, Moj Profil).
- Lista stavki sa: slikom proizvoda, nazivom, cenom po komadu, poljem za količinu (sa dugmadima + i -), ukupnom cenom za stavku i dugmetom "Ukloni".
- Sekcija sa ukupnom cenom (sa eventualnim popustom) i sitnim slovima "PDV je uključen u cenu".
- Dugme "Nastavi kupovinu" koje vodi nazad na katalog.
- Dugme "Idi na plaćanje" koje vodi na checkout ekran.
- Footer sa kontaktima.

### User Flows
#### Happy Path
1. Korisnik dodaje proizvode u korpu iz kataloga.
2. Korisnik klikne na "Korpa" u navigaciji i vidi listu stavki.
3. Korisnik menja količinu klikom na + ili - – cena se ažurira automatski.
4. Korisnik ukloni stavku klikom na "Ukloni" – stavka nestaje iz liste.
5. Korisnik klikne "Idi na plaćanje" – prelazi na sledeći korak.

#### Error Path
1. Korisnik pokuša dodati više komada nego što je dostupno – prikazuje se poruka "Nedovoljna količina na zalihama. Maksimalno: X komada."
2. Korisnik klikne "Idi na plaćanje" sa praznom korpom – prikazuje se poruka "Vaša korpa je prazna. Dodajte proizvode pre plaćanja."

### Edge Cases i Error Stanja
- **Prazna korpa**: Prikazuje se poruka "Vaša korpa je prazna." sa dugmetom "Idi u katalog".
- **Promena cene**: Ako se cena proizvoda promeni nakon dodavanja, prikazuje se obaveštenje "Cena je ažurirana na osnovu trenutnih podataka."
- **Sesija istekla**: Ako korisnik dugo ne radi ništa, korpa se prazni sa porukom "Sesija je istekla. Dodajte stavke ponovo."
- **Greška u kalkulaciji**: Ako dođe do greške u računanju, prikazuje se poruka "Greška u kalkulaciji. Osvežite stranicu."

## 3. AI Isprobavanje

### User Stories
- **Kao kupac**, želim virtuelno isprobati nakit na svojoj slici da bih video kako izgleda pre kupovine.
- **Kao kupac**, želim izabrati različite modele nakita da bih uporedio opcije.
- **Kao kupac**, želim sačuvati ili deliti rezultat AI generacije da bih ga pokazao drugima.

### Opis Ekrana
Na ekranu AI isprobavanja korisnik vidi:
- Zaglavlje sa navigacijom.
- Dugme "Uploaduj Sliku" koje otvara veliki popup prozor sa poljem za drag-and-drop ili dugmetom "Izaberi fajl" (tekst "Kliknite ili prevucite sliku ovde"), preview oblasti, dugmadima "Uploaduj", "Otkaži" i tekstom ograničenja ("Maksimalna veličina: 5MB, formati: JPG, PNG").
- Uploadovana slika korisnika (lice, ruka itd.).
- Galerija modela nakita sa slikama i dugmadima "Isprobaj".
- Preview oblasti gde se prikazuje kombinacija slike i nakita (generisana od strane AI).
- Dugmad: "Generiši", "Sačuvaj", "Delite", "Pokušaj ponovo".
- Footer.

### User Flows
#### Happy Path
1. Korisnik otvara ekran AI isprobavanja.
2. Korisnik klikne "Uploaduj Sliku" – otvara se veliki popup prozor.
3. Korisnik bira jednu sliku (drag-and-drop ili klikom na "Izaberi fajl").
4. Slika se prikazuje u preview-u u popup-u.
5. Korisnik klikne "Uploaduj" u popup-u – popup se zatvara, slika se prikazuje na ekranu.
6. Korisnik bira model nakita iz galerije klikom na "Isprobaj".
7. Korisnik klikne "Generiši" – AI kreira preview sa nakitom na slici.
8. Korisnik prilagođava ako je potrebno i klikne "Sačuvaj" – rezultat se čuva u istoriji.
9. Korisnik može deliti klikom na "Delite".

#### Error Path
1. Korisnik odabere više slika u popup-u – prikazuje se poruka "Možete uploadovati samo jednu sliku po zahtevu."
2. Korisnik izabere fajl pogrešnog formata – prikazuje se poruka "Nevažeći format. Podržani su samo JPG i PNG."
3. Slika je prevelika – prikazuje se poruka "Fajl je prevelik. Maksimalno 5MB."
4. Slika nije dovoljno kvalitetna – prikazuje se poruka "Slika nije jasna. Uploadujte bolju fotografiju."
5. AI ne može generisati – prikazuje se poruka "Generisanje neuspešno. Pokušajte sa drugim modelom."
6. AI vrati grešku (npr. timeout) – prikazuje se poruka "Greška u generisanju. Pokušajte ponovo."

### Edge Cases i Error Stanja
- **Loša osvetljenost slike**: Prikazuje se sugestija "Poboljšajte osvetljenost za bolji rezultat."
- **Nedostupni modeli**: Ako model nije dostupan, dugme "Isprobaj" je onemogućeno.
- **Previše zahteva**: Ako korisnik šalje previše zahteva, prikazuje se poruka "Previše zahteva. Sačekajte minut."
- **Nema dozvole za kameru**: Ako korisnik želi snimiti sliku, ali nema pristup kameri, prikazuje se poruka "Pristup kameri nije dozvoljen."
- **Mrežna greška tokom uploada**: Tokom uploada, ako veza padne, prikazuje se poruka "Upload neuspešan. Pokušajte ponovo."
- **Duplikat slike**: Ako slika već postoji, prikazuje se upozorenje "Ova slika je već uploadovana. Želite li je zameniti?"
- **AI timeout ili greška**: Ako AI ne može obraditi zahtev, prikazuje se poruka "Greška u generisanju. Pokušajte ponovo."

## 4. Istorija Generacija

### User Stories
- **Kao kupac**, želim pregledati svoje prethodne AI generacije da bih ih ponovo koristio ili uporedio.
- **Kao kupac**, želim izbrisati stare generacije da bih očistio istoriju.
- **Kao kupac**, želim sortirati istoriju po datumu da bih našao nedavne rezultate.

### Opis Ekrana
Na ekranu istorije korisnik vidi:
- Zaglavlje sa navigacijom.
- Lista generacija sa: thumbnail slikom, datumom kreiranja, nazivom modela i dugmadima "Pogledaj", "Ponovi", "Izbriši".
- Filteri za sortiranje (po datumu, po modelu).
- Dugme "Obriši sve" za brisanje cele istorije.
- Footer.

### User Flows
#### Happy Path
1. Korisnik otvara istoriju.
2. Korisnik klikne "Pogledaj" na stavku – otvara se detaljni preview.
3. Korisnik klikne "Ponovi" – prelazi na ekran AI isprobavanja sa istim parametrima.
4. Korisnik klikne "Izbriši" – stavka se uklanja sa potvrdom.

#### Error Path
1. Korisnik pokuša pristupiti obrisanoj stavci – prikazuje se poruka "Stavka više ne postoji."

### Edge Cases i Error Stanja
- **Prazna istorija**: Prikazuje se poruka "Nemate sačuvanih generacija." sa linkom ka AI isprobavanju.
- **Greška u učitavanju**: Ako thumbnail ne učita, prikazuje se placeholder.
- **Velika istorija**: Paginacija ako ima mnogo stavki.

## Scope Boundaries

### MVP (Obavezno za Isporuku)
- Katalog sa osnovnim pregledom, pretragom i dodavanjem u korpu.
- Korpa sa osnovnim upravljanjem stavkama i checkout-om.
- AI isprobavanje sa uploadom slike preko popup-a, izborom modela i generisanjem preview-a.
- Istorija generacija sa osnovnim pregledom i brisanjem.

### Nice-to-Have (Ako Ostane Vremena)
- Napredni filteri i sortiranje u katalogu.
- Popusti i kuponi u korpi.
- Više opcija prilagođavanja u AI isprobavanju (boje, veličine).
- Deljenje rezultata na društvenim mrežama.
- Notifikacije o novim proizvodima.

### Out-of-Scope (Ne Implementira Se)
- Integracija sa plaćanjem (npr. PayPal, kartice).
- Korisnički profili sa registracijom i prijavom.
- Ocene i komentari na proizvode.
- Višejezična podrška.
- Mobilna aplikacija.