# Implementation Plan - MB-Gold Online Akademija
## Nedelje 2-6 (30 Dana Razvoja)

---

## NEDELJA 2: Backend Osnova & Domain Modeli

### [x] T2.1: Setup Solution Structure (.NET 8)
**ID:** T2.1  
**Naziv:** Kreiraj Clean Architecture solution strukturu  
**Opis:** Postavi kompletnu solution sa četiri projekta (Domain, Application, Infrastructure, WebApi). Konfiguruj NuGet pakete, target framework na .NET 8, i osnovnu folder strukturu.

**Fajlovi:**
- MBGold.Domain/.csproj
- MBGold.Application/.csproj
- MBGold.Infrastructure/.csproj
- MBGold.WebApi/.csproj
- MBGold.sln
- .gitignore
- Directory.Build.props (verzije paketa)

**Zavisnosti:** Nema

**Acceptance Criteria:**
- Solution se kompajlira bez greške
- Svi projekti su kreirani sa ispravnim reference-ima
- .NET 8 je postavljen kao target framework
- NuGet paketi instalovani (EF Core, FluentValidation, MediatR)

**Procenjeno Vreme:** 2h

**COPILOT PROMPT:**
```
Kreiraj .NET 8 Clean Architecture solution za e-commerce aplikaciju MB-Gold Zlatara.

Solution struktura (prema jasontaylordev/CleanArchitecture):
- MBGold.Domain: Sadrži entitete, enum-e, value objekte, interfejse
- MBGold.Application: Use case-ove, komande, upite sa CQRS pattern-om
- MBGold.Infrastructure: Repozitorijume, EF Core konfiguraciju, eksterne servise
- MBGold.WebApi: ASP.NET Core Web API sa kontrolerima

Potrebni NuGet paketi:
- Entity Framework Core 8.0
- FluentValidation
- MediatR
- Newtonsoft.Json
- EntityFrameworkCore.SqlServer

Struktura fajlova u svakom projektu:
Domain: Entities/, Enums/, ValueObjects/, Interfaces/
Application: Features/Products/Queries/, Features/Products/Commands/, Common/, Interfaces/
Infrastructure: Persistence/, Services/, DependencyInjection.cs
WebApi: Controllers/, Middleware/, Program.cs, appsettings.json

Konfiguruj Program.cs da registruje sve servise.
```

---

### [x] T2.2: Domain Models - Entiteti
**ID:** T2.2  
**Naziv:** Implementiraj sve domain entitete  
**Opis:** Kreiraj C# klase za Product, Category, Cart, CartItem, AiGeneration sa svim svojstvima iz tehničke specifikacije. Implementiraj value objects Money i ImageUrl.

**Fajlovi:**
- MBGold.Domain/Entities/Product.cs
- MBGold.Domain/Entities/Category.cs
- MBGold.Domain/Entities/Cart.cs
- MBGold.Domain/Entities/CartItem.cs
- MBGold.Domain/Entities/AiGeneration.cs
- MBGold.Domain/ValueObjects/Money.cs
- MBGold.Domain/ValueObjects/ImageUrl.cs

**Zavisnosti:** T2.1

**Acceptance Criteria:**
- Svi entiteti imaju properties navedene u Tehničkoj specifikaciji 1.4
- Value objects su imutable (readonly properties)
- Product i Category imaju navigaciona svojstva
- Entiteti se kompajliraju bez greške

**Procenjeno Vreme:** 2h

**COPILOT PROMPT:**
```
Implementiraj Domain entitete za e-commerce aplikaciju prema Tehničkoj specifikaciji sekciji 1.4 "Domain Modeli (Entiteti, Enumi)".

Entiteti koje trebaju:

1. Product
   - Id: Guid (primarni ključ)
   - Name: string (naziv)
   - Description: string (opis)
   - Price: Money (value object)
   - Material: Material enum (Gold, Silver, Platinum)
   - Category: Category (navigacija)
   - CategoryId: Guid (strani ključ)
   - Images: List<ImageUrl> (value object kolekcija)
   - Status: ProductStatus enum (Available, OutOfStock, Discontinued)
   - StockQuantity: int
   - CreatedAt: DateTime
   - UpdatedAt: DateTime?

2. Category
   - Id: Guid
   - Name: string
   - Description: string
   - Products: List<Product> (navigacija)

3. Cart
   - Id: Guid
   - Items: List<CartItem>
   - CreatedAt: DateTime
   - UpdatedAt: DateTime?

4. CartItem
   - Id: Guid
   - ProductId: Guid (strani ključ)
   - Product: Product (navigacija)
   - Quantity: int
   - UnitPrice: Money
   - CartId: Guid (strani ključ)
   - Cart: Cart (navigacija)

5. AiGeneration
   - Id: Guid
   - UserImageUrl: string
   - JewelryImageUrl: string (slika nakita iz galerije)
   - GeneratedImageUrl: string
   - ModelName: string
   - CreatedAt: DateTime

Value Objects:

1. Money (imutable)
   - Amount: decimal (readonly)
   - Currency: string (readonly, default "RSD")
   - Konstruktor koji primena iznos

2. ImageUrl (imutable)
   - Url: string (readonly)
   - Konstruktor koji primena URL

Enumi:
- ProductStatus: Available, OutOfStock, Discontinued
- Material: Gold, Silver, Platinum

Sve klase trebaju da budu u MBGold.Domain projektu sa odgovarajućim folderima.
```

---

### [x] T2.3: Domain Enums
**ID:** T2.3  
**Naziv:** Kreiraj enum tipove  
**Opis:** Implementiraj ProductStatus (Available, OutOfStock, Discontinued) i Material (Gold, Silver, Platinum) enum-e u Domain层.

**Fajlovi:**
- MBGold.Domain/Enums/ProductStatus.cs
- MBGold.Domain/Enums/Material.cs

**Zavisnosti:** T2.1

**Acceptance Criteria:**
- ProductStatus ima 3 vrednosti
- Material ima 3 vrednosti (Gold, Silver, Platinum)
- Enum-i se koriste u entitetima bez stringa

**Procenjeno Vreme:** 0.5h

**COPILOT PROMPT:**
```
Kreiraj dva enum-a u MBGold.Domain/Enums/:

1. ProductStatus.cs
   - Available (dostupan proizvod)
   - OutOfStock (rasprodat)
   - Discontinued (povučen iz prodaje)

2. Material.cs
   - Gold (zlato)
   - Silver (srebro)
   - Platinum (platina)

Oba enum-a trebaju public access modifier i standardnu C# sintaksu.
```

---

### [x] T2.4: Repository Interfejsi
**ID:** T2.4  
**Naziv:** DefinišiRepository interfejse  
**Opis:** Kreiraj interfejse za pristup podacima: IRepository (generički), IProductRepository, ICartRepository, IAiGenerationRepository prema specifikaciji 1.5.

**Fajlovi:**
- MBGold.Domain/Interfaces/IRepository.cs
- MBGold.Domain/Interfaces/IProductRepository.cs
- MBGold.Domain/Interfaces/ICartRepository.cs
- MBGold.Domain/Interfaces/IAiGenerationRepository.cs
- MBGold.Domain/Interfaces/IAiService.cs

**Zavisnosti:** T2.2

**Acceptance Criteria:**
- IRepository<T> definiše standardne operacije (Add, Update, Delete, Get)
- IProductRepository ima GetByCategoryAsync, SearchAsync, FilterAsync
- ICartRepository ima GetByIdWithItemsAsync
- IAiGenerationRepository ima GetByUserAsync
- IAiService ima GenerateJewelryImageAsync(userImageUrl, jewelryImageUrl, jewelryModel)

**Procenjeno Vreme:** 1.5h

**COPILOT PROMPT:**
```
Implementiraj Repository interfejse u MBGold.Domain/Interfaces/ prema Tehničkoj specifikaciji sekciji 1.5 "Interfejsi Servisa i Repozitorijuma".

1. IRepository.cs (generički interfejs)
   - Task<T> GetByIdAsync(Guid id)
   - Task<IEnumerable<T>> GetAllAsync()
   - Task AddAsync(T entity)
   - Task UpdateAsync(T entity)
   - Task DeleteAsync(T entity)
   - Task SaveChangesAsync()

2. IProductRepository.cs - nasleđuje IRepository<Product>
   - Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
   - Task<IEnumerable<Product>> SearchAsync(string searchTerm)
   - Task<IEnumerable<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice, Material? material)

3. ICartRepository.cs - nasleđuje IRepository<Cart>
   - Task<Cart> GetByIdWithItemsAsync(Guid id)

4. IAiGenerationRepository.cs - nasleđuje IRepository<AiGeneration>
   - Task<IEnumerable<AiGeneration>> GetByUserAsync(string userId)

5. IAiService.cs
   - Task<string> GenerateJewelryImageAsync(string userImageUrl, string jewelryImageUrl, string jewelryModel)

Svi metodi trebaju biti async Task.
```

---

## NEDELJA 3: Entity Framework & Database

### [x] T3.1: EF Core DbContext & Configurations
**ID:** T3.1  
**Naziv:** Setup Entity Framework DbContext i konfiguracije  
**Opis:** Kreiraj MBGoldDbContext i Entity Type Configurations za sve entitete. Konfiguruj FK, constraints, i seed podatke prema specifikaciji 3.

**Fajlovi:**
- MBGold.Infrastructure/Persistence/MBGoldDbContext.cs
- MBGold.Infrastructure/Persistence/Configurations/ProductConfiguration.cs
- MBGold.Infrastructure/Persistence/Configurations/CategoryConfiguration.cs
- MBGold.Infrastructure/Persistence/Configurations/CartConfiguration.cs
- MBGold.Infrastructure/Persistence/Configurations/CartItemConfiguration.cs
- MBGold.Infrastructure/Persistence/Configurations/AiGenerationConfiguration.cs

**Zavisnosti:** T2.2, T2.3

**Acceptance Criteria:**
- DbContext ima DbSet svojstva za sve entitete
- Sve konfiguracije su primenjene (Property mapping, FK, constraints)
- Seed podaci sadržavaju 3 kategorije i 12-18 proizvoda
- Migracija se kreira bez greške
- Baza se može kreirati iz migracije

**Procenjeno Vreme:** 3h

**COPILOT PROMPT:**
```
Implementiraj Entity Framework Core DbContext i konfiguracije prema Tehničkoj specifikaciji sekciji 3 "DATABASE ŠEMA".

Kreiraj MBGoldDbContext.cs u MBGold.Infrastructure/Persistence/:
- OnConfiguring: konfiguruj SQL Server konekciju
- OnModelCreating: primeni sve konfiguracije i seed podatke
- DbSet<Product> Products
- DbSet<Category> Categories
- DbSet<Cart> Carts
- DbSet<CartItem> CartItems
- DbSet<AiGeneration> AiGenerations

Kreiraj Entity Type Configurations:

1. ProductConfiguration
   - Id: uniqueidentifier (PK)
   - Name: nvarchar(200), required
   - Description: nvarchar(max)
   - Price_Amount: decimal(18,2), required
   - Price_Currency: nvarchar(3), default 'RSD'
   - Material: int (enum), required
   - CategoryId: uniqueidentifier (FK)
   - Status: int (enum), required
   - StockQuantity: int, default 0, check >= 0
   - CreatedAt: datetime2, required
   - UpdatedAt: datetime2
   - FK: CategoryId -> Categories.Id
   - HasMany(p => p.Images) - complex type za Money i Images

2. CategoryConfiguration
   - Id: uniqueidentifier (PK)
   - Name: nvarchar(100), required, unique
   - Description: nvarchar(max)
   - HasMany(c => c.Products)

3. CartConfiguration
   - Id: uniqueidentifier (PK)
   - CreatedAt: datetime2, required
   - UpdatedAt: datetime2
   - HasMany(c => c.Items)

4. CartItemConfiguration
   - Id: uniqueidentifier (PK)
   - ProductId: uniqueidentifier (FK)
   - Quantity: int, required
   - UnitPrice_Amount: decimal(18,2), required
   - UnitPrice_Currency: nvarchar(3)
   - CartId: uniqueidentifier (FK)
   - FK: ProductId -> Products.Id
   - FK: CartId -> Carts.Id

5. AiGenerationConfiguration
   - Id: uniqueidentifier (PK)
   - UserImageUrl: nvarchar(max), required
   - JewelryImageUrl: nvarchar(max), required
   - GeneratedImageUrl: nvarchar(max), required
   - ModelName: nvarchar(200), required
   - CreatedAt: datetime2, required

Seed Podaci (HasData):
- 3 kategorije: Prstenje, Ogrlice, Narukvice
- 15-20 proizvoda: po 5 po kategoriji, različiti materijali (Gold, Silver, Platinum), cene od 5000-50000 RSD
- Primeri proizvoda:
  - "Prsten sa dijamantom" (Gold, 15000, Prstenje)
  - "Ogrlica od zlata" (Gold, 25000, Ogrlice)
  - "Srebrna narukvica" (Silver, 8000, Narukvice)

Kompleksni tipovi (Money, ImageUrl) trebaju biti value objects sa OwnedEntityType konfiguracijom.
```

---

### T3.2: Database Migrations
**ID:** T3.2  
**Naziv:** Kreiraj i primeni database migracije  
**Opis:** Generiši EF Core migracije i kreiraj inicijalnu bazu podataka sa seed podacima.

**Fajlovi:**
- MBGold.Infrastructure/Migrations/* (auto-generated)
- appsettings.json (connection string)

**Zavisnosti:** T3.1

**Acceptance Criteria:**
- `dotnet ef migrations add InitialCreate` je izvršena bez greške
- `dotnet ef database update` je uspešna
- Baza sadrži sve tabele sa ispravnim kolonama
- Seed podaci su u bazi
- Sve FK i constraints postoje

**Procenjeno Vreme:** 1h

**COPILOT PROMPT:**
```
Kreiraj i primeni Entity Framework Core migracije.

Koraci:
1. U MBGold.WebApi/appsettings.json dodaj connection string:
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MBGoldDb;Trusted_Connection=true;"
   }

2. U Program.cs (MBGold.WebApi) konfiguruj DbContext:
   builder.Services.AddDbContext<MBGoldDbContext>(options =>
     options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

3. Kreiraj migraciju:
   dotnet ef migrations add InitialCreate --project MBGold.Infrastructure --startup-project MBGold.WebApi

4. Primeni migraciju:
   dotnet ef database update --project MBGold.Infrastructure --startup-project MBGold.WebApi

Migracija bi trebala da kreira sve tabele, constraints, i seed podatke sa 3 kategorije i 15-20 proizvoda.
```

---

### [x] T3.3: Repository Implementacije
**ID:** T3.3  
**Naziv:** Implementiraj Repository klase  
**Opis:** Kreiraj konkretne implementacije repozitorijumsko za Product, Cart, i AiGeneration sa LINQ queryima za pretragu i filtriranje.

**Fajlovi:**
- MBGold.Infrastructure/Persistence/Repositories/GenericRepository.cs
- MBGold.Infrastructure/Persistence/Repositories/ProductRepository.cs
- MBGold.Infrastructure/Persistence/Repositories/CartRepository.cs
- MBGold.Infrastructure/Persistence/Repositories/AiGenerationRepository.cs

**Zavisnosti:** T2.4, T3.1, T3.2

**Acceptance Criteria:**
- ProductRepository.SearchAsync pronalazi proizvode po (text search u Name i Description)
- ProductRepository.FilterAsync primenjuje sve filtere (category, price range, material)
- CartRepository.GetByIdWithItemsAsync učitava stavke (Include)
- AiGenerationRepository.GetByUserAsync filtrira po korisniku
- LINQ queryji su optimizovani (AsNoTracking gde je moguće)

**Procenjeno Vreme:** 2.5h

**COPILOT PROMPT:**
```
Implementiraj Repository klase u MBGold.Infrastructure/Persistence/Repositories/.

1. GenericRepository.cs<T> - bazna implementacija IRepository<T>
   - async Task<T> GetByIdAsync(Guid id)
   - async Task<IEnumerable<T>> GetAllAsync()
   - async Task AddAsync(T entity)
   - async Task UpdateAsync(T entity)
   - async Task DeleteAsync(T entity)
   - async Task SaveChangesAsync()
   - Koristi DbContext za sve operacije

2. ProductRepository : GenericRepository<Product>, IProductRepository
   - async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
     * Koristi Include za relacione podatke
     * Filtrira po CategoryId
   
   - async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
     * Case-insensitive search u Name i Description
     * LINQ: .Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm))
   
   - async Task<IEnumerable<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice, Material? material)
     * Primenjuje sve prosleđene filtere
     * Category po nazivu (case-insensitive)
     * Price u opsegu minPrice-maxPrice
     * Material kao enum vrednost
     * Koristi AsNoTracking() za performanse

3. CartRepository : GenericRepository<Cart>, ICartRepository
   - async Task<Cart> GetByIdWithItemsAsync(Guid id)
     * Koristi Include(c => c.Items).ThenInclude(i => i.Product)
     * Učitava sve stavke i njihove proizvode u jednoj kuerijj

4. AiGenerationRepository : GenericRepository<AiGeneration>, IAiGenerationRepository
   - async Task<IEnumerable<AiGeneration>> GetByUserAsync(string userId)
     * Za sad filtrira po dummy userId ili sesiji

Sve klase trebaju da koriste dependency injection za DbContext.
```

---

## NEDELJA 4: Application Layer (CQRS)

### [x] T4.1: Product Queries (GetProducts, GetProduct)
**ID:** T4.1  
**Naziv:** Implementiraj Product CQRS Queries  
**Opis:** Kreiraj GetProductsQuery i GetProductQuery sa odgovarajućim Queryhandlers u Application sloju sa MediatR pattern-om. Uključi DTOs i mapiranje.

**Fajlovi:**
- MBGold.Application/Features/Products/Queries/GetProducts/GetProductsQuery.cs
- MBGold.Application/Features/Products/Queries/GetProducts/GetProductsQueryHandler.cs
- MBGold.Application/Features/Products/Queries/GetProducts/ProductDto.cs
- MBGold.Application/Features/Products/Queries/GetProduct/GetProductQuery.cs
- MBGold.Application/Features/Products/Queries/GetProduct/GetProductQueryHandler.cs
- MBGold.Application/Features/Products/Queries/GetProduct/ProductDetailDto.cs

**Zavisnosti:** T3.3

**Acceptance Criteria:**
- MediatR je instaliran u Application
- GetProductsQuery prima query params (search, category, minPrice, maxPrice, material, page, pageSize)
- Handler koristi IProductRepository za pretragu
- DTOs mapiraju Product entitet
- Paginacija je implementrana (page, pageSize, totalCount)
- Queryji se mogu izvršiti u Integration testovima

**Procenjeno Vreme:** 2.5h

**COPILOT PROMPT:**
```
Implementiraj CQRS Product Queries u MBGold.Application/Features/Products/Queries.

Koristi MediatR pattern sa async handlers.

1. GetProductsQuery.cs - IRequest<GetProductsQueryResult>
   Svojstva:
   - string? SearchTerm
   - string? Category
   - decimal? MinPrice
   - decimal? MaxPrice
   - Material? Material
   - int Page (default 1)
   - int PageSize (default 20)

2. GetProductsQueryHandler : IRequestHandler<GetProductsQuery, GetProductsQueryResult>
   - Injektuj IProductRepository
   - U Handle() metodu:
     * Ako je SearchTerm, pozovi repository.SearchAsync()
     * Ako su filteri, pozovi repository.FilterAsync()
     * Inače, pozovi repository.GetAllAsync()
     * Primeni paginaciju (Skip, Take)
     * Mapiranje ProductDto kolekcije
     * Vrati GetProductsQueryResult sa items, totalCount, page, pageSize

3. ProductDto
   - Id: Guid
   - Name: string
   - Description: string
   - Price: { Amount: decimal, Currency: string }
   - Material: string
   - Category: string
   - Images: string[]
   - Status: string
   - StockQuantity: int

4. GetProductsQueryResult
   - Items: IEnumerable<ProductDto>
   - TotalCount: int
   - Page: int
   - PageSize: int

5. GetProductQuery.cs - IRequest<ProductDetailDto>
   - Id: Guid

6. GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDetailDto>
   - Injektuj IProductRepository
   - Pronađi proizvod po ID-u
   - Ako ne postoji, baci exception ili vrati null
   - Mapiruj u ProductDetailDto

7. ProductDetailDto
   - Id: Guid
   - Name: string
   - Description: string
   - Price: { Amount: decimal, Currency: string }
   - Material: string
   - Category: string
   - Images: string[]
   - Status: string
   - StockQuantity: int
   - CreatedAt: DateTime
   - UpdatedAt: DateTime?

DTOs trebaju stringove umesto enum-a za lakšu serijalizaciju.
```

---

### [x] T4.2: Cart Commands (AddToCart, UpdateCartItem, RemoveFromCart)
**ID:** T4.2  
**Naziv:** Implementiraj Cart CQRS Commands  
**Opis:** Kreiraj tri komande sa handlerima: AddToCartCommand, UpdateCartItemCommand, RemoveFromCartCommand sa validacijom (quantity > 0, stock dostupnost, proizvod postoji).

**Fajlovi:**
- MBGold.Application/Features/Cart/Commands/AddToCart/AddToCartCommand.cs
- MBGold.Application/Features/Cart/Commands/AddToCart/AddToCartCommandHandler.cs
- MBGold.Application/Features/Cart/Commands/AddToCart/AddToCartCommandValidator.cs
- MBGold.Application/Features/Cart/Commands/UpdateCartItem/UpdateCartItemCommand.cs
- MBGold.Application/Features/Cart/Commands/UpdateCartItem/UpdateCartItemCommandHandler.cs
- MBGold.Application/Features/Cart/Commands/UpdateCartItem/UpdateCartItemCommandValidator.cs
- MBGold.Application/Features/Cart/Commands/RemoveFromCart/RemoveFromCartCommand.cs
- MBGold.Application/Features/Cart/Commands/RemoveFromCart/RemoveFromCartCommandHandler.cs

**Zavisnosti:** T3.3

**Acceptance Criteria:**
- AddToCart validira quantity > 0 i da proizvod postoji
- UpdateCartItem validira quantity > 0
- Svi commandji imaju FluentValidation validators
- Handlerji koriste ICartRepository i IProductRepository
- Sve operacije su async Task
- Validacione greške bacaju exception ili rezultat sa error kodom

**Procenjeno Vreme:** 3h

**COPILOT PROMPT:**
```
Implementiraj CQRS Cart Commands u MBGold.Application/Features/Cart/Commands/.

Koristi MediatR sa validators.

1. AddToCartCommand : IRequest
   - CartId: Guid (ili null ako se kreira nova korpa)
   - ProductId: Guid
   - Quantity: int

2. AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
   - RuleFor(x => x.ProductId).NotEmpty()
   - RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than 0")

3. AddToCartCommandHandler : IRequestHandler<AddToCartCommand>
   - Injektuj ICartRepository, IProductRepository
   - Pronađi proizvod, ako ne postoji baci ApplicationException
   - Proverio stock: ako je StockQuantity < Quantity, baci ConflictException sa kodom 409
   - Pronađi ili kreiraj Korpu sa CartId
   - Dodaj CartItem sa UnitPrice = product.Price
   - Sacuvaj u bazu (SaveChangesAsync)

4. UpdateCartItemCommand : IRequest
   - ItemId: Guid
   - Quantity: int

5. UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
   - RuleFor(x => x.ItemId).NotEmpty()
   - RuleFor(x => x.Quantity).GreaterThan(0)

6. UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand>
   - Pronađi CartItem po ItemId
   - Ako ne postoji, baci NotFoundException
   - Ažuriraj Quantity
   - SaveChangesAsync()

7. RemoveFromCartCommand : IRequest
   - ItemId: Guid

8. RemoveFromCartCommandHandler : IRequestHandler<RemoveFromCartCommand>
   - Pronađi CartItem
   - Ako ne postoji, baci NotFoundException
   - Obriši stavku
   - SaveChangesAsync()

Koristiti custom exception klase:
- ApplicationException(message)
- ConflictException(message, statusCode: 409)
- NotFoundException(message)
```

---

### T4.3: Cart Query & AI Commands Setup
**ID:** T4.3  
**Naziv:** Implementiraj GetCart Query i pripremanje AI Commands infrastrukture  
**Opis:** Kreiraj GetCartQuery handler sa CartDto, i postavi strukturu za AI Commands (GenerateAiImageCommand, DeleteAiGenerationCommand) sa handlerima koji će se implementirati u nedelji 5.

**Fajlovi:**
- MBGold.Application/Features/Cart/Queries/GetCart/GetCartQuery.cs
- MBGold.Application/Features/Cart/Queries/GetCart/GetCartQueryHandler.cs
- MBGold.Application/Features/Cart/Queries/GetCart/CartDto.cs
- MBGold.Application/Features/AiGenerations/Commands/GenerateAiImage/GenerateAiImageCommand.cs
- MBGold.Application/Features/AiGenerations/Commands/GenerateAiImage/GenerateAiImageCommandHandler.cs
- MBGold.Application/Features/AiGenerations/Commands/DeleteAiGeneration/DeleteAiGenerationCommand.cs
- MBGold.Application/Features/AiGenerations/Commands/DeleteAiGeneration/DeleteAiGenerationCommandHandler.cs

**Zavisnosti:** T4.2

**Status:** [x] Završeno

**Acceptance Criteria:**
- GetCartQuery pronalazi korpu po CartId i učitava sve stavke
- CartDto sadrži items saProductName, quantity, prices
- GenerateAiImageCommand ima struktura za userImageUrl, jewelryImageUrl, jewelryModel
- DeleteAiGenerationCommand ima Id
- Handlerji su stub-ovani (mogu biti prazni za sada)

**Procenjeno Vreme:** 2h

**COPILOT PROMPT:**
```
Implementiraj GetCart Query i stub-uj AI Commands.

1. GetCartQuery : IRequest<CartDto>
   - CartId: Guid

2. GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
   - Injektuj ICartRepository
   - Pronađi Cart sa CartId i učitaj sve Items sa Product podacima
   - Ako ne postoji, kreiraj novi (ili vrati praznu Korpu)
   - Mapiruj u CartDto

3. CartDto
   - Id: Guid
   - Items: List<CartItemDto>
     * Id: Guid
     * ProductId: Guid
     * ProductName: string
     * Quantity: int
     * UnitPrice: { Amount: decimal, Currency: string }
     * TotalPrice: { Amount: decimal, Currency: string } // calc: UnitPrice.Amount * Quantity
   - TotalAmount: { Amount: decimal, Currency: string } // suma svih TotalPrice

4. GenerateAiImageCommand : IRequest<GenerateAiImageResult>
   - UserImageUrl: string
   - JewelryImageUrl: string (slika nakita)
   - JewelryModel: string

5. GenerateAiImageCommandHandler : IRequestHandler<GenerateAiImageCommand, GenerateAiImageResult>
   - Za sada je stub - biće implementiran u T5.1
   - Throw NotImplementedException("Biće implementiran u nedelji 5")

6. DeleteAiGenerationCommand : IRequest
   - GenerationId: Guid

7. DeleteAiGenerationCommandHandler : IRequestHandler<DeleteAiGenerationCommand>
   - Za sada je stub - biće implementiran u T5.1
   - Throw NotImplementedException("Biće implementiran u nedelji 5")

Struktura trebala bi da bude sprema za integraciju sa OpenAI API-jem.
```

---

## NEDELJA 5: Web API Controllers & AI Integration

### [x] T5.1: ProductsController & CartController
**ID:** T5.1  
**Naziv:** Implementiraj REST kontrolere za Products i Cart  
**Opis:** Kreiraj ProductsController sa GET /api/products i GET /api/products/{id}, i CartController sa GET, POST, PUT, DELETE end-pointima koji pozivaju odgovarajuće CQRS handlere.

**Fajlovi:**
- MBGold.WebApi/Controllers/ProductsController.cs
- MBGold.WebApi/Controllers/CartController.cs

**Zavisnosti:** T4.1, T4.2, T4.3

**Acceptance Criteria:**
- ProductsController ima GET /api/products sa query params
- GET /api/products/{id} vraća 200 ili 404
- CartController ima GET /api/cart, POST /api/cart/items, PUT /api/cart/items/{itemId}, DELETE /api/cart/items/{itemId}
- Svi endpoint-i koriste IMediator za slanje komandi/upita
- JSON response sadrži data i error detalje
- FluentValidation greške vraćaju 400 sa error message-ama

**Procenjeno Vreme:** 2.5h

**COPILOT PROMPT:**
```
Implementiraj REST kontrolere u MBGold.WebApi/Controllers/.

Koristiti Minimal APIs ili ControllerBase sa [ApiController] atributom.

ProductsController : ControllerBase
- [HttpGet("/api/products")]
  Query params: search, category, minPrice, maxPrice, material, page, pageSize
  Pošalji GetProductsQuery preko MediatR
  Vrati 200 sa GetProductsQueryResult

- [HttpGet("/api/products/{id}")]
  Identifikuj Product po ID-u
  Pošalji GetProductQuery preko MediatR
  Vrati 200 sa ProductDetailDto ili 404

CartController : ControllerBase
- [HttpGet("/api/cart/{cartId}")]
  Pošalji GetCartQuery sa CartId
  Vrati 200 sa CartDto

- [HttpPost("/api/cart/items")]
  Body: { "cartId": "guid", "productId": "guid", "quantity": 1 }
  Pošalji AddToCartCommand
  Vrati 201 Created ili 400/409 sa error

- [HttpPut("/api/cart/items/{itemId}")]
  Body: { "quantity": 3 }
  Pošalji UpdateCartItemCommand
  Vrati 204 No Content ili 404/400

- [HttpDelete("/api/cart/items/{itemId}")]
  Pošalji RemoveFromCartCommand
  Vrati 204 No Content ili 404

Svi kontroleri trebaju:
- [Produces("application/json")]
- try-catch sa proper error responses
- Korišćenje MediatR.IMediator dependency injection-a

Error response format (prema spec 2.3):
{
  "type": "https://tools.ietf.org/html/rfc7231...",
  "title": "Bad Request",
  "status": 400,
  "detail": "Validation failed",
  "errors": { "quantity": ["Must be greater than 0"] }
}
```

---

### [x] T5.2: Replicate FLUX AI Service Implementacija
**ID:** T5.2  
**Naziv:** Implementiraj Replicate FLUX servis  
**Opis:** Kreiraj AiService klasu koja poziva Replicate FLUX-2-Pro API za kombinovanje korisnikove slike i slike nakita, sa retry logikom, fallback strategijom, i error handling-om prema specifikaciji 5.

**Fajlovi:**
- MBGold.Infrastructure/Services/AiService.cs
- MBGold.Infrastructure/Services/ReplicateApiClient.cs (helper)
- appsettings.json (Replicate token i Cloudinary podešavanja za lokalni rad)

**Zavisnosti:** T5.1

**Acceptance Criteria:**
- AiService.GenerateJewelryImageAsync(userImageUrl, jewelryImageUrl, jewelryModel) poziva Replicate FLUX-2-Pro API
- Request koristi FLUX šemu sa promptom i `input_images`
- Implementiran je retry mehanizam (3 pokušaja sa exponential backoff)
- Fallback: ako API fail-uje, vraća default fallback URL
- Error handling za 400 (invalid images), 429 (quota), 500 (AI error)
- Replicate token i Cloudinary podešavanja se učitavaju iz appsettings.json / appsettings.Development.json za lokalni rad

**Procenjeno Vreme:** 3.5h

**COPILOT PROMPT:**
```
Implementiraj Replicate FLUX-2-Pro servis prema Tehničkoj specifikaciji sekciji 5 "AI INTEGRACIJA".

AiService.cs : IAiService
- Injektuj ReplicateApiClient, IConfiguration, ILogger
- Metoda: async Task<string> GenerateJewelryImageAsync(string userImageUrl, string jewelryImageUrl, string jewelryModel)

Implementacija:
1. Konstruiši prompt za try-on kombinovanje korisnikove slike i slike nakita.

2. Kreiraj Replicate request body za model black-forest-labs/flux-2-pro:
    {
       "input": {
          "prompt": prompt,
          "input_images": [userImageUrl, jewelryImageUrl],
          "resolution": "1 MP",
          "aspect_ratio": "1:1",
          "output_format": "webp",
          "output_quality": 80,
          "safety_tolerance": 2
       }
    }

3. Retry mehanizam (max 3 pokušaja) sa exponential backoff:
    - 429: retry
    - 400/500: fallback URL
    - network error: retry

4. Ako prediction vrati generated image URL, sačuvaj je u Cloudinary i vrati Cloudinary secure URL.

5. Ako sve fail-uje, vrati default fallback URL.
```
4. GetFallbackImage(): string
   - Vrati predefinjenu default sliku URL ako sve fails
   - npr: "https://via.placeholder.com/1024x1024?text=AI+Try-On+Unavailable"

5. Konstante:
   - private const string OPENAI_API_BASE = "https://api.openai.com/v1";
   - private const string OPENAI_MODEL = "dall-e-3";
   - private const int MAX_RETRIES = 3;
   - private const int INITIAL_RETRY_DELAY_MS = 1000;

Tipa za deserijalizaciju:
- OpenAiImageResponse: Data: OpenAiImage[]
- OpenAiImage: Url: string
```

---

### [x] T5.3: AiController & GenerateAiImage Command Handler
**ID:** T5.3  
**Naziv:** Implementiraj AI Controller i GenerateAiImage handler  
**Opis:** Kreiraj AiController sa POST /api/ai/generate i GET /api/ai/generations, implementiraj GenerateAiImageCommandHandler koji čuva rezultate u IAiGenerationRepository, i DeleteAiGenerationCommandHandler.

**Fajlovi:**
- MBGold.WebApi/Controllers/AiController.cs
- MBGold.Application/Features/AiGenerations/Commands/GenerateAiImage/GenerateAiImageCommandHandler.cs (finish impl)
- MBGold.Application/Features/AiGenerations/Commands/DeleteAiGeneration/DeleteAiGenerationCommandHandler.cs (finish impl)
- MBGold.Application/Features/AiGenerations/Queries/GetAiGenerations/GetAiGenerationsQuery.cs
- MBGold.Application/Features/AiGenerations/Queries/GetAiGenerations/GetAiGenerationsQueryHandler.cs
- MBGold.Application/Features/AiGenerations/Queries/GetAiGenerations/AiGenerationDto.cs

**Zavisnosti:** T5.2

**Acceptance Criteria:**
- GenerateAiImageCommandHandler koristi IAiService.GenerateJewelryImageAsync()
- Kreiraj AiGeneration entitet sa userImageUrl, jewelryImageUrl, generatedImageUrl
- Sačuva u bazu preko IAiGenerationRepository
- AiController ima POST /api/ai/generate (vraća 200 sa generatedImageUrl i id)
- AiController ima GET /api/ai/generations (vraća listu)
- AiController ima DELETE /api/ai/generations/{id} (vraća 204)
- Svi error-i su pravilno hendlovani (400 za invalid images, 500 za AI failure)

**Procenjeno Vreme:** 2.5h

**COPILOT PROMPT:**
```
Završi implementaciju AI Controller-a i Command HandlersIde:

AiController : ControllerBase
- [HttpPost("/api/ai/generate")]
  Body: { "userImageUrl": "url", "jewelryImageUrl": "url", "jewelryModel": "prsten-model-1" }
  Pošalji GenerateAiImageCommand
  Vrati 200 sa { "generatedImageUrl": "url", "id": "guid" } ili 400/500

- [HttpGet("/api/ai/generations")]
  Pošalji GetAiGenerationsQuery
  Vrati 200 sa listom AiGenerationDto objekata

- [HttpDelete("/api/ai/generations/{id}")]
  Pošalji DeleteAiGenerationCommand
  Vrati 204 No Content ili 404

GenerateAiImageCommand Kompletna implementacija:
- Injektuj IAiService, IAiGenerationRepository, ILogger
- Validuj da su obe slike dostupne (logička validacija)
- Pozovi await _aiService.GenerateJewelryImageAsync()
- Kreiraj AiGeneration sa:
  * UserImageUrl = command.UserImageUrl
  * JewelryImageUrl = command.JewelryImageUrl
  * GeneratedImageUrl = rezultat iz AI servisa
  * ModelName = command.JewelryModel
  * CreatedAt = DateTime.UtcNow
- SaveAsync u repozitorijumu
- Vrati GenerateAiImageResult: { GeneratedImageUrl: string, Id: Guid }

GetAiGenerations Query/Handler:
- Pronađi sve AiGenerations
- Mapiruj u AiGenerationDto kolekciju
- AiGenerationDto: Id, UserImageUrl, JewelryImageUrl, GeneratedImageUrl, ModelName, CreatedAt

DeleteAiGeneration Handler:
- Pronađi AiGeneration po ID-u
- Ako ne postoji, vrati 404
- Obriši iz repozitorijuma
- SaveAsync

Svi API responseji trebaju da slede format iz Spec sekcije 2 "API SPECIFIKACIJA".
```

---

## NEDELJA 6: Frontend Setup & Integration

### [x] T6.1: Frontend Project Setup (Next.js, TypeScript, Tailwind)
**ID:** T6.1  
**Naziv:** Kreiraj Next.js frontend sa TypeScript i Tailwind CSS  
**Opis:** Postavi Next.js projekat sa App Router, TypeScript, Tailwind CSS, React Query, Axios i ostalim potrebnim bibliotekama.

**Fajlovi:**
- Frontend root: next.config.js, tsconfig.json, tailwind.config.js, package.json
- src/app/ folder struktura
- .env.local

**Zavisnosti:** Nema (može paralelno sa T5.1)

**Acceptance Criteria:**
- Next.js projekat je kreiran sa `create-next-app`
- TypeScript je konfiguriran
- Tailwind CSS je instaliran
- React Query (TanStack Query) je instaliran
- Axios je instaliran
- Folder struktura iz spec 4.1 je kreirana
- `npm run dev` pokreće dev server na localhost:3000

**Procenjeno Vreme:** 1.5h

**COPILOT PROMPT:**
```
Kreiraj Next.js frontend projekat prema Tehničkoj specifikaciji sekciji 4 "FRONTEND STRUKTURA".

Koraci:
1. Kreiraj Next.js projekat sa TypeScript:
   npx create-next-app@latest mbgold-frontend --typescript --eslint --tailwind

2. Instaliraj dodatne pakete:
   npm install axios @tanstack/react-query zustand

3. Konfiguracija TypeScript (tsconfig.json):
   - "strict": true
   - "lib": ["ES2020", "DOM", "DOM.Iterable"]
   - "@/*": ["./src/*"] (path alias)

4. Konfiguracija tailwind.config.js:
   - Primeni custom boje MB-Gold tema ako postoji

5. Kreiraj folder strukturu u src/:
   ├── app/
   │   ├── catalog/
   │   │   ├── page.tsx
   │   │   └── [id]/page.tsx
   │   ├── cart/
   │   │   └── page.tsx
   │   ├── ai-try-on/
   │   │   └── page.tsx
   │   ├── ai-history/
   │   │   └── page.tsx
   │   ├── layout.tsx
   │   └── page.tsx (home)
   ├── components/
   │   ├── ui/ (Button, Input, Modal, Card)
   │   ├── ProductCard.tsx
   │   ├── ProductGrid.tsx
   │   ├── CartItem.tsx
   │   ├── AiUploadModal.tsx
   │   └── Header.tsx
   ├── services/
   ├── hooks/
   ├── types/
   ├── contexts/
   └── utils/

6. Kreiraj .env.local:
   NEXT_PUBLIC_API_URL=http://localhost:5000/api

7. Testiraj: npm run dev i otvori http://localhost:3000
```

---

### [x] T6.2: TypeScript Types & API Services
**ID:** T6.2  
**Naziv:** Implementiraj TypeScript interfejse i API servis funkcije  
**Opis:** Kreiraj sve TypeScript type-ove iz spec 4.2, axios instancu u services/api.ts, i servis funkcije (productService, cartService, aiService).

**Fajlovi:**
- src/types/product.ts
- src/types/cart.ts
- src/types/ai.ts
- src/services/api.ts
- src/services/productService.ts
- src/services/cartService.ts
- src/services/aiService.ts

**Zavisnosti:** T6.1

**Acceptance Criteria:**
- Svi TypeScript interfejsi iz spec 4.2 su definisani
- api.ts kreira axios instancu sa NEXT_PUBLIC_API_URL
- productService ima getProducts() i getProduct(id)
- cartService ima getCart(), addToCart(), updateCartItem(), removeFromCart()
- aiService ima generateAiImage(), getAiGenerations(), deleteAiGeneration()
- Svi metodi su async i tipovani sa proper return tipovima
- Greške su pravilno hendlovane

**Procenjeno Vreme:** 1.5h

**COPILOT PROMPT:**
```
Implementiraj TypeScript tipove i API servis funkcije prema Tehničkoj specifikaciji sekciji 4.2, 4.3, 4.4.

src/types/product.ts:
- interface Product
- interface Money
- enum Material
- enum ProductStatus

src/types/cart.ts:
- interface Cart
- interface CartItem

src/types/ai.ts:
- interface AiGeneration
- interface GenerateAiRequest

src/services/api.ts:
- import axios from 'axios'
- const api = axios.create({
    baseURL: process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000'
  })
- export default api
- Dodaj error interceptor

src/services/productService.ts:
- getProducts(params?: { search?: string; category?: string; minPrice?: number; maxPrice?: number; material?: string; page?: number; pageSize?: number }): Promise<{ items: Product[]; totalCount: number }>
  * Poziva GET /api/products sa query params
- getProduct(id: string): Promise<Product>
  * Poziva GET /api/products/{id}
- Koristi api.get(), api.post() iz axios instance

src/services/cartService.ts:
- getCart(): Promise<Cart>
- addToCart(productId: string, quantity: number): Promise<void>
- updateCartItem(itemId: string, quantity: number): Promise<void>
- removeFromCart(itemId: string): Promise<void>

src/services/aiService.ts:
- generateAiImage(request: GenerateAiRequest): Promise<{ generatedImageUrl: string; id: string }>
  * POST /api/ai/generate
- getAiGenerations(): Promise<AiGeneration[]>
  * GET /api/ai/generations
- deleteAiGeneration(id: string): Promise<void>
  * DELETE /api/ai/generations/{id}

Sve funkcije trebaju error handling sa try-catch ili .catch() chaining.
```

---

### [x] T6.3: Layout, Header Komponenta i Routing
**ID:** T6.3  
**Naziv:** Kreiraj Root Layout i Header komponentu sa Navigation  
**Opis:** Implementiraj src/app/layout.tsx sa global styling-om, Header komponentu sa navigation link-ovima ka Catalog, Cart, i AI sekcijama, i Root page.

**Fajlovi:**
- src/app/layout.tsx
- src/components/Header.tsx
- src/app/page.tsx
- src/app/globals.css (Tailwind konfiguracija)

**Zavisnosti:** T6.2

**Acceptance Criteria:**
- Root layout koristi Next.js App Router
- Header ima logo MB-Gold
- Navigation linkovi su funkcionalni (Link komponente ka /catalog, /cart, /ai-try-on, /ai-history)
- Global styling je primenjeno (background, font)
- Mobile responsive design
- Tailwind CSS je korišćen za sve stilove

**Procenjeno Vreme:** 1.5h

**COPILOT PROMPT:**
```
Implementiraj Root Layout i Header komponentu.

src/app/layout.tsx:
- RootLayout component koji wraps sve strane
- Metadata: title, description
- Importuj Tailwind CSS
- Struktura:
  * <Header />
  * {children}
  * <Footer /> (minimalan)
- Font: Trebam preporuke za font (npr. Poppins, Inter)

src/components/Header.tsx:
- FC komponenta (Functional Component)
- Logo/Brand MB-Gold
- Navigation meni sa Link komponentama:
  * / (Home)
  * /catalog (Katalog)
  * /cart (Korpa sa badge brojem stavki)
  * /ai-try-on (AI Isprobavanje)
  * /ai-history (Istorija)
- Tailwind klasama: sticky navbar, shadow, responsive design
- Mobile meni sa hamburger ikonom (mobile first)

src/app/page.tsx:
- Home/Landing page
- Hero sekcija sa slikom i CTA dugmetom "Idite u katalog"
- Feature highlights: Katalog, AI Try-On, Brza dostava

src/app/globals.css:
- Tailwind imports
- Custom boje MB-Gold
- Global font setup
```

---

### [x] T6.4: Catalog Page & Product Components
**ID:** T6.4  
**Naziv:** Kreiraj Catalog stranicu sa ProductGrid komponentom  
**Opis:** Implementiraj src/app/catalog/page.tsx sa produktima, filterima, pretragom i paginacijom. Kreiraj ProductCard i ProductGrid komponente.

**Fajlovi:**
- src/app/catalog/page.tsx
- src/components/ProductCard.tsx
- src/components/ProductGrid.tsx
- src/components/ProductFilter.tsx (filter form)
- src/hooks/useProducts.ts (custom hook sa React Query)

**Zavisnosti:** T6.3, backend mora biti dostupan (T5.1)

**Acceptance Criteria:**
- Katalog učitava proizvode iz GET /api/products
- ProductGrid prikazuje proizvode u grid layoutu
- ProductCard pokazuje sliku, naziv, cenu, materijal, dugme "Dodaj u korpu"
- Filteri: po kategoriji, ceni, materijalu
- Search funkcionalan
- Paginacija (Prethodna/Sledeća stranica)
- Loading state tokom učitavanja
- React Query kešira podatke

**Procenjeno Vreme:** 3h

**COPILOT PROMPT:**
```
Implementiraj Catalog page sa produktima.

src/hooks/useProducts.ts:
- Custom React Query hook
- useQuery('products', () => productService.getProducts(params), { staleTime: 5 * 60 * 1000 })
- Interface: UseProductsParams, UseProductsResult

src/components/ProductFilter.tsx:
- Form za filtere: category, minPrice, maxPrice, material
- onChange handler koji ažurira URL search params ili store state
- Tailwind styling

src/components/ProductCard.tsx:
- Props: product: Product
- Prikazuje:
  * Sliku (Image Next.js komponenta sa width=300, height=300)
  * Naziv
  * Cena (sa RSD valutom)
  * Materijal
  * Status (razlika ako je OutOfStock)
- Dugme "Dodaj u korpu" (ako je Available)
- onClick navigira ka product detail ili dodaj direktno

src/components/ProductGrid.tsx:
- Props: products: Product[], isLoading: boolean
- Prikazuje grid od ProductCard komponenti (grid-cols-1 lg:grid-cols-3)
- Skeleton loaders tokom učitavanja

src/app/catalog/page.tsx:
- 'use client' (Client Component jer koristi hooks)
- useState za filtere
- useProducts hook sa filter parametrima
- <ProductFilter /> forma
- <ProductGrid /> sa produktima
- Pagination dugmadi (prev, next sa disabled state)
- SEO: Head sa title "Katalog | MB-Gold"

Filteri trebaju biti u URL search params (useRouter, useSearchParams iz next/navigation).
```

---

### [x] T6.5: Cart Page & AI Try-On Page (Stub)
**ID:** T6.5  
**Naziv:** Kreiraj Cart stranicu i stub za AI Try-On  
**Opis:** Implementiraj src/app/cart/page.tsx sa prikazom stavki, mogućnošću za promenu količine i brisanje. Kreiraj stub za AI Try-On za nedelju 7.

**Fajlovi:**
- src/app/cart/page.tsx
- src/components/CartItem.tsx
- src/hooks/useCart.ts
- src/app/ai-try-on/page.tsx (stub)
- src/app/ai-history/page.tsx (stub)

**Zavisnosti:** T6.4

**Acceptance Criteria:**
- Cart stranica učitava podatke iz GET /api/cart
- CartItem komponenta prikazuje proizvod, količinu, cenu
- Dugmadi +/- za promenu količine
- Dugme "Ukloni" obriše stavku
- Prikazana je ukupna cena korpe
- Prazna korpa pokazuje poruku i dugme "Nastavite kupovinu"
- AI Try-On i AI History stranice su stub-ovane (biće T7.1 i T7.2)

**Procenjeno Vreme:** 2h

**COPILOT PROMPT:**
```
Implementiraj Cart Page.

src/hooks/useCart.ts:
- Custom hook sa React Query
- useQuery('cart', () => cartService.getCart())
- useMutation za addToCart, updateCartItem, removeFromCart

src/components/CartItem.tsx:
- Props: item: CartItem
- Prikazuje:
  * Sliku proizvoda
  * Naziv i materijal
  * UnitPrice
  * Quantity sa +/- dugmadima
  * TotalPrice = UnitPrice * Quantity
  * Dugme "Ukloni"
- onClick handlers pozivaju mutations

src/app/cart/page.tsx:
- 'use client'
- Učitaj corpu sa useCart hook-om
- Ako je prazna, prikaži "Korpa je prazna" sa button-om "Nastavite kupovinu"
- Prikaži CartItem komponente za svaku stavku
- Prikaži summary: TotalAmount, PDV napomena
- Dugme "Nastavi kupovinu" (Link na /catalog)
- Dugme "Idi na plaćanje" (za sad samo placeholder)

src/app/ai-try-on/page.tsx:
- 'use client'
- Prikaži "AI Try-On - Dolazi uskoro" poruhu (stub za T7.1)
- Placeholder layout

src/app/ai-history/page.tsx:
- 'use client'
- Prikaži "Istorija AI Generacija - Dolazi uskoro" poruku (stub za T7.2)
- Placeholder layout
```

---

## Rezime Implementation Plana

**Ukupno taskova:** 27  
**Ukupno procenjeno vreme:** ~65-70 sati  
**Godišnje vreme (5 dana rada):** ~13-14 dana  

### Raspodela po nedeldjama:
- **Nedelja 2:** Backend osnova (3 taskova, 6.5h)
- **Nedelja 3:** Database (3 taskova, 6.5h)
- **Nedelja 4:** CQRS queries i commands (3 taskova, 7.5h)
- **Nedelja 5:** Web API & AI (3 taskova, 8.5h)
- **Nedelja 6:** Frontend (5 taskova, 9.5h)

### Čekovi kvaliteta:
- Svaki task ima acceptance criteria
- Taskovi su atomični (jedan commit po tasku)
- Zavisnosti su jasno označene
- COPILOT PROMPT za svaki task je detaljan i specifičan

---

## ✅ Checklista taskova
- [x] T2.1: Setup Solution Structure (.NET 8)
- [x] T2.2: Domain Models - Entiteti
- [x] T2.3: Domain Enums
- [x] T2.4: Repository Interfejsi
- [x] T3.1: EF Core DbContext & Configurations
- [x] T3.2: Database Migrations
- [x] T3.3: Repository Implementacije
- [x] T4.1: Product Queries (GetProducts, GetProduct)
- [x] T4.2: Cart Commands (AddToCart, UpdateCartItem, RemoveFromCart)
- [x] T4.3: Cart Query & AI Commands Setup
- [x] T5.1: ProductsController & CartController
- [x] T5.2: Replicate FLUX AI Service Implementacija
- [x] T5.3: AiController & GenerateAiImage Command Handler
- [x] T6.1: Frontend Project Setup (Next.js, TypeScript, Tailwind)
- [x] T6.2: TypeScript Types & API Services
- [x] T6.3: Layout, Header Komponenta i Routing
- [x] T6.4: Catalog Page & Product Components
- [x] T6.5: Cart Page & AI Try-On Page (Stub)

> Koristi ovu checklistu za praćenje statusa. Kada je task završen, zamenite [ ] sa [x].
