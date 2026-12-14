Imports MySqlConnector

Friend Class CartItem
    Public Property IdBuku As String = ""
    Public Property Judul As String = ""
    Public Property Pengarang As String = ""
    Public Property Penerbit As String = ""
    Public Property Stok As Integer = 0
    Public Property Jumlah As Integer = 0
End Class

''' <summary>Form tambah peminjaman: pilih anggota, kumpulkan buku di daftar, lalu simpan.</summary>
Public Class FormPeminjamanBaru
    Inherits UserControl

    Private ReadOnly onDone As Action
    Private ReadOnly cart As New List(Of CartItem)()
    Private idAnggota As String = ""
    Private aktifAnggota As Integer = 0
    Private terlambatAnggota As Integer = 0
    Private ReadOnly lblKuota As New Label With {.AutoSize = True, .MaximumSize = New Size(300, 0), .ForeColor = Theme.TextMuted}
    Private bukuDipilih As CartItem = Nothing

    Private ReadOnly txtId As New TextBox With {.ReadOnly = True, .Width = 300, .Font = Theme.BaseFont}
    Private ReadOnly dtpPinjam As New DateTimePicker With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy", .Width = 160, .Font = Theme.BaseFont}
    Private ReadOnly txtKembali As New TextBox With {.ReadOnly = True, .Width = 160, .Font = Theme.BaseFont}
    Private ReadOnly txtAnggota As New TextBox With {.ReadOnly = True, .Width = 200, .Font = Theme.BaseFont, .PlaceholderText = "Pilih Anggota"}
    Private ReadOnly btnAnggota As Button = Theme.MakeButton("PILIH", Theme.Teal, 90)
    Private ReadOnly txtBuku As New TextBox With {.ReadOnly = True, .Width = 200, .Font = Theme.BaseFont, .PlaceholderText = "Pilih Buku"}
    Private ReadOnly btnBuku As Button = Theme.MakeButton("PILIH", Theme.Teal, 90)
    Private ReadOnly txtScan As New TextBox With {.Width = 300, .Font = Theme.BaseFont, .PlaceholderText = "Scan / ketik ID Buku lalu tekan Enter"}
    Private ReadOnly lblInfoBuku As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .MaximumSize = New Size(300, 0)}
    Private ReadOnly nudJumlah As New NumericUpDown With {.Minimum = 1, .Maximum = 9999, .Value = 1, .Width = 100, .Font = Theme.BaseFont}
    Private ReadOnly btnTambah As Button = Theme.MakeButton("TAMBAH KE DAFTAR", Theme.Teal, 200)

    Private ReadOnly grid As New DataGridView()
    Private ReadOnly lblTotal As New Label With {.AutoSize = True, .Font = Theme.BoldFont, .ForeColor = Theme.TextDark, .Anchor = AnchorStyles.Left}
    Private ReadOnly btnHapus As Button = Theme.MakeButton("HAPUS BUKU", Theme.Danger, 130)
    Private ReadOnly btnSave As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 120)
    Private ReadOnly btnCancel As Button = Theme.MakeButton("BATAL", Theme.Gray, 120)

    Public Sub New(done As Action)
        onDone = done
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 2, .Padding = New Padding(0)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 500.0F))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        root.Controls.Add(New Label With {
            .Text = "Tambah Data Peminjaman Perpustakaan", .Font = Theme.SubTitleFont,
            .ForeColor = Theme.Teal, .AutoSize = True, .Margin = New Padding(0, 0, 0, 12)}, 0, 0)
        root.SetColumnSpan(root.GetControlFromPosition(0, 0), 2)

        ' ---- kiri: data peminjaman & pilih buku ----
        Dim left As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(20), .AutoScroll = True, .Margin = New Padding(0, 0, 16, 0)}
        Theme.HideScrollBars(left)
        Dim t As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 2}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130.0F))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim row As Integer = 0
        AddRow(t, row, "ID Peminjaman", txtId)
        AddRow(t, row, "Tanggal Pinjam", dtpPinjam)
        AddRow(t, row, "Tanggal Kembali", txtKembali)
        AddRow(t, row, "Anggota", Pair(txtAnggota, btnAnggota))
        AddRow(t, row, "", lblKuota)
        t.Controls.Add(New Label With {.Text = "Pilih buku yang dipinjam", .Font = Theme.BoldFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 16, 0, 6)}, 0, row)
        t.SetColumnSpan(t.GetControlFromPosition(0, row), 2)
        row += 1
        AddRow(t, row, "Scan Cepat ID", txtScan)
        AddRow(t, row, "Buku", Pair(txtBuku, btnBuku))
        AddRow(t, row, "", lblInfoBuku)
        AddRow(t, row, "Jumlah Pinjam", nudJumlah)
        AddRow(t, row, "", btnTambah)
        left.Controls.Add(t)
        root.Controls.Add(left, 0, 1)

        ' ---- kanan: daftar buku ----
        Dim right As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .BackColor = Color.White, .Padding = New Padding(20)}
        right.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        right.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        right.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        right.RowStyles.Add(New RowStyle(SizeType.Absolute, 56.0F))
        right.Controls.Add(New Label With {.Text = "Daftar Buku yang Dipinjam", .Font = Theme.BoldFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 0, 0, 8)}, 0, 0)

        Theme.StyleGrid(grid)
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .Width = 50, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})
        For Each h As String In New String() {"ID Buku", "Judul", "Pengarang", "Penerbit", "Jumlah"}
            grid.Columns.Add(h, h)
        Next
        right.Controls.Add(grid, 0, 1)

        Dim bottom As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 1}
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim pnlHapus As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Anchor = AnchorStyles.Left}
        pnlHapus.Controls.Add(btnHapus)
        Dim pnlAksi As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Anchor = AnchorStyles.Right}
        pnlAksi.Controls.AddRange(New Control() {btnSave, btnCancel})
        Dim pnlKiri As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Anchor = AnchorStyles.Left, .Dock = DockStyle.Fill}
        pnlKiri.Controls.Add(lblTotal)
        lblTotal.Margin = New Padding(0, 10, 16, 0)
        pnlKiri.Controls.Add(pnlHapus)
        bottom.Controls.Add(pnlKiri, 0, 0)
        bottom.Controls.Add(pnlAksi, 2, 0)
        right.Controls.Add(bottom, 0, 2)
        root.Controls.Add(right, 1, 1)

        Controls.Add(root)

        AddHandler dtpPinjam.ValueChanged, Sub(s, e) HitungKembali()
        AddHandler btnAnggota.Click, Sub(s, e) PilihAnggota()
        AddHandler btnBuku.Click, Sub(s, e) PilihBuku()
        AddHandler txtScan.KeyDown,
            Sub(s, e)
                If e.KeyCode = Keys.Enter Then
                    e.SuppressKeyPress = True
                    ScanCepatBuku()
                End If
            End Sub
        AddHandler btnTambah.Click, Sub(s, e) TambahKeDaftar()
        AddHandler btnHapus.Click, Sub(s, e) HapusDariDaftar()
        AddHandler btnSave.Click, Sub(s, e) Simpan()
        AddHandler btnCancel.Click, Sub(s, e) onDone()

        HitungKembali()
        RefreshDaftar()
        Try
            txtId.Text = NextId("peminjaman", "ID_Peminjaman", "PM", 4)
        Catch ex As Exception
            Theme.Fail("Gagal membuat ID peminjaman." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Shared Function Pair(tb As TextBox, btn As Button) As Control
        Dim fl As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False}
        tb.Margin = New Padding(0, 0, 8, 0)
        btn.Margin = New Padding(0)
        fl.Controls.Add(tb)
        fl.Controls.Add(btn)
        Return fl
    End Function

    Private Shared Sub AddRow(t As TableLayoutPanel, ByRef row As Integer, text As String, ctl As Control)
        Dim lbl As New Label With {.Text = text, .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 10, 12, 0)}
        ctl.Margin = New Padding(0, 4, 0, 8)
        t.Controls.Add(lbl, 0, row)
        t.Controls.Add(ctl, 1, row)
        row += 1
    End Sub

    Private Function TotalDiDaftar() As Integer
        Dim n As Integer = 0
        For Each c As CartItem In cart
            n += c.Jumlah
        Next
        Return n
    End Function

    Private Function Diblokir() As Boolean
        Return Aturan.BlokirJikaTerlambat AndAlso terlambatAnggota > 0
    End Function

    Private Sub MuatStatusAnggota()
        aktifAnggota = 0
        terlambatAnggota = 0
        If idAnggota <> "" Then
            Try
                Dim dt As DataTable = Db.GetTable(
                    "SELECT COALESCE(SUM(" & SqlFrag.Sisa("d") & "), 0) AS Aktif, " &
                    "COALESCE(SUM(CASE WHEN pm.Tanggal_Pengembalian < @t THEN 1 ELSE 0 END), 0) AS Terlambat " &
                    "FROM detail_peminjaman d INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman " &
                    "WHERE pm.ID_Anggota = @a AND d.Status_Peminjaman = 'Sedang dipinjam'",
                    Db.P("@t", Date.Today), Db.P("@a", idAnggota))
                aktifAnggota = Convert.ToInt32(dt.Rows(0)("Aktif"))
                terlambatAnggota = Convert.ToInt32(dt.Rows(0)("Terlambat"))
            Catch ex As Exception
                Theme.Fail("Gagal memeriksa status anggota." & vbCrLf & ex.Message)
            End Try
        End If
        UpdateKuota()
    End Sub

    Private Sub UpdateKuota()
        If idAnggota = "" Then
            lblKuota.Text = ""
            Return
        End If
        If Diblokir() Then
            lblKuota.ForeColor = Theme.Danger
            lblKuota.Text = "Tidak dapat meminjam: masih ada " & terlambatAnggota & " buku terlambat yang belum dikembalikan."
        Else
            Dim sisa As Integer = Aturan.MaksBukuPerAnggota - aktifAnggota - TotalDiDaftar()
            lblKuota.ForeColor = If(sisa > 0, Theme.TextMuted, Theme.Danger)
            lblKuota.Text = "Sedang dipinjam: " & aktifAnggota & " buku  |  Sisa kuota: " & Math.Max(0, sisa) &
                            " dari maks. " & Aturan.MaksBukuPerAnggota
        End If
    End Sub

    Private Sub HitungKembali()
        txtKembali.Text = dtpPinjam.Value.Date.AddDays(LamaPinjamHari).ToString("dd-MM-yyyy")
    End Sub

    Private Sub PilihAnggota()
        Dim cols As New List(Of GridCol) From {
            New GridCol("ID Anggota", "ID_Anggota"),
            New GridCol("Nama", "Nama_Anggota"),
            New GridCol("Email", "Email"),
            New GridCol("Telepon", "Telepon")
        }
        Using dlg As New PickerDialog("Pilih Anggota",
                "SELECT ID_Anggota, Nama_Anggota, Email, Telepon FROM anggota", "",
                New String() {"ID_Anggota", "Nama_Anggota", "Email"}, "Nama_Anggota", cols)
            If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Dim r As DataRow = dlg.SelectedRow
            idAnggota = r("ID_Anggota").ToString()
            txtAnggota.Text = idAnggota & " - " & r("Nama_Anggota").ToString()
            MuatStatusAnggota()
        End Using
    End Sub

    Private Sub ScanCepatBuku()
        Dim kode As String = txtScan.Text.Trim()
        If kode = "" Then Return
        Try
            Dim dt As DataTable = Db.GetTable(
                "SELECT bk.ID_Buku, bk.Judul_Buku, bk.Pengarang_Buku, pnb.Nama_Penerbit, bk.Stok " &
                "FROM buku bk INNER JOIN penerbit pnb ON pnb.ID_Penerbit = bk.ID_Penerbit " &
                "WHERE bk.ID_Buku = @id LIMIT 1",
                Db.P("@id", kode))
            If dt.Rows.Count = 0 Then
                Theme.Toast("ID Buku '" & kode & "' tidak ditemukan", Tone.Peringatan)
                txtScan.SelectAll()
                Return
            End If
            Dim r As DataRow = dt.Rows(0)
            Dim stok As Integer = Convert.ToInt32(r("Stok"))
            If stok <= 0 Then
                Theme.Warn("Stok buku '" & r("Judul_Buku").ToString() & "' sedang habis.")
                txtScan.Clear()
                Return
            End If
            bukuDipilih = New CartItem With {
                .IdBuku = r("ID_Buku").ToString(),
                .Judul = r("Judul_Buku").ToString(),
                .Pengarang = r("Pengarang_Buku").ToString(),
                .Penerbit = r("Nama_Penerbit").ToString(),
                .Stok = stok
            }
            nudJumlah.Value = 1
            TambahKeDaftar()
            txtScan.Clear()
            txtScan.Focus()
        Catch ex As Exception
            Theme.Fail("Gagal mencari buku." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub PilihBuku()
        Dim cols As New List(Of GridCol) From {
            New GridCol("ID Buku", "ID_Buku"),
            New GridCol("Judul", "Judul_Buku"),
            New GridCol("Pengarang", "Pengarang_Buku"),
            New GridCol("Penerbit", "Nama_Penerbit"),
            New GridCol("Stok", "Stok")
        }
        Using dlg As New PickerDialog("Pilih Buku",
                "SELECT bk.ID_Buku, bk.Judul_Buku, bk.Pengarang_Buku, pnb.Nama_Penerbit, bk.Stok " &
                "FROM buku bk INNER JOIN penerbit pnb ON pnb.ID_Penerbit = bk.ID_Penerbit", "",
                New String() {"bk.Judul_Buku", "bk.Pengarang_Buku"}, "bk.Judul_Buku", cols)
            If dlg.ShowDialog(FindForm()) <> DialogResult.OK Then Return
            Dim r As DataRow = dlg.SelectedRow
            bukuDipilih = New CartItem With {
                .IdBuku = r("ID_Buku").ToString(),
                .Judul = r("Judul_Buku").ToString(),
                .Pengarang = r("Pengarang_Buku").ToString(),
                .Penerbit = r("Nama_Penerbit").ToString(),
                .Stok = Convert.ToInt32(r("Stok"))
            }
            txtBuku.Text = bukuDipilih.IdBuku & " - " & bukuDipilih.Judul
            lblInfoBuku.Text = bukuDipilih.Pengarang & " | " & bukuDipilih.Penerbit & vbCrLf & "Stok tersedia: " & bukuDipilih.Stok
            nudJumlah.Value = 1
        End Using
    End Sub

    Private Sub TambahKeDaftar()
        If bukuDipilih Is Nothing Then
            Theme.Toast("Pilih buku terlebih dahulu", Tone.Peringatan)
            Return
        End If
        Dim jml As Integer = CInt(nudJumlah.Value)
        Dim ada As CartItem = cart.Find(Function(x) x.IdBuku = bukuDipilih.IdBuku)
        Dim totalBaru As Integer = jml + If(ada IsNot Nothing, ada.Jumlah, 0)

        If idAnggota = "" Then
            Theme.Warn("Silahkan pilih anggota terlebih dahulu.")
            Return
        End If
        If Diblokir() Then
            Theme.Warn("Anggota ini tidak dapat meminjam karena masih memiliki " & terlambatAnggota & " buku terlambat." & vbCrLf &
                       "Silahkan proses pengembalian dan denda terlebih dahulu.")
            Return
        End If
        Dim sisaKuota As Integer = Aturan.MaksBukuPerAnggota - aktifAnggota - TotalDiDaftar()
        If jml > sisaKuota Then
            Theme.Warn("Batas peminjaman tercapai." & vbCrLf &
                       "Maksimal " & Aturan.MaksBukuPerAnggota & " buku per anggota. Sedang dipinjam: " & aktifAnggota &
                       ", sudah di daftar: " & TotalDiDaftar() & ", sisa kuota: " & Math.Max(0, sisaKuota) & ".")
            Return
        End If

        If totalBaru > bukuDipilih.Stok Then
            MessageBox.Show("Stok Buku Tidak Tersedia !" & vbCrLf & "Stok tersisa: " & bukuDipilih.Stok &
                            If(ada IsNot Nothing, " (sudah ada " & ada.Jumlah & " di daftar)", ""),
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If ada IsNot Nothing Then
            ada.Jumlah = totalBaru
        Else
            bukuDipilih.Jumlah = jml
            cart.Add(bukuDipilih)
        End If

        bukuDipilih = Nothing
        txtBuku.Text = ""
        lblInfoBuku.Text = ""
        nudJumlah.Value = 1
        RefreshDaftar()
    End Sub

    Private Sub HapusDariDaftar()
        If grid.SelectedRows.Count = 0 Then
            Theme.Warn("Pilih dahulu buku yang akan dihapus dari daftar")
            Return
        End If
        If Not Theme.Ask("Apakah yakin ingin menghapus data ini ?", "Konfirmasi Hapus Data") Then Return
        cart.RemoveAt(grid.SelectedRows(0).Index)
        RefreshDaftar()
    End Sub

    Private Sub RefreshDaftar()
        grid.Rows.Clear()
        Dim total As Integer = 0
        For i As Integer = 0 To cart.Count - 1
            Dim c As CartItem = cart(i)
            grid.Rows.Add((i + 1).ToString(), c.IdBuku, c.Judul, c.Pengarang, c.Penerbit, c.Jumlah.ToString())
            total += c.Jumlah
        Next
        grid.ClearSelection()
        lblTotal.Text = "Total dipinjam: " & total
        UpdateKuota()
        btnHapus.Enabled = cart.Count > 0
        btnSave.Enabled = cart.Count > 0
    End Sub

    Private Sub Simpan()
        If idAnggota = "" Then
            Theme.Toast("Pilih anggota terlebih dahulu", Tone.Peringatan)
            Return
        End If
        If cart.Count = 0 Then
            Theme.Toast("Tambahkan buku yang akan dipinjam", Tone.Peringatan)
            Return
        End If
        If Diblokir() Then
            Theme.Warn("Anggota ini tidak dapat meminjam karena masih memiliki buku terlambat.")
            Return
        End If

        Try
            Dim idBaru As String = NextId("peminjaman", "ID_Peminjaman", "PM", 4)
            Dim tglPinjam As Date = dtpPinjam.Value.Date
            Dim tglKembali As Date = tglPinjam.AddDays(LamaPinjamHari)
            Dim total As Integer = 0
            For Each c As CartItem In cart
                total += c.Jumlah
            Next

            Using conn As MySqlConnection = Db.Open()
                Using tx As MySqlTransaction = conn.BeginTransaction()
                    ' cek ulang kuota anggota (data bisa berubah sejak anggota dipilih)
                    Dim aktifSekarang As Object = ScalarTx(conn, tx,
                        "SELECT COALESCE(SUM(" & SqlFrag.Sisa("d") & "), 0) FROM detail_peminjaman d " &
                        "INNER JOIN peminjaman pm ON pm.ID_Peminjaman = d.ID_Peminjaman " &
                        "WHERE pm.ID_Anggota = @a AND d.Status_Peminjaman = 'Sedang dipinjam'", Db.P("@a", idAnggota))
                    If Convert.ToInt32(aktifSekarang) + total > Aturan.MaksBukuPerAnggota Then
                        Theme.Warn("Batas peminjaman tercapai. Maksimal " & Aturan.MaksBukuPerAnggota & " buku per anggota." & vbCrLf &
                                   "Sedang dipinjam saat ini: " & Convert.ToInt32(aktifSekarang))
                        Return
                    End If

                    ' cek ulang stok (terkunci) sebelum menyimpan
                    For Each c As CartItem In cart
                        Dim stok As Object = ScalarTx(conn, tx, "SELECT Stok FROM buku WHERE ID_Buku = @b FOR UPDATE", Db.P("@b", c.IdBuku))
                        Dim sisa As Integer = If(stok Is Nothing OrElse IsDBNull(stok), 0, Convert.ToInt32(stok))
                        If c.Jumlah > sisa Then
                            Theme.Warn("Stok buku '" & c.Judul & "' tidak mencukupi." & vbCrLf & "Stok tersisa: " & sisa)
                            Return
                        End If
                    Next

                    ExecuteTx(conn, tx,
                        "INSERT INTO peminjaman (ID_Peminjaman, Tanggal_Peminjaman, Tanggal_Pengembalian, Total_Pinjam, ID_Anggota, ID_User) " &
                        "VALUES (@id, @tp, @tk, @tot, @agt, @usr)",
                        Db.P("@id", idBaru), Db.P("@tp", tglPinjam), Db.P("@tk", tglKembali),
                        Db.P("@tot", total), Db.P("@agt", idAnggota), Db.P("@usr", Session.UserId))

                    For Each c As CartItem In cart
                        ExecuteTx(conn, tx,
                            "INSERT INTO detail_peminjaman (ID_Peminjaman, ID_Buku, Jumlah_Pinjam, Status_Peminjaman) " &
                            "VALUES (@id, @b, @j, 'Sedang dipinjam')",
                            Db.P("@id", idBaru), Db.P("@b", c.IdBuku), Db.P("@j", c.Jumlah))
                    Next

                    tx.Commit()
                End Using
            End Using

            If Theme.Ask("Data peminjaman berhasil disimpan." & vbCrLf & "Cetak bukti peminjaman sekarang?", "Peminjaman Tersimpan") Then
                BuktiTransaksi.CetakPeminjaman(FindForm(), idBaru)
            End If
            onDone()
        Catch ex As MySqlException
            Theme.Fail("Data peminjaman gagal disimpan." & vbCrLf & ex.Message)
        End Try
    End Sub

End Class
