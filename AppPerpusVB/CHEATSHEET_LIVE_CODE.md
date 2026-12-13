# Cheat Sheet Live Code — AppPerpusVB (Versi Ramping)

Panduan cepat untuk presentasi & ujian live code individu. Dari total 24 file `.vb`, kalian **cukup kuasai 8 file inti** di bawah ini untuk menjawab ~90% kemungkinan permintaan dosen.

---

## 1. Peta 8 File Inti yang Wajib Dihafal

| File | Fungsinya | Kapan Buka File Ini? |
|---|---|---|
| `Aturan.vb` | Konstanta aturan pinjam (lama pinjam, denda/hari, maks buku, blokir telat) | Dosen minta ubah denda, lama pinjam, atau batas maksimal buku |
| `MasterConfigs.vb` | Definisi 5 Master: Anggota, Kategori, Penerbit, Buku, Petugas | Dosen minta tambah field input, tambah kolom tabel, atau ubah kolom pencarian |
| `MenuUtama.vb` | Sidebar menu, hak akses Admin vs User, navigasi halaman | Dosen minta tambah/sembunyikan menu atau ubah hak akses User/Admin |
| `Theme.vb` | Warna tema, font, style tombol & tabel (`DataGridView`) | Dosen minta ubah warna aplikasi, warna tombol, atau ukuran font |
| `FormPeminjamanBaru.vb` | Form transaksi peminjaman + validasi kuota/stok + simpan ke DB | Dosen minta ubah logika/validasi peminjaman |
| `FormPengembalianBaru.vb` | Form transaksi pengembalian + rumus hitung denda + simpan ke DB | Dosen minta ubah rumus denda atau validasi pengembalian |
| `PanelDashboard.vb` | 4 kartu ringkasan angka, tombol pintas, tabel 10 peminjaman terbaru | Dosen minta tambah kartu/angka di dashboard atau ubah isi tabel dashboard |
| `LaporanConfigs.vb` | Query & kolom 3 laporan: Peminjaman, Anggota, Buku | Dosen minta ubah kolom, filter, atau urutan data di laporan |

> **File pendukung penting lainnya:**
> - `Db.vb` → setting koneksi MySQL (`Host`, `Port`, `DatabaseName`, `DbUser`, `DbPassword`).
> - `FormLogin.vb` → validasi login & set `Session`.
> - `LaporanInfo.vb` → nama instansi/universitas yang tampil di judul, login, dan footer sidebar.

---

## 2. Skenario Live Code Paling Sering Diminta Dosen

### Skenario 1: Ubah denda per hari / lama pinjam / batas maksimal buku
- **Buka:** `Aturan.vb`
- **Ubah konstanta yang diminta**, misalnya denda jadi Rp 1.000/hari dan lama pinjam 14 hari:
```vb
Public Const LamaPinjamHari As Integer = 14
Public Const DendaPerHari As Integer = 1000
Public Const MaksBukuPerAnggota As Integer = 5
Public Const BlokirJikaTerlambat As Boolean = True
```

### Skenario 2: Ubah warna tema / warna tombol / warna header tabel
- **Buka:** `Theme.vb`
- **Ubah warna** di bagian atas (misal ganti `Teal` jadi biru):
```vb
Public ReadOnly Teal As Color = Color.FromArgb(30, 100, 200)
```
Otomatis mengubah warna tombol utama, header tabel, dan highlight menu sidebar di seluruh aplikasi!

### Skenario 3: Tambah kolom pencarian di Master (misal cari Anggota lewat Telepon)
- **Buka:** `MasterConfigs.vb` → cari `Public Function Anggota()`
- **Tambahkan nama kolom DB** di `.SearchColumns`:
```vb
.SearchColumns = New String() {"Nama_Anggota", "Email", "Telepon"},
```

### Skenario 4: Tambah 1 field baru di Master (misal tambah `Alamat` di Anggota)
1. **Tambah kolom di MySQL** (phpMyAdmin / SQL):
   ```sql
   ALTER TABLE anggota ADD COLUMN Alamat VARCHAR(100) DEFAULT '';
   ```
2. **Buka `MasterConfigs.vb`** → `Public Function Anggota()`:
   - Tambahkan `Alamat` di `.ListSelect`:
     ```vb
     .ListSelect = "SELECT ID_Anggota, Nama_Anggota, Email, Telepon, Alamat, Jenis_Kelamin, Tanggal_Bergabung FROM anggota",
     ```
   - Tambahkan di `.Columns` (agar tampil di tabel):
     ```vb
     New GridCol("Alamat", "Alamat"),
     ```
   - Tambahkan di `.Fields` (agar tampil di form tambah/ubah):
     ```vb
     New FieldDef With {.Column = "Alamat", .Label = "Alamat", .Placeholder = "Masukkan Alamat", .MaxLength = 100},
     ```
   *Selesai! Simpan, ubah, dan hapus sudah otomatis berjalan lewat `MasterPanel.vb`.*

### Skenario 5: Ubah hak akses menu (misal User biasa boleh buka Master Buku)
- **Buka:** `MenuUtama.vb` → cari `BuildMenuItems()`
- Pindahkan `AddItem("buku", ChrW(&HE82D), "Buku")` ke luar blok `If Session.IsAdmin Then ... End If`.

### Skenario 6: Ubah teks judul aplikasi / nama instansi
- **Buka:** `LaporanInfo.vb`
- Ubah konstanta `Unit`, `Universitas`, atau `Instansi`.

### Skenario 7: Ubah rumus hitung denda di Pengembalian
- **Buka:** `FormPengembalianBaru.vb` → cari `Sub HitungDenda()`
- Rumus saat ini: `denda = telat * Aturan.DendaPerHari * qty`
- Contoh kalau dosen minta denda flat per transaksi (tidak dikali jumlah buku):
  ```vb
  denda = telat * Aturan.DendaPerHari
  ```

### Skenario 8: Ubah jumlah baris "Peminjaman Terbaru" di Dashboard
- **Buka:** `PanelDashboard.vb` → cari `Sub LoadData()`
- Ubah `LIMIT 10` di query SQL menjadi angka yang diminta (misal `LIMIT 5` atau `LIMIT 20`).

### Skenario 9: Tambah 1 kartu angka baru di Dashboard (misal "Total Petugas")
- **Buka:** `PanelDashboard.vb`
- Tambah label baru `lblPetugas`, ubah `cards.ColumnCount = 5` (dan loop `For i As Integer = 0 To 4` dengan `20.0F`), tambah `cards.Controls.Add(MakeCard("Total Petugas", lblPetugas, Theme.Gray), 4, 0)`, lalu isi di `LoadData()`:
  ```vb
  lblPetugas.Text = Db.ScalarInt("SELECT COUNT(*) FROM `user`").ToString("N0", Idn)
  ```

### Skenario 10: Ubah urutan data di Laporan atau Master
- **Master:** buka `MasterConfigs.vb` → ubah `.OrderBy` (misal `.OrderBy = "Nama_Anggota ASC"`).
- **Laporan:** buka `LaporanConfigs.vb` → ubah `.OrderBy` (misal `.OrderBy = "bk.Stok ASC"`).

### Skenario 11: Tambah validasi baru saat Login (misal panjang password minimal)
- **Buka:** `FormLogin.vb` → cari `Sub ProsesLogin()`
- Tambahkan pengecekan sebelum query database:
  ```vb
  If txtPassword.Text.Length < 4 Then
      Theme.Warn("Password minimal 4 karakter")
      Return
  End If
  ```

### Skenario 12: Ubah koneksi Database MySQL
- **Buka:** `Db.vb` → ubah konstanta `Host`, `Port`, `DatabaseName`, `DbUser`, `DbPassword`.

---

## 3. Jawaban Siap Pakai Jika Dosen Bertanya Konsep

- **"Kenapa form tidak pakai Designer (drag-and-drop)?"**
  > *"Kami membangun UI secara code-behind dengan `TableLayoutPanel` dan `Theme.vb` agar tampilan konsisten, responsif, dan halaman Master serta Laporan cukup pakai 1 panel generik (`MasterPanel` & `LaporanPanel`) tanpa duplikasi banyak form."*
- **"Kenapa stok buku otomatis berkurang saat dipinjam dan bertambah saat dikembalikan?"**
  > *"Di database MySQL (`db_perpustakaan_new.sql`) sudah ada 2 Trigger: `update_stok_pinjam` (AFTER INSERT di `detail_peminjaman`) dan `update_stok_kembali` (AFTER INSERT di `detail_pengembalian`)."*
- **"Bagaimana mencegah SQL Injection?"**
  > *"Semua query pakai parameterized query lewat helper `Db.P("@nama", nilai)` di `Db.vb`."*
- **"Bagaimana menjaga data tetap konsisten kalau error di tengah transaksi?"**
  > *"Simpan peminjaman dan pengembalian dibungkus `MySqlTransaction` (`conn.BeginTransaction()` dan `tx.Commit()`), jadi kalau salah satu insert gagal, otomatis di-rollback."*

---

## 4. Checklist Sebelum Maju (H-0)
1. Nyalakan MySQL (XAMPP / MySQL Server).
2. Pastikan nama database di `Db.vb` (`DatabaseName`) sama persis dengan nama database di phpMyAdmin (`db_perpustakaan` atau `db_perpustakaan_new`).
3. Tekan `F5` di Visual Studio → test login `admin` / `admin`.
4. Coba 1x: buka Master, tambah Peminjaman, lakukan Pengembalian, buka Laporan & klik `EKSPOR CSV`.
5. **Tips latihan:** setelah latihan ubah-ubah kode, jalankan `git checkout -- .` di terminal untuk mengembalikan kode ke kondisi bersih.
