# ERD – Binus Marketplace

Database: SQL Server `BinusMarketplace` (script lengkap: [database.sql](database.sql)).

```mermaid
erDiagram
    Users ||--o{ Products : "menjual (SellerId)"
    Products ||--|{ ProductImages : "punya 1-10 foto"
    Products ||--o{ Comments : "punya"
    Users ||--o{ Comments : "menulis"
    Users ||--o{ Notifications : "menerima (RecipientId)"
    Users ||--o{ Notifications : "mengirim (SenderId)"
    Products ||--o{ Notifications : "terkait"

    Users {
        int Id PK
        nvarchar(50) Username UK
        nvarchar(200) PasswordHash "PBKDF2 (ASP.NET PasswordHasher)"
        nvarchar(50) FirstName
        nvarchar(50) LastName
        date BirthDate
        nvarchar(10) Gender "Male / Female"
        nvarchar(20) Phone
        nvarchar(255) Address
        nvarchar(max) Photo "nullable, Base64 data URL"
        datetimeoffset CreatedAt
        datetimeoffset LastActiveAt "nullable, diisi saat login"
        int FailedLoginCount "anti brute force"
        datetimeoffset LockoutUntil "nullable"
    }
    Products {
        int Id PK
        int SellerId FK
        nvarchar(100) Name
        decimal(18_2) Price
        nvarchar(2000) Description
        bit IsSold
        datetimeoffset CreatedAt
    }
    ProductImages {
        int Id PK
        int ProductId FK
        nvarchar(max) Data "Base64 data URL (JPG/PNG)"
        int SortOrder
    }
    Comments {
        int Id PK
        int ProductId FK
        int UserId FK
        nvarchar(500) Text
        datetimeoffset CreatedAt
    }
    Notifications {
        int Id PK
        int RecipientId FK "penjual"
        int SenderId FK "calon pembeli"
        int ProductId FK
        nvarchar(500) Message
        datetimeoffset CreatedAt
    }
```

## Relasi & aturan

| Relasi | Kardinalitas | On delete |
|---|---|---|
| Users → Products | 1 : N | NO ACTION (user tidak bisa dihapus selama punya produk) |
| Products → ProductImages | 1 : 1..10 | CASCADE |
| Products → Comments | 1 : N | CASCADE |
| Users → Comments | 1 : N | NO ACTION |
| Products → Notifications | 1 : N | CASCADE |
| Users → Notifications (Recipient / Sender) | 1 : N | NO ACTION |

- `Users.Username` unik.
- Produk dengan `IsSold = 1` tetap tampil di *My Listings* penjual (label SOLD) tetapi tidak muncul di Marketplace pembeli.
- Setiap komentar dari calon pembeli otomatis membuat satu baris `Notifications` untuk penjual (dibuat oleh Backend API).
