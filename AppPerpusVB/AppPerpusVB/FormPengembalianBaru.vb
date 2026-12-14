Imports System.Globalization
Imports MySqlConnector

''' <summary>
''' Form tambah pengembalian: pilih peminjaman aktif, tentukan jumlah buku yang dikembalikan
''' (boleh sebagian), hitung denda, simpan.
''' </summary>
Public Class FormPengembalianBaru
    Inherits UserControl

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")

    Private ReadOnly onDone As Action
    Private idPeminjaman As String = ""
    Private idBuku As String = ""
    Private jumlahPinjam As Integer = 0
    Private sisaBuku As Integer = 0
    Private tglPinjam As Date = Date.MinValue
    Private tglBatas As Date = Date.MinValue
    Private denda As Integer = 0

    Private ReadOnly txtId As New TextBox With {.ReadOnly = True, .Width = 380, .Font = Theme.BaseFont}
    Private ReadOnly dtpAktual As New DateTimePicker With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy", .Width = 160, .Font = Theme.BaseFont}
    Private ReadOnly btnPilih As Button = Theme.MakeButton("PILIH PEMINJAMAN", Theme.Teal, 190)
    Private ReadOnly txtIdPinjam As New TextBox With {.ReadOnly = True, .Width = 380, .Font = Theme.BaseFont}
    Private ReadOnly txtTglPinjam As New TextBox With {.ReadOnly = True, .Width = 160, .Font = Theme.BaseFont}
    Private ReadOnly txtTglBatas As New TextBox With {.ReadOnly = True, .Width = 160, .Font = Theme.BaseFont}
    Private ReadOnly txtAnggota As New TextBox With {.ReadOnly = True, .Width = 380, .Font = Theme.BaseFont}
    Private ReadOnly txtBuku As New TextBox With {.ReadOnly = True, .Width = 380, .Font = Theme.BaseFont}
    Private ReadOnly txtStatusBuku As New TextBox With {.ReadOnly = True, .Width = 380, .Font = Theme.BaseFont}
    Private ReadOnly nudJumlah As New NumericUpDown With {.Minimum = 1, .Maximum = 1, .Value = 1, .Width = 100, .Font = Theme.BaseFont}
    Private ReadOnly lblInfoDenda As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Font = Theme.BoldFont}
    Private ReadOnly txtDenda As New TextBox With {.ReadOnly = True, .Width = 160, .Font = Theme.BoldFont, .Text = "Rp 0"}
    Private ReadOnly btnSave As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 120)
    Private ReadOnly btnCancel As Button = Theme.MakeButton("BATAL", Theme.Gray, 120)

    Public Sub New(done As Action)
        onDone = done
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim root As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True}
        Theme.HideScrollBars(root)
        Dim card As New Panel With {
            .Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.White, .Padding = New Padding(28)}
        Dim t As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 2}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        t.Controls.Add(New Label With {
            .Text = "Tambah Data Pengembalian Perpustakaan", .Font = Theme.SubTitleFont,
            .ForeColor = Theme.Teal, .AutoSize = True, .Margin = New Padding(0, 0, 0, 16)}, 0, 0)
        t.SetColumnSpan(t.GetControlFromPosition(0, 0), 2)

        Dim row As Integer = 1
        AddRow(t, row, "ID Pengembalian", txtId)
        AddRow(t, row, "Tanggal Dikembalikan", dtpAktual)
        AddRow(t, row, "", btnPilih)
        AddRow(t, row, "ID Peminjaman", txtIdPinjam)
        AddRow(t, row, "Tanggal Pinjam", txtTglPinjam)
        AddRow(t, row, "Batas Kembali", txtTglBatas)
        AddRow(t, row, "Anggota", txtAnggota)
        AddRow(t, row, "Buku", txtBuku)
        AddRow(t, row, "Status Buku", txtStatusBuku)
        AddRow(t, row, "Jumlah Dikembalikan", nudJumlah)
        AddRow(t, row, "Keterangan", lblInfoDenda)
        AddRow(t, row, "Denda", txtDenda)

        Dim pnlBtn As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Margin = New Padding(0, 16, 0, 0)}
        pnlBtn.Controls.AddRange(New Control() {btnSave, btnCancel})
        t.Controls.Add(pnlBtn, 1, row)

        card.Controls.Add(t)
        root.Controls.Add(card)
        Controls.Add(root)

        AddHandler dtpAktual.ValueChanged, Sub(s, e) HitungDenda()
        AddHandler nudJumlah.ValueChanged, Sub(s, e) HitungDenda()
        AddHandler btnPilih.Click, Sub(s, e) PilihPeminjaman()
        AddHandler btnSave.Click, Sub(s, e) Simpan()
        AddHandler btnCancel.Click, Sub(s, e) onDone()

        HitungDenda()
        Try
            txtId.Text = NextId("pengembalian", "ID_Pengembalian", "PN", 4)
        Catch ex As Exception
            Theme.Fail("Gagal membuat ID pengembalian." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Shared Sub AddRow(t As TableLayoutPanel, ByRef row As Integer, text As String, ctl As Control)
        Dim lbl As New Label With {.Text = text, .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 10, 12, 0)}
        ctl.Margin = New Padding(0, 4, 0, 8)
        t.Controls.Add(lbl, 0, row)
        t.Controls.Add(ctl, 1, row)
        row += 1
    End Sub

    Private Sub PilihPeminjaman()
        Dim cols As New List(Of GridCol) From {
            New GridCol("ID Peminjaman", "ID_Peminjaman"),
            New GridCol("Tgl Pinjam", "Tanggal_Peminjaman"),
            New GridCol("Tgl Kembali", "Tanggal_Pengembalian"),
            New GridCol("Anggota", "Nama_Anggota"),
            New GridCol("ID Buku", "ID_Buku"),
            New GridCol("Judul", "Judul_Buku"),
            New GridCol("Dipinjam", "Jumlah_Pinjam"),
            New GridCol("Belum Kembali", "Sisa")
        }
        Dim sql As String =
            "SELECT pmd.ID_Peminjaman, pm.Tanggal_Peminjaman, pm.Tanggal_Pengembalian, pm.ID_Anggota, agt.Nama_Anggota, " &
            "bk.ID_Buku, bk.Judul_Buku, bk.Pengarang_Buku, pnb.Nama_Penerbit, pmd.Jumlah_Pinjam, " & SqlFrag.Sisa("pmd") & " AS Sisa " &
            "FROM detail_peminjaman pmd " &
            "INNER JOIN peminjaman pm ON pm.ID_Peminjaman = pmd.ID_Peminjaman " &
            "INNER JOIN anggota agt ON agt.ID_Anggota = pm.ID_Anggota " &
            "INNER JOIN buku bk ON bk.ID_Buku = pmd.ID_Buku " &
            "INNER JOIN penerbit pnb ON pnb.ID_Penerbit = bk.ID_Penerbit"

        Using dlg As New PickerDialog("Pilih Data Peminjaman (belum dikembalikan)", sql,
                "pmd.Status_Peminjaman = 'Sedang dipinjam'",
                New String() {"pmd.ID_Peminjaman", "agt.Nama_Anggota", "bk.Judul_Buku"},
                "pmd.ID_Peminjaman DESC", cols)
            If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Dim r As DataRow = dlg.SelectedRow

            Dim sisa As Integer = Convert.ToInt32(r("Sisa"))
            If sisa <= 0 Then
                Theme.Warn("Semua buku pada baris peminjaman ini sudah dikembalikan.")
                Return
            End If

            idPeminjaman = r("ID_Peminjaman").ToString()
            idBuku = r("ID_Buku").ToString()
            jumlahPinjam = Convert.ToInt32(r("Jumlah_Pinjam"))
            sisaBuku = sisa
            tglPinjam = CDate(r("Tanggal_Peminjaman")).Date
            tglBatas = CDate(r("Tanggal_Pengembalian")).Date

            txtIdPinjam.Text = idPeminjaman
            txtTglPinjam.Text = tglPinjam.ToString("dd-MM-yyyy")
            txtTglBatas.Text = tglBatas.ToString("dd-MM-yyyy")
            txtAnggota.Text = r("ID_Anggota").ToString() & " - " & r("Nama_Anggota").ToString()
            txtBuku.Text = idBuku & " - " & r("Judul_Buku").ToString()
            txtStatusBuku.Text = "Dipinjam " & jumlahPinjam & " buku, belum dikembalikan " & sisaBuku & " buku"
            nudJumlah.Maximum = sisaBuku
            nudJumlah.Value = sisaBuku
            HitungDenda()
        End Using
    End Sub

    Private Sub HitungDenda()
        denda = 0
        If idPeminjaman = "" Then
            lblInfoDenda.Text = ""
            txtDenda.Text = "Rp 0"
            Return
        End If
        Dim qty As Integer = CInt(nudJumlah.Value)
        Dim telat As Integer = (dtpAktual.Value.Date - tglBatas).Days
        If telat > 0 Then
            denda = telat * Aturan.DendaPerHari * qty
            lblInfoDenda.ForeColor = Theme.Danger
            lblInfoDenda.Text = "Telat " & telat & " hari x " & qty & " buku x Rp " & Aturan.DendaPerHari.ToString("N0", Idn)
        Else
            lblInfoDenda.ForeColor = Theme.Teal
            lblInfoDenda.Text = "Tidak Ada Denda"
        End If
        txtDenda.Text = "Rp " & denda.ToString("N0", Idn)
    End Sub

    Private Sub Simpan()
        If idPeminjaman = "" Then
            Theme.Toast("Pilih data peminjaman terlebih dahulu", Tone.Peringatan)
            Return
        End If
        If dtpAktual.Value.Date < tglPinjam Then
            Theme.Warn("Tanggal dikembalikan tidak boleh sebelum tanggal pinjam (" & tglPinjam.ToString("dd-MM-yyyy") & ")")
            Return
        End If

        Dim qty As Integer = CInt(nudJumlah.Value)
        Dim sisaSetelah As Integer = 0

        Try
            Dim idBaru As String = NextId("pengembalian", "ID_Pengembalian", "PN", 4)

            Using conn As MySqlConnection = Db.Open()
                Using tx As MySqlTransaction = conn.BeginTransaction()
                    Dim status As Object = ScalarTx(conn, tx,
                        "SELECT Status_Peminjaman FROM detail_peminjaman WHERE ID_Peminjaman = @p AND ID_Buku = @b FOR UPDATE",
                        Db.P("@p", idPeminjaman), Db.P("@b", idBuku))
                    If status Is Nothing OrElse IsDBNull(status) OrElse status.ToString() <> "Sedang dipinjam" Then
                        Theme.Warn("Buku ini sudah dikembalikan sebelumnya.")
                        Return
                    End If

                    Dim sudah As Object = ScalarTx(conn, tx,
                        "SELECT COALESCE(SUM(dpk.Jumlah_Kembali), 0) FROM pengembalian pgk " &
                        "INNER JOIN detail_pengembalian dpk ON dpk.ID_Pengembalian = pgk.ID_Pengembalian " &
                        "WHERE pgk.ID_Peminjaman = @p AND dpk.ID_Buku = @b",
                        Db.P("@p", idPeminjaman), Db.P("@b", idBuku))
                    Dim sisaDb As Integer = jumlahPinjam - Convert.ToInt32(sudah)
                    If qty > sisaDb OrElse qty < 1 Then
                        Theme.Warn("Jumlah dikembalikan melebihi sisa buku yang belum kembali (" & sisaDb & ").")
                        Return
                    End If
                    sisaSetelah = sisaDb - qty

                    ExecuteTx(conn, tx,
                        "INSERT INTO pengembalian (ID_Pengembalian, Tanggal_Dikembalikan, ID_Peminjaman, ID_User) VALUES (@id, @tgl, @p, @u)",
                        Db.P("@id", idBaru), Db.P("@tgl", dtpAktual.Value.Date), Db.P("@p", idPeminjaman), Db.P("@u", Session.UserId))

                    ExecuteTx(conn, tx,
                        "INSERT INTO detail_pengembalian (ID_Pengembalian, ID_Buku, Jumlah_Kembali, Jumlah_Denda) VALUES (@id, @b, @j, @d)",
                        Db.P("@id", idBaru), Db.P("@b", idBuku), Db.P("@j", qty), Db.P("@d", denda))

                    If sisaSetelah = 0 Then
                        ExecuteTx(conn, tx,
                            "UPDATE detail_peminjaman SET Status_Peminjaman = 'Sudah dikembalikan' WHERE ID_Peminjaman = @p AND ID_Buku = @b",
                            Db.P("@p", idPeminjaman), Db.P("@b", idBuku))
                    End If

                    tx.Commit()
                End Using
            End Using

            Dim info As String = "Pengembalian tersimpan: " & qty & " buku dikembalikan" &
                                 If(sisaSetelah > 0, ", " & sisaSetelah & " buku belum kembali.", ".")
            If denda > 0 Then
                Theme.Info(info & vbCrLf & "Denda keterlambatan yang harus dibayar: " & txtDenda.Text)
            Else
                Theme.Toast(info)
            End If
            onDone()
        Catch ex As MySqlException
            Theme.Fail("Data pengembalian gagal disimpan." & vbCrLf & ex.Message)
        End Try
    End Sub

End Class
