# Binus Marketplace

Proyek IT Bootcamp Advance 2026/2027 (spesifikasi: [BinusMarketPlace_ITBootcamp_Advance_2027.md](BinusMarketPlace_ITBootcamp_Advance_2027.md)).

| Folder / File | Isi |
|---|---|
| `BE/` | Backend API: ASP.NET Core Web API (.NET 8, Controllers), EF Core SQL Server, JWT. Endpoint `/api/v1/...` |
| `FE/` | WebClient: ASP.NET Core Razor Pages (.NET 8), tanpa Bootstrap. Tidak punya akses database; semua data lewat HTTP ke BE |
| `database.sql` | DDL (create table) + DML (seed data) |
| `ERD.md` | Diagram relasi database |
| `BinusMarketplace.sln` | Solution berisi BE dan FE |

## Kebutuhan

- .NET 8 SDK (`dotnet --list-sdks` harus menampilkan `8.x`)
- SQL Server (instance `localhost`, Windows Authentication). Ganti `ConnectionStrings:Default` di `BE/appsettings.json` jika berbeda.

## Cara menjalankan

1. Buat database: jalankan `database.sql` di SSMS, atau
   ```
   sqlcmd -S localhost -E -C -f 65001 -i database.sql
   ```
2. Jalankan API (terminal 1):
   ```
   cd BE
   dotnet run
   ```
   API di http://localhost:5080, Swagger di http://localhost:5080/swagger
3. Jalankan WebClient (terminal 2):
   ```
   cd FE
   dotnet run
   ```
   Buka http://localhost:5173

Alamat API yang dipakai FE diatur di `FE/appsettings.json` (`ApiBaseUrl`).

## Akun seed

Semua password: `password123`

| Username | Nama | Catatan |
|---|---|---|
| `steven_alokie25` | Steven Alokie | Punya 2 listing raket padel + 2 notifikasi |
| `johndoe` | John Doe | Penjual Crocs, iPhone, Yamaha R6, Keychron |
| `alexb` | Alex B | |
| `janes` | Jane S | |

## Endpoint API (v1)

| Method | Endpoint | Keterangan |
|---|---|---|
| POST | `/api/v1/auth/register` | 201, 409 jika username sudah dipakai |
| POST | `/api/v1/auth/login` | Mengembalikan JWT. 401 salah, 429 setelah 5x gagal (kunci 5 menit) |
| GET | `/api/v1/products?search=&page=&pageSize=` | Marketplace (produk orang lain, belum sold, maks 30 teratas) |
| GET | `/api/v1/products/mine?search=&page=&pageSize=` | My Listings (termasuk sold) |
| GET | `/api/v1/products/{id}` | Detail + foto + komentar + info penjual |
| POST | `/api/v1/products` | Buat listing (1-10 foto JPG/PNG Base64, maks 5MB/foto) |
| PUT | `/api/v1/products/{id}` | Edit (hanya pemilik) |
| PATCH | `/api/v1/products/{id}/sold` | Mark as sold (hanya pemilik) |
| DELETE | `/api/v1/products/{id}` | Hapus (hanya pemilik) |
| POST | `/api/v1/products/{id}/comments` | Komentar; membuat notifikasi untuk penjual |
| GET | `/api/v1/notifications` | 20 notifikasi terbaru user |
| GET / PUT | `/api/v1/profile` | Lihat / ubah profil (foto maks 2MB) |
| PUT | `/api/v1/profile/password` | Ganti password |

Semua endpoint selain `auth` butuh header `Authorization: Bearer <token>`.
