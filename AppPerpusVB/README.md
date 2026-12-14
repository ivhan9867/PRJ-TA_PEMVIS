# App Perpustakaan (VB.NET — .NET 10 Windows Forms)

Aplikasi **Sistem Informasi Manajemen Perpustakaan** berbasis **VB.NET Windows Forms** (GDI+ modern UI, tipografi **Poppins** terbundel, animasi 60fps) dan **MySQL** (`MySqlConnector`).

> Dokumentasi lengkap, daftar fitur, diagram arsitektur, dan struktur proyek tersedia di [README.md](../README.md) di root repository.

## Ringkasan Cepat
1. Jalankan MySQL (XAMPP / Laragon / MySQL Server).
2. Import [`database/db_perpustakaan_new.sql`](database/db_perpustakaan_new.sql) (sudah termasuk data demo 24 buku bercover PNG & trigger stok).
3. Buka [`AppPerpusVB.sln`](AppPerpusVB.sln) di Visual Studio lalu tekan **F5**.
4. Klik **"Pengaturan DB"** di halaman Login jika ingin mengubah Host/Port/Database (`dbconfig.json`).
5. Login bawaan: `admin` / `admin` (Admin) atau `teguh` / `teguh` (User).
