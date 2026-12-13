# App Perpustakaan (VB.NET) — Fase 1

Remake dari project NetBeans (Java Swing) ke VB.NET Windows Forms.
Target: Visual Studio 2026, .NET 10 (`net10.0-windows`).

## Cara menjalankan
1. Jalankan MySQL (XAMPP / MySQL Server).
2. Import `database/db_perpustakaan_new.sql` (phpMyAdmin atau MySQL Workbench).
3. Buka `AppPerpusVB.sln` di Visual Studio 2026. Pastikan workload ".NET desktop development" terpasang.
4. Cek pengaturan koneksi di `AppPerpusVB/Db.vb` (host, port, user, password).
5. Tekan F5. NuGet (MySqlConnector) akan ter-restore otomatis.
6. Login bawaan: `admin` / `admin`.

## Isi Fase 1
- Login (MD5, sama dengan versi Java), menu utama per level (Admin / User), dashboard
- Master: Anggota, Kategori, Penerbit, Buku (dengan gambar), Petugas
- Ganti password, keluar

## Struktur
- `Db.vb` — koneksi & helper query
- `MasterConfigs.vb` — definisi tiap master (kolom, field, query)
- `MasterPanel.vb` — satu panel CRUD generik yang dipakai semua master
- `FormLogin.vb`, `MenuUtama.vb`, `PanelDashboard.vb`, `PanelGantiPassword.vb`

## Berikutnya
- Fase 2: Peminjaman & Pengembalian
- Fase 3: Laporan & kartu anggota
