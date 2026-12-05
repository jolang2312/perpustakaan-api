# Perpustakaan API

REST API manajemen perpustakaan berbasis ASP.NET Core 10 dan Microsoft.Data.SqlClient untuk pengelolaan data buku dan stok perpustakaan.

## Fitur Utama
- **Pengelolaan Data Buku:** Query data buku mencakup judul, penulis, dan jumlah stok langsung ke SQL Server.
- **Integrasi SqlClient:** Akses database ringan tanpa ORM tambahan.
- **Swagger UI:** Pengujian endpoint REST API secara visual.

## Tech Stack
- **Bahasa & Framework:** C#, ASP.NET Core 10 Web API
- **Database / Backend:** SQL Server (Microsoft.Data.SqlClient)
- **Autentikasi & Tools:** Swashbuckle Swagger UI, OpenAPI

## Struktur Projek
```text
PerpustakaanAPI/
├── Controllers/                # WeatherForecastController
├── Models/                     # buku.cs, BukuController.cs
├── appsettings.json            # Konfigurasi aplikasi
└── Program.cs                  # Entry point & konfigurasi Swagger
```

## Cara Menjalankan / Build
1. Pastikan **.NET SDK** dan **SQL Server** sudah terpasang di sistem Anda.
2. Sesuaikan konfigurasi connection string dan JWT secret key (ganti placeholder `YOUR_CONNECTION_STRING` / `YOUR_JWT_SECRET_KEY` di `appsettings.json`, `Program.cs`, atau `DbContext`).
3. Jalankan perintah berikut di direktori projek:
   ```bash
   dotnet restore
   dotnet run
   ```
4. Buka Swagger UI melalui browser pada alamat `https://localhost:<port>/swagger` untuk menguji endpoint API.
