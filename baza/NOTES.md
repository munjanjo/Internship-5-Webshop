A) Pitanja o optimizaciji

1. Što je indeks i kako ubrzava upit? Navedite dva stupca u svojoj bazi na koja biste stavili indeks i objasnite zašto baš na njih.

indeks je struktura koja ubrzava upit preko b stabla najcesce na nacin da nemora pregledavati cijelu bazu nego tocno zna u kojem smjeru stabla treba ici i tako smanjuje broj procitanih redaka i broj koraka da dode do zeljenog rezultata. Indeks bi stavio na order_items.order_id i order_items.product_id to su dva foreign keya koji neamju po defaultu indeks a ubrzalo bi nam uvelike spajanje tih dviju tablica u ovu spojnu

2. Objasnite kardinalnost na primjeru iz svoje baze. Na kojem stupcu indeks ima smisla, a na kojem (npr. status narudžbe) često ne pomaže i zašto?

to je broj koliko razlicith vrijednosti sadrzi jedan stupac, i po njemu mozemo viditi ima li smisla. npr customers.email ima 2000 redaka a posto je unique znaci da ima 2000 razlicih vrijednosti to znaci da je kardinalost velika i imalo bi smisla imati indeks na tom stupcu, isto tako i sa foreign keyevima(id imaju indeks po defaultu).status narudzbe ima nisku kardinalost jer ima samo 4 moguce vrijednosti u ovom slucaju pa nema smisla.

3. Čemu služi EXPLAIN ANALYZE? Što znači Seq Scan, a što Index Scan u planu izvršavanja i kako po planu vidite da je indeks stvarno pomogao?

EXPLAIN ANALYZE prikazuje kojim je putem baza dohvatila podatke koliko je redaka obradila i koliko je trajao svaki korak.Seq scan znaci da baza cita cijelu tablicu redak po redak i filtrira, a index scan da preko indeksa direktno dolazi do redaka koji zadovoljavaju uvjet.vidi se da se vrijeme dohvata smanjilo.

4. Zašto ne bi dodali indexe na sve stupce, je li bi to ubrzalo rad cijele baze? Što se događa s INSERT i UPDATE operacijama kad tablica ima puno indeksa?

indexi ubrzavaju dohvat ali usporavaju INSERt i UPDATE jer moraju naknado za svaku izmjenu updateati ostale indekse, to bi imalo smisla ako imamo gotovu bazu koju ne treba uredivati ni dodavati ikakve podatke vec je baza velika i finalizirana.

5. Što je transakcija? Navedite konkretan primjer u ovom webshopu gdje je transakcija obavezna.

transakcija osigurava da se neki postupak mijenjanja podataka unutar baze odradi u cijelosti ili nikako.ako neki dio pukne bazase vraca u prvobitno stanje. transakcija bi bila obavezna prilikom postavljanja samih itema u narudzbu, jer se tu trebaju itemu spremiti u order te se smanjiti stock quantity, jako je bitno da se svi ti koraci dovrse jer ako mi samo dodamo u order i narucimo a ne promjeni se zaliha mozemo nekome naplatiti narudzbu a nemamo na stanju taj proizvod.

6. Čemu služe VACUUM i autovacuum i zašto uopće nastaju „mrtvi“ redci u bazi?

kada se napravi update ili delete ostavi se stara verzija podatka pa on postaje mrtav ostavlja se u slucjau da neka druga transakcija korisit te podatke te se vacuum onda poziva da ih ocisti , a autovacuum to radi automatski kada se nakupi dovoljno mrtvih redaka.

C) Optimizacija upita
Upit 1
Dohvaća sve narudžbe iz 2025. godine:
SELECT \*
FROM narudzba
WHERE EXTRACT(YEAR FROM datum_kupnje) = 2025;
