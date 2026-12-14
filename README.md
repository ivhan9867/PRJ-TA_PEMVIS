<div align="center">

<!-- Animated Wave Header -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:009999,100:1a232e&height=210&section=header&text=App%20Perpustakaan&fontSize=46&fontColor=ffffff&fontAlignY=38&desc=Sistem%20Informasi%20Manajemen%20Perpustakaan%20Berbasis%20VB.NET%20%26%20MySQL&descAlignY=60&descSize=16&animation=fadeIn" width="100%" />

<!-- Animated Typing SVG -->
<p align="center">
  <img src="https://readme-typing-svg.demolab.com?font=Segoe+UI&weight=600&size=20&duration=3200&pause=900&color=009999&center=true&vCenter=true&width=720&lines=Modern+Windows+Forms+Desktop+App+(.NET+10);CRUD+Master+Generik+%7C+Transaksi+%7C+Laporan+PDF+%26+CSV;Notifikasi+Keterlambatan+%2B+Pengingat+WhatsApp;Pengaturan+Dinamis+%2B+Backup+Database+1-Klik" alt="Typing SVG" />
</p>

<!-- Tech Stack Badges -->
<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Language-VB.NET-00599C?style=for-the-badge&logo=visualbasic&logoColor=white" alt="VB.NET" />
  <img src="https://img.shields.io/badge/UI-Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="WinForms" />
  <img src="https://img.shields.io/badge/Database-MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white" alt="MySQL" />
  <img src="https://img.shields.io/badge/IDE-Visual%20Studio-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white" alt="Visual Studio" />
</p>

<p align="center">
  <a href="#-fitur-unggulan">Fitur Unggulan</a> •
  <a href="#-arsitektur-sistem">Arsitektur</a> •
  <a href="#-shortcut-keyboard">Shortcut</a> •
  <a href="#-cara-menjalankan">Cara Menjalankan</a> •
  <a href="#-akun-bawaan">Akun Bawaan</a>
</p>

</div>

---

## ✨ Fitur Unggulan

<table>
  <tr>
    <td width="50%" valign="top">
      <h3>🎨 Desain UI Modern & Responsif</h3>
      <ul>
        <li><b>Rounded UI & Hover Grid</b> — tombol membulat halus, efek hover baris tabel, dan double-buffered anti-flicker.</li>
        <li><b>Collapsible Sidebar (<code>Ctrl+B</code>)</b> — sidebar bisa dilipat jadi mode ikon ringkas untuk ruang kerja lebih luas.</li>
        <li><b>Dashboard Analitik</b> — kartu ringkasan, grafik aktivitas, dan pantauan keterlambatan real-time.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>🔔 Notifikasi & Pengingat WhatsApp</h3>
      <ul>
        <li><b>Badge Lonceng Header</b> — otomatis menghitung jumlah buku jatuh tempo hari ini &amp; terlambat.</li>
        <li><b>1-Klik Pengingat WA</b> — otomatis menyusun pesan pengingat lengkap dengan nama anggota, judul buku, hari telat, dan nominal denda.</li>
        <li><b>Salin / Buka WhatsApp</b> langsung ke nomor anggota.</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%" valign="top">
      <h3>📚 Master Data & Transaksi Lengkap</h3>
      <ul>
        <li><b>5 Master Data</b> — Anggota, Kategori, Penerbit, Buku (dengan gambar sampul), dan Petugas.</li>
        <li><b>📷 Scan Cepat ID Buku</b> — ketik atau scan barcode ID buku + <code>Enter</code> langsung masuk keranjang peminjaman.</li>
        <li><b>Transaksi Aman</b> — Peminjaman, Pengembalian (parsial/penuh), hitung denda otomatis, Perpanjangan, Pembatalan (Admin), dan Cetak Bukti.</li>
      </ul>
    </td>
    <td width="50%" valign="top">
      <h3>⚙️ Pengaturan Dinamis, Laporan & Backup</h3>
      <ul>
        <li><b>Menu Pengaturan (Admin)</b> — ubah lama pinjam, denda/hari, maks buku, &amp; kop instansi langsung dari aplikasi (tersimpan di DB).</li>
        <li><b>💾 Backup Database 1-Klik</b> — ekspor seluruh struktur &amp; data MySQL ke file <code>.sql</code>.</li>
        <li><b>6 Laporan + Kartu Anggota</b> — filter tanggal/status, Pratinjau Cetak / PDF, dan Ekspor CSV (Excel).</li>
      </ul>
    </td>
  </tr>
</table>

---

## 🏗️ Arsitektur Sistem

```mermaid
flowchart LR
    Login["FormLogin.vb<br/>(Auth + dbconfig.json)"] --> Menu["MenuUtama.vb<br/>(Collapsible Sidebar + Bell)"]
    Menu --> Dash["PanelDashboard.vb<br/>(KPI & Grafik)"]
    Menu --> Master["MasterPanel.vb<br/>+ MasterConfigs.vb"]
    Menu --> Tx["TransaksiPanel.vb<br/>(Pinjam, Kembali, Scan ID)"]
    Menu --> Lap["LaporanPanel.vb<br/>(6 Laporan, PDF, CSV, Kartu)"]
    Menu --> Set["PanelPengaturan.vb<br/>(Aturan, Instansi, Backup SQL)"]
    Menu --> Bell["NotifikasiTerlambatDialog.vb<br/>(Pengingat WhatsApp)"]

    Dash & Master & Tx & Lap & Set & Bell --> DB["Db.vb + DbSchema.vb<br/>(MySqlConnector + Auto-Index)"]
    DB --> MySQL[("MySQL Database<br/>+ Stok Triggers")]
```

---

## ⌨️ Shortcut Keyboard

| Shortcut | Fungsi |
| :---: | :--- |
| `Ctrl + F` | Langsung fokus ke kotak **Pencarian** pada halaman aktif |
| `Ctrl + B` | Lipat / buka **Sidebar** (mode ikon ringkas vs penuh) |
| `F5` | **Refresh** data pada halaman yang sedang dibuka |
| `Enter` *(di kotak Scan ID)* | Tambahkan buku langsung ke keranjang peminjaman |

---

## 🚀 Cara Menjalankan

1. **Nyalakan MySQL** (via XAMPP / Laragon / MySQL Server).
2. **Import database** dari file [`AppPerpusVB/database/db_perpustakaan_new.sql`](AppPerpusVB/database/db_perpustakaan_new.sql).
3. **Buka solusi** [`AppPerpusVB/AppPerpusVB.sln`](AppPerpusVB/AppPerpusVB.sln) di Visual Studio (pastikan workload **.NET desktop development** & **.NET 10 SDK** terpasang).
4. **Tekan `F5`** untuk menjalankan aplikasi (NuGet `MySqlConnector` akan ter-restore otomatis).
5. **Atur Koneksi DB (Opsional):** klik link **"Pengaturan Koneksi Database"** di halaman Login untuk menyesuaikan Host, Port, Nama Database, User, atau Password (tersimpan otomatis di `dbconfig.json`).

---

## 🔐 Akun Bawaan

| Role | Username | Password | Hak Akses |
| :---: | :---: | :---: | :--- |
| **Admin** | `admin` | `admin` | Penuh (Master, Transaksi, Semua Laporan, Log Aktivitas, Pengaturan & Backup DB) |
| **User** | `teguh` | `teguh` | Dashboard, Transaksi Peminjaman & Pengembalian, Laporan Operasional |

> *Catatan keamanan: akun bawaan MD5 otomatis di-upgrade ke hash salted PBKDF2 saat pertama kali login (`PasswordHasher.vb`).*

---

<div align="center">
  <img src="https://capsule-render.vercel.app/api?type=waving&color=0:1a232e,100:009999&height=110&section=footer" width="100%" />
</div>
