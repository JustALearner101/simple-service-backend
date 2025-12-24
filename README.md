# Ngulik - .NET 8.0 Web API

Proyek ini adalah Web API yang dibangun menggunakan .NET 8.0 dengan arsitektur N-Tier (Controllers, Services, Repositories).

## Teknologi yang Digunakan

- **Framework:** .NET 8.0
- **Database:** PostgreSQL (Npgsql Entity Framework Core)
- **Authentication:** JWT Bearer (Direncana/Sudah terpasang di dependencies)
- **Security:** BCrypt.Net-Next (untuk hashing password)
- **API Documentation:** Swagger (Swashbuckle)

## Struktur Proyek

- **Controllers:** Menangani request HTTP dan mendefinisikan endpoint API.
- **Service:** Berisi logika bisnis aplikasi.
- **Repository:** Menangani interaksi langsung dengan database.
- **DTO (Data Transfer Objects):** Objek yang digunakan untuk mengirim data antar layer.
- **Model:** Representasi tabel database.
- **Data:** Berisi `DbContext` untuk Entity Framework.

## Cara Menjalankan Proyek

### Prasyarat

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL Database

### Langkah-langkah

1. **Clone repositori ini:**
   ```bash
   git clone <repository-url>
   cd Ngulik
   ```

2. **Konfigurasi Database:**
   Gunakan file `appsettings.Development.json` untuk menyimpan string koneksi lokal Anda. File ini sudah diatur dalam `.gitignore` agar tidak terunggah ke repositori.

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=<host>;Database=<db>;Username=<user>;Password=<password>"
   }
   ```

3. **Restore Dependencies:**
   ```bash
   dotnet restore
   ```

4. **Jalankan Aplikasi:**
   ```bash
   dotnet run
   ```
   Aplikasi akan berjalan di `http://localhost:5000` (atau port yang dikonfigurasi).

5. **Akses Dokumentasi API:**
   Buka browser dan buka `http://localhost:<port>/swagger` untuk melihat dokumentasi Swagger.

## Konfigurasi Keamanan

- **Jangan simpan kredensial di `appsettings.json`**. Gunakan `appsettings.Development.json` untuk pengembangan lokal.
- Untuk produksi, disarankan menggunakan **Environment Variables**, **Azure Key Vault**, atau **AWS Secrets Manager**.
- File `.env` juga didukung dan sudah masuk dalam `.gitignore`.

## Lisensi

[MIT License](LICENSE) (Sesuaikan jika perlu)
