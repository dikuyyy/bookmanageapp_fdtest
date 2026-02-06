# Book Management Application

Book Management Application adalah aplikasi manajemen buku berbasis web yang dibangun
menggunakan ASP.NET Core 8.0 dengan pendekatan Clean Architecture. Aplikasi ini digunakan
untuk mengelola koleksi buku pribadi dan dilengkapi dengan autentikasi pengguna,
verifikasi email, serta manajemen profil.

## Fitur Utama

Autentikasi dan Otorisasi

- Registrasi dan login menggunakan email dan password
- Verifikasi email melalui tautan
- Reset dan ganti password
- Logout dengan aman

Manajemen Buku

- Menambah, mengubah, dan menghapus buku
- Upload thumbnail buku
- Melihat detail buku
- Filter berdasarkan author, rating, dan tanggal
- Pagination daftar buku
- Rating buku (1–5)

Manajemen Pengguna

- Melihat profil pengguna
- Daftar seluruh pengguna terdaftar
- Filter berdasarkan status verifikasi email
- Pencarian berdasarkan nama atau email

Landing Page

- Halaman publik daftar buku
- Fitur pencarian dan filter
- Redirect otomatis jika pengguna sudah login

## Teknologi yang Digunakan

Backend

- ASP.NET Core 8.0
- Entity Framework Core 8.0
- SQL Server
- ASP.NET Core Identity

Frontend

- Razor Pages
- Bootstrap 5
- jQuery dan jQuery Validation

Testing

- xUnit
- Moq
- FluentAssertions
- Entity Framework Core In-Memory

## Third-Party Libraries

MailKit
Digunakan untuk pengiriman email verifikasi dan reset password melalui SMTP.

ASP.NET Core Identity + EntityFrameworkCore
Menangani autentikasi, otorisasi, password hashing, dan token management.

Entity Framework Core SQL Server
Digunakan sebagai ORM dan pengelola database migration.

BCrypt.Net-Next
Disertakan sebagai opsi tambahan untuk hashing password.

xUnit, Moq, FluentAssertions
Digunakan untuk unit test dan integration test.

EF Core InMemory
Digunakan untuk testing tanpa database fisik.

## Arsitektur Aplikasi

Aplikasi ini menerapkan Clean Architecture dengan pemisahan tanggung jawab yang jelas.

BookManageApp/

- Domain : Entity dan model inti
- Application : Business logic, DTO, dan interface
- Infrastructure : Database dan service eksternal
- Web : Presentation layer
- Tests : Unit dan integration tests

## Prasyarat

- .NET 8.0 SDK
- SQL Server atau SQL Server Express
- Visual Studio 2022 atau Visual Studio Code
- Git

## Instalasi

1. Clone repository
   git clone <repository-url>
   cd BookManageApp

2. Restore dependency
   dotnet restore

3. Atur connection string pada appsettings.json
   Server=localhost\SQLSERVER;Database=BookManageApp;Trusted_Connection=True;
   TrustServerCertificate=True

4. Jalankan migration
   cd src/BookManageApp.Web
   dotnet ef database update

5. Running dengan menggunakan prompt dotnet run

## Konfigurasi Email

Konfigurasi SMTP dilakukan melalui appsettings.Development.json.

Contoh untuk Gmail:

- SmtpServer : smtp.gmail.com
- SmtpPort : 587
- EnableSsl : true

Untuk keperluan testing, disarankan menggunakan Mailtrap.

## Menjalankan Aplikasi

cd src/BookManageApp.Web
dotnet run

Aplikasi akan berjalan secara default di:
https://localhost:7001

## Testing

Menjalankan seluruh test:
dotnet test

Unit test dan integration test dipisahkan untuk menjaga isolasi dan kejelasan pengujian.

## Keamanan

- Password hashing menggunakan ASP.NET Core Identity
- Verifikasi email untuk akun baru
- Token reset password dengan masa berlaku
- Proteksi CSRF dan XSS
- Query aman melalui Entity Framework
