# Tehnička Specifikacija za Online Zlataru MB-Gold

Ova specifikacija opisuje tehničke detalje implementacije web aplikacije za online zlataru MB-Gold na osnovu funkcionalne specifikacije. Specifikacija definiše arhitekturu, strukture podataka, API interfejse i integracije bez konkretnih implementacija koda. Koristi se .NET 8 Clean Architecture za backend, React/TypeScript za frontend, SQL Server za bazu podataka i OpenAI za AI integraciju.

## 1. BACKEND ARHITEKTURA

### Solution Struktura (.NET 8 Clean Architecture)

Solution se sastoji od sledećih projekata, po uzoru na [jasontaylordev/CleanArchitecture](https://github.com/jasontaylordev/CleanArchitecture):

- **MBGold.Domain**: Sadrži core business logiku, entitete, value objekte, enum-e i interfejse.
- **MBGold.Application**: Sadrži use case-ove, komande, upite, DTO-ove i interfejse servisa.
- **MBGold.Infrastructure**: Sadrži implementacije repozitorijuma, eksterne servise (npr. AI), konfiguraciju baze i dependency injection.
- **MBGold.WebApi**: ASP.NET Core Web API projekat sa kontrolerima, middleware-om i konfiguracijom.

#### Detaljna Struktura Foldera i Fajlova

**MBGold.Domain/**
- Entities/
  - Product.cs - entitet proizvoda
  - Category.cs - entitet kategorije
  - Cart.cs - entitet korpe
  - CartItem.cs - entitet stavke korpe
  - AiGeneration.cs - entitet AI generacije
- Enums/
  - ProductStatus.cs - enum statusa proizvoda
  - Material.cs - enum materijala
- ValueObjects/
  - Money.cs - value object za novac
  - ImageUrl.cs - value object za URL slike
- Interfaces/
  - IRepository.cs - generički interfejs repozitorijuma
  - IProductRepository.cs - interfejs za repozitorijum proizvoda
  - ICartRepository.cs - interfejs za repozitorijum korpe
  - IAiGenerationRepository.cs - interfejs za repozitorijum AI generacija
  - IAiService.cs - interfejs za AI servis

**MBGold.Application/**
- Features/
  - Products/
    - Queries/
      - GetProducts/ - upit za dobijanje liste proizvoda
      - GetProduct/ - upit za dobijanje detalja proizvoda
    - Commands/
      - CreateProduct/ - komanda za kreiranje proizvoda
  - Cart/
    - Queries/
      - GetCart/ - upit za dobijanje korpe
    - Commands/
      - AddToCart/ - komanda za dodavanje u korpu
      - UpdateCartItem/ - komanda za ažuriranje stavke korpe
      - RemoveFromCart/ - komanda za uklanjanje iz korpe
  - AiGenerations/
    - Queries/
      - GetAiGenerations/ - upit za dobijanje istorije generacija
    - Commands/
      - GenerateAiImage/ - komanda za generisanje AI slike
      - DeleteAiGeneration/ - komanda za brisanje generacije
- Interfaces/
  - IProductService.cs - interfejs servisa proizvoda
  - ICartService.cs - interfejs servisa korpe
  - IAiService.cs - interfejs AI servisa
- Common/
  - Behaviors/ - pipeline behaviors (validacija, logging)
  - Exceptions/ - custom exception klase
  - Models/ - zajednički modeli (Result pattern)

**MBGold.Infrastructure/**
- Persistence/
  - Configurations/ - Entity Framework konfiguracije
  - Repositories/ - implementacije repozitorijuma
  - MBGoldDbContext.cs - database context
- Services/
  - AiService.cs - implementacija AI servisa
- DependencyInjection.cs - registracija servisa

**MBGold.WebApi/**
- Controllers/
  - ProductsController.cs - kontroler za proizvode
  - CartController.cs - kontroler za korpu
  - AiController.cs - kontroler za AI funkcionalnosti
- Middleware/
  - ExceptionMiddleware.cs - middleware za rukovanje greškama
- Program.cs - konfiguracija aplikacije
- appsettings.json - konfiguracione postavke

### Domain Modeli (Entiteti, Enumi)

**Product entitet:**
- Id: Guid, primarni ključ
- Name: string, naziv proizvoda
- Description: string, opis proizvoda
- Price: Money, cena proizvoda
- Material: Material enum, materijal
- Category: Category, navigaciono svojstvo
- CategoryId: Guid, strani ključ ka kategoriji
- Images: List<ImageUrl>, lista URL-ova slika
- Status: ProductStatus enum, status proizvoda
- StockQuantity: int, količina na zalihama
- CreatedAt: DateTime, vreme kreiranja
- UpdatedAt: DateTime?, vreme poslednjeg ažuriranja

**Category entitet:**
- Id: Guid, primarni ključ
- Name: string, naziv kategorije
- Description: string, opis kategorije
- Products: List<Product>, navigaciono svojstvo ka proizvodima

**Cart entitet:**
- Id: Guid, primarni ključ
- Items: List<CartItem>, stavke korpe
- CreatedAt: DateTime, vreme kreiranja
- UpdatedAt: DateTime?, vreme poslednjeg ažuriranja

**CartItem entitet:**
- Id: Guid, primarni ključ
- ProductId: Guid, strani ključ ka proizvodu
- Product: Product, navigaciono svojstvo
- Quantity: int, količina
- UnitPrice: Money, jedinična cena
- CartId: Guid, strani ključ ka korpi
- Cart: Cart, navigaciono svojstvo

**AiGeneration entitet:**
- Id: Guid, primarni ključ
- UserImageUrl: string, URL korisnikove slike
- ModelImageUrl: string, URL slike modela nakita
- GeneratedImageUrl: string, URL generisane slike
- ModelName: string, naziv modela nakita
- CreatedAt: DateTime, vreme kreiranja

**ProductStatus enum:**
- Available - dostupan
- OutOfStock - rasprodat
- Discontinued - povučen

**Material enum:**
- Gold - zlato
- Silver - srebro
- Platinum - platina

**Money value object:**
- Amount: decimal, iznos
- Currency: string, valuta (podrazumevano "RSD")

**ImageUrl value object:**
- Url: string, URL slike

### Interfejsi Servisa i Repozitorijuma

**IProductRepository interfejs:**
- Nasleđuje IRepository<Product>
- GetByCategoryAsync(Guid categoryId): Task<IEnumerable<Product>>
- SearchAsync(string searchTerm): Task<IEnumerable<Product>>
- FilterAsync(string category, decimal? minPrice, decimal? maxPrice, Material? material): Task<IEnumerable<Product>>

**ICartRepository interfejs:**
- Nasleđuje IRepository<Cart>
- GetByIdWithItemsAsync(Guid id): Task<Cart>

**IAiGenerationRepository interfejs:**
- Nasleđuje IRepository<AiGeneration>
- GetByUserAsync(string userId): Task<IEnumerable<AiGeneration>>

**IAiService interfejs:**
- GenerateJewelryImageAsync(string userImageUrl, string jewelryImageUrl, string jewelryModel): Task<string>

**IProductService interfejs:**
- GetProductsAsync(): Task<IEnumerable<ProductDto>>
- GetProductAsync(Guid id): Task<ProductDetailDto>

### Dependency Injection Registracija

U Program.cs projektu MBGold.WebApi registrovati:
- Scoped servise: IProductRepository -> ProductRepository, ICartRepository -> CartRepository, IAiGenerationRepository -> AiGenerationRepository, IAiService -> AiService, IProductService -> ProductService

U DependencyInjection.cs projektu MBGold.Infrastructure registrovati:
- DbContext: MBGoldDbContext sa SQL Server konekcijom
- Scoped repozitorijume i servise

## 2. API SPECIFIKACIJA

### Endpoints

#### Products

**GET /api/products**
- Opis: Dobavi listu proizvoda sa opcionalnim filterima.
- Query Params: search, category, minPrice, maxPrice, material, sortBy, page, pageSize
- Response: 200 OK
  ```json
  {
    "items": [
      {
        "id": "guid",
        "name": "Prsten sa dijamantom",
        "price": { "amount": 15000, "currency": "RSD" },
        "material": "Gold",
        "category": "Prstenje",
        "images": ["url1", "url2"],
        "status": "Available",
        "stockQuantity": 10
      }
    ],
    "totalCount": 100,
    "page": 1,
    "pageSize": 20
  }
  ```
- Error: 400 Bad Request (nevalidni parametri)

**GET /api/products/{id}**
- Opis: Dobavi detalje proizvoda.
- Response: 200 OK
  ```json
  {
    "id": "guid",
    "name": "Prsten sa dijamantom",
    "description": "Detaljan opis...",
    "price": { "amount": 15000, "currency": "RSD" },
    "material": "Gold",
    "category": "Prstenje",
    "images": ["url1", "url2"],
    "status": "Available",
    "stockQuantity": 10
  }
  ```
- Error: 404 Not Found

#### Cart

**GET /api/cart**
- Opis: Dobavi korpu (pretpostavlja se jedna korpa po sesiji).
- Response: 200 OK
  ```json
  {
    "id": "guid",
    "items": [
      {
        "id": "guid",
        "productId": "guid",
        "productName": "Prsten",
        "quantity": 2,
        "unitPrice": { "amount": 15000, "currency": "RSD" },
        "totalPrice": { "amount": 30000, "currency": "RSD" }
      }
    ],
    "totalAmount": { "amount": 30000, "currency": "RSD" }
  }
  ```

**POST /api/cart/items**
- Opis: Dodaj stavku u korpu.
- Request:
  ```json
  {
    "productId": "guid",
    "quantity": 1
  }
  ```
- Response: 201 Created
- Validation: quantity > 0, product exists, stock available
- Error: 400 Bad Request (validation), 409 Conflict (insufficient stock)

**PUT /api/cart/items/{itemId}**
- Opis: Ažuriraj količinu stavke.
- Request:
  ```json
  {
    "quantity": 3
  }
  ```
- Response: 204 No Content
- Error: 404 Not Found, 400 Bad Request

**DELETE /api/cart/items/{itemId}**
- Opis: Ukloni stavku iz korpe.
- Response: 204 No Content
- Error: 404 Not Found

#### AI

**POST /api/ai/generate**
- Opis: Generiši AI sliku spajanjem slike korisnika i slike nakita.
- Request:
  ```json
  {
    "userImageUrl": "url",
    "jewelryImageUrl": "url",
    "jewelryModel": "prsten-model-1"
  }
  ```
- Response: 200 OK
  ```json
  {
    "generatedImageUrl": "url",
    "id": "guid"
  }
  ```
- Error: 400 Bad Request (invalid images), 500 Internal Server Error (AI failure)

**GET /api/ai/generations**
- Opis: Dobavi istoriju generacija.
- Response: 200 OK
  ```json
  {
    "items": [
      {
        "id": "guid",
        "userImageUrl": "url",
        "generatedImageUrl": "url",
        "modelName": "prsten-model-1",
        "createdAt": "2023-01-01T00:00:00Z"
      }
    ]
  }
  ```

**DELETE /api/ai/generations/{id}**
- Opis: Izbriši generaciju.
- Response: 204 No Content
- Error: 404 Not Found

### Validaciona Pravila i Error Response Format

Validacija koristi FluentValidation.

Error Response:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Validation failed",
  "errors": {
    "quantity": ["Must be greater than 0"]
  }
}
```

## 3. DATABASE ŠEMA

Koristi Entity Framework Core sa SQL Server.

**Tabele:**

**Products**
- Id (uniqueidentifier, PK)
- Name (nvarchar(200), not null)
- Description (nvarchar(max))
- Price_Amount (decimal(18,2), not null)
- Price_Currency (nvarchar(3), not null, default 'RSD')
- Material (int, not null) -- enum
- CategoryId (uniqueidentifier, FK)
- Status (int, not null) -- enum
- StockQuantity (int, not null, default 0)
- CreatedAt (datetime2, not null)
- UpdatedAt (datetime2, nullable)

**Categories**
- Id (uniqueidentifier, PK)
- Name (nvarchar(100), not null)
- Description (nvarchar(max))

**Carts**
- Id (uniqueidentifier, PK)
- CreatedAt (datetime2, not null)
- UpdatedAt (datetime2, nullable)

**CartItems**
- Id (uniqueidentifier, PK)
- ProductId (uniqueidentifier, FK)
- Quantity (int, not null)
- UnitPrice_Amount (decimal(18,2), not null)
- UnitPrice_Currency (nvarchar(3), not null)
- CartId (uniqueidentifier, FK)

**AiGenerations**
- Id (uniqueidentifier, PK)
- UserImageUrl (nvarchar(max), not null)
- GeneratedImageUrl (nvarchar(max), not null)
- ModelName (nvarchar(200), not null)
- CreatedAt (datetime2, not null)

**Constraints:**
- FK: CartItems.ProductId -> Products.Id
- FK: CartItems.CartId -> Carts.Id
- FK: Products.CategoryId -> Categories.Id
- Check: StockQuantity >= 0
- Unique: Categories.Name

**Seed Podaci:**
- Categories: Prstenje, Ogrlice, Narukvice
- Products: 10-20 proizvoda po kategoriji sa različitim materijalima i cenama

## 4. FRONTEND STRUKTURA

Koristi React/TypeScript sa Next.js, Tailwind CSS za stilizovanje, React Query za API pozive, Context API za state management.

### Folder Struktura

```
src/
├── app/
│   ├── catalog/
│   │   ├── page.tsx
│   │   └── [id]/
│   │       └── page.tsx
│   ├── cart/
│   │   └── page.tsx
│   ├── ai-try-on/
│   │   └── page.tsx
│   ├── ai-history/
│   │   └── page.tsx
│   └── layout.tsx
├── components/
│   ├── ui/
│   │   ├── Button.tsx
│   │   ├── Input.tsx
│   │   └── Modal.tsx
│   ├── ProductCard.tsx
│   ├── ProductGrid.tsx
│   ├── CartItem.tsx
│   ├── AiUploadModal.tsx
│   └── Header.tsx
├── services/
│   ├── api.ts
│   ├── productService.ts
│   ├── cartService.ts
│   └── aiService.ts
├── hooks/
│   ├── useProducts.ts
│   ├── useCart.ts
│   └── useAi.ts
├── types/
│   ├── product.ts
│   ├── cart.ts
│   └── ai.ts
├── contexts/
│   └── CartContext.tsx
└── utils/
    └── constants.ts
```

### TypeScript Interfejsi

**types/product.ts:**
- Product interfejs: id, name, description, price (Money), material (Material enum), category, images, status (ProductStatus enum), stockQuantity
- Money interfejs: amount, currency
- Material enum: Gold, Silver, Platinum
- ProductStatus enum: Available, OutOfStock, Discontinued

**types/cart.ts:**
- Cart interfejs: id, items (CartItem[]), totalAmount (Money)
- CartItem interfejs: id, productId, productName, quantity, unitPrice (Money), totalPrice (Money)

**types/ai.ts:**
- AiGeneration interfejs: id, userImageUrl, jewelryImageUrl, generatedImageUrl, modelName, createdAt
- GenerateAiRequest interfejs: userImageUrl, jewelryImageUrl, jewelryModel

### API Servis Funkcije

**services/api.ts:**
- Kreiraj axios instancu sa baseURL iz okruženja

**services/productService.ts:**
- getProducts(params): dobija listu proizvoda sa filterima
- getProduct(id): dobija detalje proizvoda

**services/cartService.ts:**
- getCart(): dobija trenutnu korpu
- addToCart(productId, quantity): dodaje proizvod u korpu
- updateCartItem(itemId, quantity): ažurira količinu stavke
- removeFromCart(itemId): uklanja stavku iz korpe

**services/aiService.ts:**
- generateAiImage(request): generiše AI sliku kombinovanjem korisnikove slike i slike nakita
- getAiGenerations(): dobija istoriju generacija
- deleteAiGeneration(id): briše generaciju

### State Management

**Context:** CartContext za globalno stanje korpe (items, total).
- Kreiraj useCart hook za pristup kontekstu
- CartProvider komponenta za omotavanje aplikacije
- Dostupne operacije: setCart, addItem, removeItem

**Lokalni State:** Za filtere u katalogu, upload status u AI, forme.

### Routing Konfiguracija

Koristi Next.js App Router.

- /catalog -> Katalog
- /catalog/[id] -> Detalji proizvoda
- /cart -> Korpa
- /ai-try-on -> AI isprobavanje
- /ai-history -> Istorija generacija

## 5. AI INTEGRACIJA

Koristi OpenAI DALL-E 3 za generisanje slika.

### Servis: OpenAI API

**IAiService Implementacija:**
- Implementacija interfejsa IAiService
- Metoda GenerateJewelryImageAsync(userImageUrl, jewelryImageUrl, jewelryModel): Task<string>
- Koristi HttpClient za komunikaciju sa OpenAI API
- Injektuj API ključ iz konfiguracije (appsettings.json)
- Kombinuje dve slike: korisnikovu sliku i sliku nakita iz galerije

### API Poziv
- Endpoint: POST https://api.openai.com/v1/images/generations
- Headers: Authorization: Bearer {apiKey}, Content-Type: application/json
- Body: JSON objekat sa sledećim poljima:
  - model: "dall-e-3"
  - prompt: string (generisani prompt sa referencama na obe slike)
  - n: 1 (broj slika)
  - size: "1024x1024"

### Prompt
- Bazni prompt template: "A person from image 1 wearing {jewelryModel} jewelry from image 2. Blend the jewelry onto the person naturally, maintaining image quality."
- Za svaki model nakita može se dodati specifična detaljizacija
- Primer za prsten: "A person from image 1 wearing an elegant gold ring from image 2, detailed view, professional photography style"

### Fallback Strategija
- Ako OpenAI API fail-uje, koristi fallback sa predefinjenim static slikama
- Retry mehanizam: 3 pokušaja sa exponential backoff (1s, 2s, 4s)
- Log-uj sve greške za analizu

### Error Handling
- Invalid images (400 Bad Request): Prikaži korisniku da uploaduje bolje slike
- Quota exceeded (429 Too Many Requests): Retry nakon delay-a ili fallback
- Network error (Timeout): Fallback na offline verziju
- AI error (500 Internal Server Error): Log incident i fallback
- GenerateAiImageCommandHandler treba catch sve exception-e i odgovarajući respond sa fallback-om