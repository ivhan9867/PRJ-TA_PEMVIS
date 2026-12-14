Imports System.Diagnostics
Imports System.Globalization

''' <summary>
''' Dialog notifikasi keterlambatan &amp; jatuh tempo hari ini, lengkap dengan template pengingat WhatsApp.
''' </summary>
Public Class NotifikasiTerlambatDialog
    Inherits Form

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly lblInfo As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted}
    Private ReadOnly btnSalin As Button = Theme.MakeButton("SALIN PESAN WA", Theme.Teal, 165)
    Private ReadOnly btnWa As Button = Theme.MakeButton("BUKA WHATSAPP", Color.FromArgb(37, 211, 102), 165)
    Private ReadOnly btnTutup As Button = Theme.MakeButton("TUTUP", Theme.Gray, 100)
    Private data As DataTable = Nothing

    Public Shared Function HitungPerluPerhatian() As Integer
        Try
            Return Db.ScalarInt(
                "SELECT COUNT(*) FROM detail_peminjaman d " &
                "INNER JOIN peminjaman p ON p.ID_Peminjaman = d.ID_Peminjaman " &
                "WHERE d.Status_Peminjaman = 'Sedang dipinjam' AND p.Tanggal_Pengembalian <= @t",
                Db.P("@t", Date.Today))
        Catch
            Return 0
        End Try
    End Function

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = "Notifikasi Jatuh Tempo & Keterlambatan"
        ClientSize = New Size(940, 520)
        StartPosition = FormStartPosition.CenterParent
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(20)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))

        Dim hdr As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .Margin = New Padding(0, 0, 0, 10)}
        hdr.Controls.Add(New Label With {.Text = "Daftar Peminjaman Jatuh Tempo & Terlambat", .Font = Theme.SubTitleFont, .ForeColor = Theme.TextDark, .AutoSize = True})
        hdr.Controls.Add(lblInfo)
        root.Controls.Add(hdr, 0, 0)

        Theme.StyleGrid(grid)
        For Each h As String In New String() {"ID Pinjam", "Anggota", "Telepon", "Judul Buku", "Batas Kembali", "Keterangan", "Denda Berjalan"}
            grid.Columns.Add(h, h)
        Next
        root.Controls.Add(grid, 0, 1)

        Dim pnlBtn As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(0, 10, 0, 0)}
        pnlBtn.Controls.Add(btnTutup)
        pnlBtn.Controls.Add(btnWa)
        pnlBtn.Controls.Add(btnSalin)
        root.Controls.Add(pnlBtn, 0, 2)
        Controls.Add(root)

        AddHandler btnTutup.Click, Sub(s, e) Close()
        AddHandler btnSalin.Click, Sub(s, e) SalinPesan()
        AddHandler btnWa.Click, Sub(s, e) BukaWhatsApp()

        MuatData()
    End Sub

    Private Sub MuatData()
        Try
            data = Db.GetTable(
                "SELECT d.ID_Peminjaman, a.Nama_Anggota, a.Telepon, b.Judul_Buku, p.Tanggal_Pengembalian, " &
                "DATEDIFF(@t, p.Tanggal_Pengembalian) AS Hari_Telat, " &
                SqlFrag.Sisa("d") & " AS Sisa " &
                "FROM detail_peminjaman d " &
                "INNER JOIN peminjaman p ON p.ID_Peminjaman = d.ID_Peminjaman " &
                "INNER JOIN anggota a ON a.ID_Anggota = p.ID_Anggota " &
                "INNER JOIN buku b ON b.ID_Buku = d.ID_Buku " &
                "WHERE d.Status_Peminjaman = 'Sedang dipinjam' AND p.Tanggal_Pengembalian <= @t " &
                "ORDER BY Hari_Telat DESC, p.Tanggal_Pengembalian ASC",
                Db.P("@t", Date.Today))

            grid.Rows.Clear()
            For Each r As DataRow In data.Rows
                Dim telat As Integer = Convert.ToInt32(r("Hari_Telat"))
                Dim sisa As Integer = Convert.ToInt32(r("Sisa"))
                Dim ket As String = If(telat > 0, "Terlambat " & telat & " hari", "Jatuh tempo hari ini")
                Dim denda As Long = If(telat > 0, CLng(telat) * Aturan.DendaPerHari * sisa, 0)
                Dim idx As Integer = grid.Rows.Add(
                    r("ID_Peminjaman").ToString(),
                    r("Nama_Anggota").ToString(),
                    r("Telepon").ToString(),
                    r("Judul_Buku").ToString(),
                    CDate(r("Tanggal_Pengembalian")).ToString("dd-MM-yyyy"),
                    ket,
                    "Rp " & denda.ToString("N0", Idn))
                If telat > 0 Then
                    grid.Rows(idx).Cells(5).Style.ForeColor = Theme.Danger
                    grid.Rows(idx).Cells(5).Style.Font = Theme.BoldFont
                Else
                    grid.Rows(idx).Cells(5).Style.ForeColor = Theme.Amber
                    grid.Rows(idx).Cells(5).Style.Font = Theme.BoldFont
                End If
            Next

            lblInfo.Text = If(data.Rows.Count = 0,
                "Semua peminjaman dalam kondisi aman. Tidak ada yang jatuh tempo hari ini atau terlambat.",
                "Ditemukan " & data.Rows.Count & " peminjaman yang perlu ditindaklanjuti. Pilih baris untuk mengirim pengingat WhatsApp.")
            btnSalin.Enabled = data.Rows.Count > 0
            btnWa.Enabled = data.Rows.Count > 0
        Catch ex As Exception
            Theme.Fail("Gagal memuat notifikasi keterlambatan." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Function SelectedRowData() As DataRow
        If data Is Nothing OrElse grid.SelectedRows.Count = 0 Then Return Nothing
        Dim idx As Integer = grid.SelectedRows(0).Index
        If idx < 0 OrElse idx >= data.Rows.Count Then Return Nothing
        Return data.Rows(idx)
    End Function

    Private Function BuatPesan(r As DataRow) As String
        Dim nama As String = r("Nama_Anggota").ToString()
        Dim judul As String = r("Judul_Buku").ToString()
        Dim batas As String = CDate(r("Tanggal_Pengembalian")).ToString("dd MMMM yyyy", Idn)
        Dim telat As Integer = Convert.ToInt32(r("Hari_Telat"))
        Dim sisa As Integer = Convert.ToInt32(r("Sisa"))
        Dim denda As Long = If(telat > 0, CLng(telat) * Aturan.DendaPerHari * sisa, 0)

        If telat > 0 Then
            Return $"Halo {nama}, kami dari {LaporanInfo.Instansi} mengingatkan bahwa peminjaman buku ""{judul}"" (batas kembali {batas}) telah terlambat {telat} hari dengan estimasi denda Rp {denda.ToString("N0", Idn)}. Mohon segera dikembalikan ya. Terima kasih."
        Else
            Return $"Halo {nama}, kami dari {LaporanInfo.Instansi} mengingatkan bahwa peminjaman buku ""{judul}"" jatuh tempo hari ini ({batas}). Mohon dikembalikan tepat waktu atau lakukan perpanjangan. Terima kasih."
        End If
    End Function

    Private Sub SalinPesan()
        Dim r As DataRow = SelectedRowData()
        If r Is Nothing Then
            Theme.Warn("Pilih satu baris peminjaman terlebih dahulu.")
            Return
        End If
        Clipboard.SetText(BuatPesan(r))
        Theme.Toast("Pesan pengingat berhasil disalin ke clipboard")
    End Sub

    Private Sub BukaWhatsApp()
        Dim r As DataRow = SelectedRowData()
        If r Is Nothing Then
            Theme.Warn("Pilih satu baris peminjaman terlebih dahulu.")
            Return
        End If
        Dim telp As String = New String(r("Telepon").ToString().Where(AddressOf Char.IsDigit).ToArray())
        If telp.StartsWith("0") Then telp = "62" & telp.Substring(1)
        If telp = "" Then
            Theme.Warn("Nomor telepon anggota tidak tersedia.")
            Return
        End If
        Dim url As String = "https://wa.me/" & telp & "?text=" & Uri.EscapeDataString(BuatPesan(r))
        Try
            Process.Start(New ProcessStartInfo(url) With {.UseShellExecute = True})
        Catch ex As Exception
            Theme.Fail("Gagal membuka WhatsApp." & vbCrLf & ex.Message)
        End Try
    End Sub

End Class
