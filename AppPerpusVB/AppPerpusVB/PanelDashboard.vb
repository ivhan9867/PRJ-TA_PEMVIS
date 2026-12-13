Imports System.Globalization

''' <summary>
''' Halaman Dashboard sederhana: 4 kartu ringkasan, tombol pintas, dan tabel peminjaman terbaru.
''' </summary>
Public Class PanelDashboard
    Inherits UserControl

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private ReadOnly onNav As Action(Of String)

    Private ReadOnly lblAnggota As New Label With {.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold), .ForeColor = Theme.Teal, .AutoSize = True, .Text = "0"}
    Private ReadOnly lblBuku As New Label With {.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(41, 128, 185), .AutoSize = True, .Text = "0"}
    Private ReadOnly lblPinjam As New Label With {.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold), .ForeColor = Theme.Amber, .AutoSize = True, .Text = "0"}
    Private ReadOnly lblKembali As New Label With {.Font = New Font("Segoe UI", 22.0F, FontStyle.Bold), .ForeColor = Color.FromArgb(39, 174, 96), .AutoSize = True, .Text = "0"}
    Private ReadOnly gridTerbaru As New DataGridView()

    Public Sub New(navigate As Action(Of String))
        onNav = navigate
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Dock = DockStyle.Fill
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim root As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4,
            .Padding = New Padding(24, 18, 24, 18)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 120.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        ' 1. Header sapaan
        Dim hdr As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .Margin = New Padding(0, 0, 0, 12)}
        hdr.Controls.Add(New Label With {.Text = "Selamat datang, " & Session.NamaUser, .Font = Theme.TitleFont, .ForeColor = Theme.TextDark, .AutoSize = True})
        hdr.Controls.Add(New Label With {.Text = Date.Now.ToString("dddd, d MMMM yyyy", Idn) & "  -  " & LaporanInfo.Instansi, .ForeColor = Theme.TextMuted, .AutoSize = True, .Margin = New Padding(0, 2, 0, 0)})
        root.Controls.Add(hdr, 0, 0)

        ' 2. Empat kartu ringkasan
        Dim cards As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 1, .Margin = New Padding(0, 0, 0, 14)}
        For i As Integer = 0 To 3
            cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        cards.Controls.Add(MakeCard("Total Anggota", lblAnggota, Theme.Teal), 0, 0)
        cards.Controls.Add(MakeCard("Total Judul Buku", lblBuku, Color.FromArgb(41, 128, 185)), 1, 0)
        cards.Controls.Add(MakeCard("Sedang Dipinjam", lblPinjam, Theme.Amber), 2, 0)
        cards.Controls.Add(MakeCard("Total Pengembalian", lblKembali, Color.FromArgb(39, 174, 96)), 3, 0)
        root.Controls.Add(cards, 0, 1)

        ' 3. Tombol pintas
        Dim aksi As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .WrapContents = True, .Margin = New Padding(0, 0, 0, 14)}
        Dim btnPinjam As Button = Theme.MakeButton("+ PEMINJAMAN", Theme.Teal, 160)
        Dim btnKembali As Button = Theme.MakeButton("+ PENGEMBALIAN", Theme.TealDark, 170)
        AddHandler btnPinjam.Click, Sub(s, e) Go("peminjaman_baru")
        AddHandler btnKembali.Click, Sub(s, e) Go("pengembalian_baru")
        aksi.Controls.Add(btnPinjam)
        aksi.Controls.Add(btnKembali)
        If Session.IsAdmin Then
            Dim btnAnggota As Button = Theme.MakeButton("+ ANGGOTA", Theme.Gray, 140)
            Dim btnBuku As Button = Theme.MakeButton("+ BUKU", Theme.Gray, 120)
            AddHandler btnAnggota.Click, Sub(s, e) Go("anggota_baru")
            AddHandler btnBuku.Click, Sub(s, e) Go("buku_baru")
            aksi.Controls.Add(btnAnggota)
            aksi.Controls.Add(btnBuku)
        End If
        root.Controls.Add(aksi, 0, 2)

        ' 4. Tabel peminjaman terbaru
        Dim pnlGrid As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .BackColor = Color.White, .Padding = New Padding(16)}
        pnlGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlGrid.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        pnlGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        pnlGrid.Controls.Add(New Label With {.Text = "Peminjaman Terbaru", .Font = Theme.SubTitleFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 0, 0, 10)}, 0, 0)

        Theme.StyleGrid(gridTerbaru)
        For Each h As String In New String() {"ID Pinjam", "Anggota", "Judul Buku", "Tgl Pinjam", "Batas Kembali", "Status"}
            gridTerbaru.Columns.Add(h, h)
        Next
        pnlGrid.Controls.Add(gridTerbaru, 0, 1)
        root.Controls.Add(pnlGrid, 0, 3)

        Controls.Add(root)
        LoadData()
    End Sub

    Private Shared Function MakeCard(title As String, valLabel As Label, accent As Color) As Panel
        Dim card As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(0, 0, 12, 0), .Padding = New Padding(16, 12, 12, 12)}
        Dim bar As New Panel With {.Dock = DockStyle.Left, .Width = 5, .BackColor = accent}
        Dim content As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .Padding = New Padding(10, 4, 0, 0)}
        content.Controls.Add(New Label With {.Text = title, .ForeColor = Theme.TextMuted, .Font = Theme.BoldFont, .AutoSize = True})
        content.Controls.Add(valLabel)
        card.Controls.Add(content)
        card.Controls.Add(bar)
        Return card
    End Function

    Private Sub Go(key As String)
        If onNav IsNot Nothing Then onNav(key)
    End Sub

    Private Sub LoadData()
        Try
            lblAnggota.Text = Db.ScalarInt("SELECT COUNT(*) FROM anggota").ToString("N0", Idn)
            lblBuku.Text = Db.ScalarInt("SELECT COUNT(*) FROM buku").ToString("N0", Idn)
            lblPinjam.Text = Db.ScalarInt("SELECT COALESCE(SUM(Jumlah_Pinjam), 0) FROM detail_peminjaman WHERE Status_Peminjaman = 'Sedang dipinjam'").ToString("N0", Idn)
            lblKembali.Text = Db.ScalarInt("SELECT COUNT(*) FROM pengembalian").ToString("N0", Idn)

            Dim dt As DataTable = Db.GetTable(
                "SELECT d.ID_Peminjaman, a.Nama_Anggota, b.Judul_Buku, p.Tanggal_Peminjaman, p.Tanggal_Pengembalian, d.Status_Peminjaman " &
                "FROM detail_peminjaman d " &
                "INNER JOIN peminjaman p ON p.ID_Peminjaman = d.ID_Peminjaman " &
                "INNER JOIN anggota a ON a.ID_Anggota = p.ID_Anggota " &
                "INNER JOIN buku b ON b.ID_Buku = d.ID_Buku " &
                "ORDER BY p.Tanggal_Peminjaman DESC, d.ID_Peminjaman DESC LIMIT 10")

            gridTerbaru.Rows.Clear()
            For Each r As DataRow In dt.Rows
                gridTerbaru.Rows.Add(
                    r("ID_Peminjaman").ToString(),
                    r("Nama_Anggota").ToString(),
                    r("Judul_Buku").ToString(),
                    CDate(r("Tanggal_Peminjaman")).ToString("dd-MM-yyyy"),
                    CDate(r("Tanggal_Pengembalian")).ToString("dd-MM-yyyy"),
                    r("Status_Peminjaman").ToString())
            Next
            gridTerbaru.ClearSelection()
        Catch ex As Exception
            Theme.Fail("Gagal memuat data dashboard." & vbCrLf & ex.Message)
        End Try
    End Sub

End Class
