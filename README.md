<div align="center">

<!-- Animated Wave Header (Royal Navy -> Coral Red Accent) -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:0B2A6B,65:1A4BA1,100:EB4D4B&height=215&section=header&text=App%20Perpustakaan&fontSize=46&fontColor=ffffff&fontAlignY=38&desc=Smart%20Library%20Management%20System%20%E2%80%A2%20VB.NET%20Windows%20Forms%20%26%20MySQL&descAlignY=62&descSize=15&animation=fadeIn" width="100%" />

<!-- Animated Typing SVG -->
<p align="center">
  <img src="https://readme-typing-svg.demolab.com?font=Poppins&weight=600&size=19&duration=3000&pause=900&color=0B2A6B&center=true&vCenter=true&width=760&lines=Modern+Royal+Navy+%26+Coral+Red+Desktop+UI+(.NET+10);60fps+Animated+Curved-Cutout+Sidebar+%26+Bundled+Poppins;Interactive+Analytics+Dashboard+%7C+PDF+Reports+%7C+CSV+Export;Overdue+WhatsApp+Reminder+%7C+Dynamic+Settings+%7C+1-Click+SQL+Backup" alt="Typing SVG" />
</p>

<!-- Tech Stack Badges -->
<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Language-VB.NET-0B2A6B?style=for-the-badge&logo=visualbasic&logoColor=white" alt="VB.NET" />
  <img src="https://img.shields.io/badge/UI-WinForms%20GDI%2B-EB4D4B?style=for-the-badge&logo=windows&logoColor=white" alt="WinForms GDI+" />
  <img src="https://img.shields.io/badge/Typography-Poppins-1A4BA1?style=for-the-badge&logo=googlefonts&logoColor=white" alt="Poppins Font" />
  <img src="https://img.shields.io/badge/Database-MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white" alt="MySQL" />
</p>

<p align="center">
  <a href="#-tentang-aplikasi">Tentang</a> •
  <a href="#-fitur-unggulan">Fitur Unggulan</a> •
  <a href="#-arsitektur-sistem">Arsitektur</a> •
  <a href="#-struktur-proyek">Struktur Proyek</a> •
  <a href="#-shortcut-keyboard">Shortcut</a> •
  <a href="#-cara-menjalankan">Cara Menjalankan</a>
</p>

</div>

---

## 📖 Tentang Aplikasi

**App Perpustakaan** adalah aplikasi desktop **Sistem Informasi Manajemen Perpustakaan** modern yang dibangun sepenuhnya menggunakan **VB.NET (.NET 10 Windows Forms)** dan **MySQL** (`MySqlConnector`).

Dirancang dengan pendekatan *pure code-behind GDI+ rendering* (tanpa library UI berbayar), aplikasi ini menghadirkan antarmuka setara SaaS modern — lengkap dengan **tipografi Poppins (terbundel otomatis)**, **animasi 60fps**, **sidebar Royal Navy dengan *curved white cutout* yang meluncur mulus**, **dashboard analitik interaktif**, serta fitur operasional lengkap mulai dari CRUD master data, peminjaman/pengembalian, pengingat WhatsApp otomatis, hingga ekspor laporan PDF & backup database 1-klik.

---

## ✨ Fitur Unggulan

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>🎨 Desain UI Modern & Animasi 60fps</h3>
      <ul>
        <li><b>Palet Royal Navy &amp; Coral Red</b> dengan latar Soft Ice White (<code>#F4F6FB</code>) dan tipografi <b>Poppins</b> terbundel (<i>PrivateFontCollection</i>, tampil konsisten di semua PC).</li>
        <li><b>Animated Sidebar (Tanpa Scrollbar)</b> — tab aktif melengkung putih (<i>curved cutout</i>) yang meluncur halus 60fps, ornamen geometris ambient, mouse-wheel scroll halus, dan tombol hamburger (<code>Ctrl+B</code>) dengan cubic ease-out.</li>
        <li><b>Editorial Organic-Wave Login</b> — gelombang Bezier 2 lapis, ilustrasi vektor, serta kartu input bertumpuk dengan indikator fokus aktif.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>📊 Dashboard Analitik Interaktif</h3>
      <ul>
        <li><b>4 Kartu KPI Beranimasi</b> — angka <i>count-up</i> 60fps, status pill adaptif 1080p, efek <i>hover lift</i>, dan klik langsung menuju halaman terkait.</li>
        <li><b>Status Hari Ini Berornamen</b> — 3 micro-card interaktif (Buku Dipinjam, Tempo 7 Hari, Stok Habis) + <i>Executive Alert Banner</i> ke detail keterlambatan.</li>
        <li><b>Grafik 7 Hari, Seamless Donut &amp; Top 3 Buku</b> — grafik batang gradient ber-tooltip, donut chart interaktif saat di-hover (100% menyatu), serta 3 kartu vertikal buku terpopuler lengkap dengan progress bar.</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <h3>📚 Master Data & Transaksi Terpadu</h3>
      <ul>
        <li><b>5 Master Data Lengkap</b> — Anggota, Kategori, Penerbit, Buku (dengan cover PNG), dan Petugas, dilengkapi pencarian <i>debounced</i>, paginasi, &amp; reset password.</li>
        <li><b>📷 Scan Cepat ID Buku</b> — ketik atau scan barcode ID buku + <code>Enter</code> untuk langsung masuk keranjang peminjaman.</li>
        <li><b>Transaksi Aman (ACID)</b> — Peminjaman, Pengembalian (penuh/parsial), hitung denda otomatis, Perpanjangan, Pembatalan (Admin), Cetak Bukti, dan Trigger MySQL otomatis untuk stok buku.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>🔔 Notifikasi WA, Laporan & Sistem</h3>
      <ul>
        <li><b>Lonceng Jatuh Tempo + Pengingat WA</b> — mendeteksi buku jatuh tempo hari ini &amp; terlambat, menyusun template pesan pengingat lengkap beserta nominal denda, lalu salin atau buka langsung di WhatsApp.</li>
        <li><b>6 Laporan Eksekutif + Kartu Anggota</b> — filter tanggal/status, Pratinjau Cetak / PDF (kop surat Royal Navy &amp; Coral Red), Ekspor CSV (Excel), dan Cetak Kartu Anggota.</li>
        <li><b>⚙️ Pengaturan Dinamis &amp; Backup SQL</b> — ubah aturan denda/lama pinjam &amp; identitas instansi langsung dari aplikasi, plus <b>Backup Database 1-klik ke <code>.sql</code></b> dan konfigurasi koneksi <code>dbconfig.json</code>.</li>
      </ul>
    </td>
  </tr>
</table>

---

## 🏗️ Arsitektur Sistem

```mermaid
flowchart LR
    Login["FormLogin.vb<br/>(Organic Wave + PBKDF2 + dbconfig.json)"] --> Menu["MenuUtama.vb<br/>(60fps Animated Sidebar + Header Bell)"]
    Menu --> Dash["PanelDashboard.vb<br/>(KPI, TodayStatus, Bar, Donut, Top 3)"]
    Menu --> Master["MasterPanel.vb<br/>+ MasterConfigs.vb (5 Master)"]
    Menu --> Tx["TransaksiPanel.vb<br/>(Pinjam, Scan ID, Kembali, Perpanjang, Batal)"]
    Menu --> Lap["LaporanPanel.vb<br/>(6 Laporan, ReportDoc PDF, CSV, Kartu)"]
    Menu --> Set["PanelPengaturan.vb<br/>(Aturan Dinamis, Instansi, Backup .SQL)"]
    Menu --> Bell["NotifikasiTerlambatDialog.vb<br/>(Pengingat WhatsApp 1-Klik)"]

    Dash & Master & Tx & Lap & Set & Bell --> DB["Db.vb + DbSchema.vb<br/>(MySqlConnector + Auto-Index + Settings)"]
    DB --> MySQL[("MySQL Database<br/>db_perpustakaan + Stok Triggers")]
```

---

## 📁 Struktur Proyek

```text
AppPerpusVB/
├── database/
│   └── db_perpustakaan_new.sql   # Skema lengkap + Triggers + Data Demo (24 buku bercover PNG)
├── AppPerpusVB.sln
└── AppPerpusVB/
    ├── Resources/
    │   ├── Fonts/                # Bundled Poppins TTF (Regular, Medium, SemiBold, Bold, Italic)
    │   ├── BackgroundImage.png   # Ilustrasi vektor halaman Login
    │   └── LogoAppPerpus.png     # Logo aplikasi & kop laporan
    ├── Theme.vb                  # Palet Royal Navy & Coral Red, Poppins Font Engine, WrapInput/WrapCard
    ├── FormLogin.vb              # Login editorial gelombang organik + dialog pengaturan koneksi DB
    ├── MenuUtama.vb              # AnimatedSidebarMenu (sliding cutout, ornamen, no scrollbar) & header
    ├── PanelDashboard.vb         # Halaman dashboard analitik 1080p-ready
    ├── DashboardControls.vb      # StatCard, TodayStatusControl, BarChart, DonutChart, TopBooksControl
    ├── MasterPanel.vb            # Mesin CRUD generik (paging, debounce search, validasi, gambar)
    ├── MasterConfigs.vb          # Konfigurasi 5 Master (Anggota, Kategori, Penerbit, Buku, Petugas)
    ├── TransaksiPanel.vb         # Daftar transaksi + panel detail
    ├── FormPeminjamanBaru.vb     # Form peminjaman + Scan Cepat ID Buku + validasi kuota/stok
    ├── FormPengembalianBaru.vb   # Form pengembalian parsial/penuh + kalkulasi denda otomatis
    ├── LaporanPanel.vb           # Halaman laporan dengan floating filter/summary card + Ekspor CSV
    ├── ReportDoc.vb              # Mesin cetak PDF / PrintPreview ber-kop Royal Navy & Poppins
    ├── NotifikasiTerlambatDialog.vb # Daftar jatuh tempo/terlambat + generator pesan WhatsApp
    ├── PanelPengaturan.vb        # Pengaturan aturan/instansi dinamis + Backup Database .SQL
    └── Db.vb / DbSchema.vb       # Helper MySQL terparameterisasi, dbconfig.json, & auto-index
```

---

## ⌨️ Shortcut Keyboard

| Shortcut | Fungsi |
| :---: | :--- |
| `Ctrl + F` | Fokus langsung ke kotak **Pencarian** pada halaman yang sedang dibuka |
| `Ctrl + B` | Lipat / buka **Sidebar** secara halus (*expanded* ↔ *icon rail*) |
| `F5` | **Refresh** data pada halaman aktif |
| `Enter` *(di kolom Scan ID)* | Tambahkan buku langsung ke daftar keranjang peminjaman |

---

## 🚀 Cara Menjalankan

1. **Nyalakan server MySQL** (XAMPP / Laragon / MySQL Server 8.0).
2. **Import database** [`AppPerpusVB/database/db_perpustakaan_new.sql`](AppPerpusVB/database/db_perpustakaan_new.sql) — sudah berisi skema tabel, trigger stok otomatis, serta data demo lengkap (24 buku dengan cover PNG, 18 anggota, 8 kategori, 8 penerbit, 22 peminjaman, 10 pengembalian, & log aktivitas).
3. **Buka solusi** [`AppPerpusVB/AppPerpusVB.sln`](AppPerpusVB/AppPerpusVB.sln) di Visual Studio (workload **.NET desktop development** & **.NET 10 SDK**).
4. **Tekan `F5`** untuk menjalankan aplikasi (paket NuGet `MySqlConnector` ter-restore otomatis).
5. **Sesuaikan Koneksi DB (opsional):** klik **"Pengaturan DB"** di halaman Login untuk mengatur Host, Port, Database, User, atau Password (tersimpan ke `dbconfig.json`).

---

## 🔐 Akun Bawaan

| Role | Username | Password | Hak Akses |
| :---: | :---: | :---: | :--- |
| **Admin** | `admin` | `admin` | Penuh (Master Data, Transaksi, Semua Laporan, Log Aktivitas, Pengaturan & Backup DB) |
| **Admin** | `ivhan` | `ivhan123` | Penuh (Administrator) |
| **User** | `teguh` | `teguh` | Dashboard, Transaksi Peminjaman & Pengembalian, Laporan Operasional |
| **User** | `siti` | `siti123` | Dashboard, Transaksi Peminjaman & Pengembalian, Laporan Operasional |

> *Keamanan autentikasi: password legacy MD5 otomatis di-upgrade ke hash salted PBKDF2 saat login pertama (`PasswordHasher.vb`), dan seluruh query menggunakan parameterized query untuk mencegah SQL Injection.*

---

<div align="center">
  <img src="https://capsule-render.vercel.app/api?type=waving&color=0:EB4D4B,40:1A4BA1,100:0B2A6B&height=115&section=footer" width="100%" />
</div>
