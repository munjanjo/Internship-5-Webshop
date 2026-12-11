# Internship-5-Webshop

Peti DUMP domaći: webshop u dva odvojena dijela.

## Struktura

- `app/` – konzolna aplikacija (C# / .NET), podaci se drže u memoriji
- `baza/` – PostgreSQL baza: shema, seed, upiti i odgovori na pitanja

## Pokretanje aplikacije

```bash
dotnet run --project app
```

## Baza

Skripte izvršiti ovim redoslijedom:

1. `schema.sql` – tablice i constraintovi
2. `seed.sql` – testni podaci (Mockaroo)
3. `upiti.sql` – upiti, trigger, funkcija i optimizirani upiti

Trigger se kreira tek nakon seeda, inače bi kod unosa stavki smanjivao stanje proizvoda.

Odgovori na pitanja o optimizaciji su u `baza/NOTES.md`.
