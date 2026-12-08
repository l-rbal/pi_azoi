# pi_azoi
**ASP.NET Core Razor Pages** (.NET 10, C#)


# Pokretanje:
Potrebno:
- **Visual Studio 2026** s uključenim workloadom **ASP.NET and web development**
- Git

1. Klonirati repozitorij
2. Otvoriti 'pi_azoi/AplikacijaZaOcjenjivanjeIGara/AplikacijaZaOcjenjivanjeIGara.sln'
3. Pritisnuti F5 tj. Start
4. Prihvatiti (i instalirati) localhost certifikat


## Struktura projekta
```
AplikacijaZaOcjenjivanjeIGara/
├── Pages/                 # Razor stranice (.cshtml + .cshtml.cs)
│   ├── Shared/_Layout.cshtml   # zajednički izgled svih stranica
│   ├── Index.cshtml            # početna stranica
│   └── Register.cshtml         # registracija
├── Models/                # podatkovne klase (User, Game, Review)
├── Services/              # poslovna logika
│   └── Interfaces/
├── Repositories/          # pristup podacima
│   └── Interfaces/
├── Data/                  # konfiguracija baze podataka
├── wwwroot/               # statičke datoteke (CSS, JS, slike)
│   └── css/site.css
└── Program.cs             # pokretanje aplikacije i registracija servisa (DI)
```

## Arhitektura
Aplikacija je podijeljena u slojeve:
**Stranica (Razor Page) → Servis → Repozitorij → Baza**

- **Stranice** primaju zahtjeve i prikazuju podatke – bez poslovne logike
- **Servisi** sadrže pravila (npr. jedinstven e-mail, hashiranje lozinke)
- **Repozitoriji** isključivo spremaju i dohvaćaju podatke
- Slojevi komuniciraju preko **sučelja** (`IUserService`, `IUserRepository`…), a povezuju se u `Program.cs` putem dependency injectiona


## Pravila rada na repozitoriju
- Uvijek fetch prije početka rada
- Potrebno je pratiti SOLID principe
- Ne raditi direktno na main grani, za svaki zadatak nova grana (npr. `feature/registracija`)
- Promjene ulaze u main isključivo putem Pull Requesta
- Updejtati .gitignore po potrebi


# Definition of Done
Zadatak se smatra završenim kada su ispunjeni sljedeći kriteriji:

1. Kod je spojen u main putem Pull Requesta
2. Netko je napravio Code Review
3. Builda se
4. Prihvatni kriteriji su provjereni
5. README ažuriran po potrebi
6. Aplikacija radi na računalima svih članova tima nakon git clone
7. Nema kritičnih bugova
