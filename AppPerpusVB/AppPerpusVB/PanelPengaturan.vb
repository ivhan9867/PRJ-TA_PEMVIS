Imports System.IO
Imports System.Text
Imports MySqlConnector

''' <summary>
''' Halaman Pengaturan (khusus Admin): ubah aturan peminjaman, identitas instansi/laporan,
''' dan backup database 1-klik ke file .sql.
''' </summary>
Public Class PanelPengaturan
    Inherits UserControl

    Private ReadOnly onBrandingChanged As Action
    Private ReadOnly nudLama As New NumericUpDown With {.Minimum = 1, .Maximum = 365, .Width = 110, .Font = Theme.BaseFont}
    Private ReadOnly nudDenda As New NumericUpDown With {.Minimum = 0, .Maximum = 1000000, .Increment = 500, .Width = 140, .Font = Theme.BaseFont}
    Private ReadOnly nudPerpanjang As New NumericUpDown With {.Minimum = 0, .Maximum = 20, .Width = 110, .Font = Theme.BaseFont}
    Private ReadOnly nudMaksBuku As New NumericUpDown With {.Minimum = 1, .Maximum = 50, .Width = 110, .Font = Theme.BaseFont}
    Private ReadOnly chkBlokir As New CheckBox With {.Text = "Blokir anggota yang masih memiliki buku terlambat", .AutoSize = True, .ForeColor = Theme.TextDark}

    Private ReadOnly txtUnit As New TextBox With {.Width = 360, .Font = Theme.BaseFont}
    Private ReadOnly txtUniv As New TextBox With {.Width = 360, .Font = Theme.BaseFont}
    Private ReadOnly txtAlamat As New TextBox With {.Width = 360, .Font = Theme.BaseFont}
    Private ReadOnly txtKota As New TextBox With {.Width = 220, .Font = Theme.BaseFont}
    Private ReadOnly txtTtd As New TextBox With {.Width = 360, .Font = Theme.BaseFont}
    Private ReadOnly txtJabatan As New TextBox With {.Width = 360, .Font = Theme.BaseFont}

    Public Sub New(Optional brandingChanged As Action = Nothing)
        onBrandingChanged = brandingChanged
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Dock = DockStyle.Fill
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim scroll As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .Padding = New Padding(24, 16, 24, 24)}
        Theme.HideScrollBars(scroll)
        Dim stack As New FlowLayoutPanel With {
            .Dock = DockStyle.Top, .AutoSize = True, .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False}

        stack.Controls.Add(New Label With {
            .Text = "Pengaturan Aplikasi & Database", .Font = Theme.TitleFont,
            .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 0, 0, 14)})

        ' ---- Card 1: Aturan Peminjaman ----
        Dim card1 As Panel = MakeCard("Aturan Peminjaman")
        Dim t1 As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 2, .BackColor = Color.White}
        t1.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 210.0F))
        t1.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim r1 As Integer = 0
        AddRow(t1, r1, "Lama Peminjaman (hari)", nudLama)
        AddRow(t1, r1, "Denda per Hari (Rp)", nudDenda)
        AddRow(t1, r1, "Maksimal Perpanjangan", nudPerpanjang)
        AddRow(t1, r1, "Maksimal Buku / Anggota", nudMaksBuku)
        AddRow(t1, r1, "Pembatasan", chkBlokir)
        Dim btnSimpanAturan As Button = Theme.MakeButton("SIMPAN ATURAN", Theme.Teal, 170)
        AddHandler btnSimpanAturan.Click, Sub(s, e) SimpanAturan()
        AddRow(t1, r1, "", btnSimpanAturan)
        card1.Controls.Add(t1)
        stack.Controls.Add(card1)

        ' ---- Card 2: Identitas Instansi & Laporan ----
        Dim card2 As Panel = MakeCard("Identitas Instansi & Kop Laporan")
        Dim t2 As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 2, .BackColor = Color.White}
        t2.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 210.0F))
        t2.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim r2 As Integer = 0
        AddRow(t2, r2, "Unit / Nama Perpustakaan", txtUnit)
        AddRow(t2, r2, "Instansi / Universitas", txtUniv)
        AddRow(t2, r2, "Alamat", txtAlamat)
        AddRow(t2, r2, "Kota", txtKota)
        AddRow(t2, r2, "Nama Penanda Tangan", txtTtd)
        AddRow(t2, r2, "Jabatan Penanda Tangan", txtJabatan)
        Dim btnSimpanInfo As Button = Theme.MakeButton("SIMPAN IDENTITAS", Theme.Teal, 180)
        AddHandler btnSimpanInfo.Click, Sub(s, e) SimpanIdentitas()
        AddRow(t2, r2, "", btnSimpanInfo)
        card2.Controls.Add(t2)
        stack.Controls.Add(card2)

        ' ---- Card 3: Backup Database ----
        Dim card3 As Panel = MakeCard("Pemeliharaan Database")
        Dim pnlDb As New FlowLayoutPanel With {.AutoSize = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .BackColor = Color.White}
        pnlDb.Controls.Add(New Label With {
            .Text = "Ekspor seluruh struktur tabel dan data dari database '" & Db.DatabaseName & "' ke file .sql untuk cadangan.",
            .ForeColor = Theme.TextMuted, .AutoSize = True, .Margin = New Padding(0, 0, 0, 10)})
        Dim btnBackup As Button = Theme.MakeButton("BACKUP DATABASE (.SQL)", Theme.TealDark, 230)
        AddHandler btnBackup.Click, Sub(s, e) BackupDatabase()
        pnlDb.Controls.Add(btnBackup)
        card3.Controls.Add(pnlDb)
        stack.Controls.Add(card3)

        scroll.Controls.Add(stack)
        Controls.Add(scroll)

        IsiNilaiAwal()
    End Sub

    Private Shared Function MakeCard(judul As String) As FlowLayoutPanel
        Dim card As New FlowLayoutPanel With {
            .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.TopDown, .WrapContents = False,
            .MinimumSize = New Size(740, 0),
            .BackColor = Theme.PageBack, .Padding = New Padding(26, 20, 26, 22),
            .Margin = New Padding(0, 0, 0, 14)}
        AddHandler card.Paint,
            Sub(s, e)
                Dim g As Graphics = e.Graphics
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias
                g.Clear(Theme.PageBack)
                Using sh As System.Drawing.Drawing2D.GraphicsPath = Theme.RoundPath(New Rectangle(3, 4, card.Width - 6, card.Height - 6), 16),
                      shBr As New SolidBrush(Color.FromArgb(12, 11, 42, 107))
                    g.FillPath(shBr, sh)
                End Using
                Using path As System.Drawing.Drawing2D.GraphicsPath = Theme.RoundPath(New Rectangle(1, 1, card.Width - 5, card.Height - 5), 16),
                      br As New SolidBrush(Color.White),
                      pen As New Pen(Theme.CardEdge, 1.0F)
                    g.FillPath(br, path)
                    g.DrawPath(pen, path)
                End Using
            End Sub
        card.Controls.Add(New Label With {.Text = judul, .Font = Theme.SubTitleFont, .ForeColor = Theme.Teal, .BackColor = Color.White, .AutoSize = True, .Margin = New Padding(0, 0, 0, 12)})
        Return card
    End Function

    Private Shared Sub AddRow(t As TableLayoutPanel, ByRef row As Integer, text As String, ctl As Control)
        t.Controls.Add(New Label With {.Text = text, .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 9, 12, 0)}, 0, row)
        ctl.Margin = New Padding(0, 4, 0, 8)
        t.Controls.Add(ctl, 1, row)
        row += 1
    End Sub

    Private Sub IsiNilaiAwal()
        nudLama.Value = Math.Max(nudLama.Minimum, Math.Min(nudLama.Maximum, Aturan.LamaPinjamHari))
        nudDenda.Value = Math.Max(nudDenda.Minimum, Math.Min(nudDenda.Maximum, Aturan.DendaPerHari))
        nudPerpanjang.Value = Math.Max(nudPerpanjang.Minimum, Math.Min(nudPerpanjang.Maximum, Aturan.MaksPerpanjangan))
        nudMaksBuku.Value = Math.Max(nudMaksBuku.Minimum, Math.Min(nudMaksBuku.Maximum, Aturan.MaksBukuPerAnggota))
        chkBlokir.Checked = Aturan.BlokirJikaTerlambat

        txtUnit.Text = LaporanInfo.Unit
        txtUniv.Text = LaporanInfo.Universitas
        txtAlamat.Text = LaporanInfo.Alamat
        txtKota.Text = LaporanInfo.Kota
        txtTtd.Text = LaporanInfo.Penandatangan
        txtJabatan.Text = LaporanInfo.Jabatan
    End Sub

    Private Sub SimpanAturan()
        Try
            If Not DbSchema.PengaturanTersedia Then DbSchema.Pastikan()
            Aturan.LamaPinjamHari = CInt(nudLama.Value)
            Aturan.DendaPerHari = CInt(nudDenda.Value)
            Aturan.MaksPerpanjangan = CInt(nudPerpanjang.Value)
            Aturan.MaksBukuPerAnggota = CInt(nudMaksBuku.Value)
            Aturan.BlokirJikaTerlambat = chkBlokir.Checked

            DbSchema.SimpanPengaturan("LamaPinjamHari", Aturan.LamaPinjamHari.ToString())
            DbSchema.SimpanPengaturan("DendaPerHari", Aturan.DendaPerHari.ToString())
            DbSchema.SimpanPengaturan("MaksPerpanjangan", Aturan.MaksPerpanjangan.ToString())
            DbSchema.SimpanPengaturan("MaksBukuPerAnggota", Aturan.MaksBukuPerAnggota.ToString())
            DbSchema.SimpanPengaturan("BlokirJikaTerlambat", If(Aturan.BlokirJikaTerlambat, "1", "0"))

            AuditLog.Catat("Ubah aturan", $"Lama={Aturan.LamaPinjamHari}h, Denda=Rp{Aturan.DendaPerHari}, MaksBuku={Aturan.MaksBukuPerAnggota}")
            Theme.Toast("Aturan peminjaman berhasil disimpan")
        Catch ex As Exception
            Theme.Fail("Gagal menyimpan aturan." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub SimpanIdentitas()
        Try
            If Not DbSchema.PengaturanTersedia Then DbSchema.Pastikan()
            LaporanInfo.Unit = txtUnit.Text.Trim()
            LaporanInfo.Universitas = txtUniv.Text.Trim()
            LaporanInfo.Alamat = txtAlamat.Text.Trim()
            LaporanInfo.Kota = txtKota.Text.Trim()
            LaporanInfo.Penandatangan = txtTtd.Text.Trim()
            LaporanInfo.Jabatan = txtJabatan.Text.Trim()

            DbSchema.SimpanPengaturan("Instansi_Unit", LaporanInfo.Unit)
            DbSchema.SimpanPengaturan("Instansi_Universitas", LaporanInfo.Universitas)
            DbSchema.SimpanPengaturan("Instansi_Alamat", LaporanInfo.Alamat)
            DbSchema.SimpanPengaturan("Instansi_Kota", LaporanInfo.Kota)
            DbSchema.SimpanPengaturan("Instansi_Penandatangan", LaporanInfo.Penandatangan)
            DbSchema.SimpanPengaturan("Instansi_Jabatan", LaporanInfo.Jabatan)

            AuditLog.Catat("Ubah identitas instansi", LaporanInfo.Instansi)
            If onBrandingChanged IsNot Nothing Then onBrandingChanged.Invoke()
            Theme.Toast("Identitas instansi & laporan berhasil disimpan")
        Catch ex As Exception
            Theme.Fail("Gagal menyimpan identitas instansi." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub BackupDatabase()
        Using dlg As New SaveFileDialog With {
            .Filter = "SQL Backup (*.sql)|*.sql",
            .FileName = Db.DatabaseName & "_backup_" & Date.Now.ToString("yyyyMMdd_HHmm") & ".sql"}
            If dlg.ShowDialog() <> DialogResult.OK Then Return

            Try
                Cursor = Cursors.WaitCursor
                Dim sb As New StringBuilder()
                sb.AppendLine("-- Backup Database AppPerpusVB")
                sb.AppendLine("-- Database: " & Db.DatabaseName)
                sb.AppendLine("-- Waktu: " & Date.Now.ToString("yyyy-MM-dd HH:mm:ss"))
                sb.AppendLine("SET FOREIGN_KEY_CHECKS=0;")
                sb.AppendLine()

                Dim tables As DataTable = Db.GetTable("SHOW FULL TABLES WHERE Table_type = 'BASE TABLE'")
                For Each tr As DataRow In tables.Rows
                    Dim tbl As String = tr(0).ToString()
                    Dim createDt As DataTable = Db.GetTable($"SHOW CREATE TABLE `{tbl}`")
                    If createDt.Rows.Count > 0 Then
                        sb.AppendLine($"DROP TABLE IF EXISTS `{tbl}`;")
                        sb.AppendLine(createDt.Rows(0)(1).ToString() & ";")
                        sb.AppendLine()
                    End If

                    Dim rows As DataTable = Db.GetTable($"SELECT * FROM `{tbl}`")
                    For Each r As DataRow In rows.Rows
                        Dim vals As New List(Of String)()
                        For c As Integer = 0 To rows.Columns.Count - 1
                            Dim v As Object = r(c)
                            If v Is Nothing OrElse IsDBNull(v) Then
                                vals.Add("NULL")
                            ElseIf TypeOf v Is Byte() Then
                                Dim bytes As Byte() = DirectCast(v, Byte())
                                vals.Add("0x" & BitConverter.ToString(bytes).Replace("-", ""))
                            ElseIf TypeOf v Is DateTime Then
                                vals.Add("'" & CDate(v).ToString("yyyy-MM-dd HH:mm:ss") & "'")
                            ElseIf TypeOf v Is Boolean Then
                                vals.Add(If(CBool(v), "1", "0"))
                            ElseIf TypeOf v Is Integer OrElse TypeOf v Is Long OrElse TypeOf v Is Double OrElse TypeOf v Is Decimal Then
                                vals.Add(Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture))
                            Else
                                Dim esc As String = v.ToString().Replace("\", "\\").Replace("'", "\'").Replace(vbCr, "\r").Replace(vbLf, "\n")
                                vals.Add("'" & esc & "'")
                            End If
                        Next
                        sb.AppendLine($"INSERT INTO `{tbl}` VALUES ({String.Join(", ", vals)});")
                    Next
                    If rows.Rows.Count > 0 Then sb.AppendLine()
                Next

                sb.AppendLine("SET FOREIGN_KEY_CHECKS=1;")
                File.WriteAllText(dlg.FileName, sb.ToString(), New UTF8Encoding(False))
                AuditLog.Catat("Backup database", Path.GetFileName(dlg.FileName))
                Theme.Info("Backup database berhasil disimpan ke:" & vbCrLf & dlg.FileName)
            Catch ex As Exception
                Theme.Fail("Backup database gagal." & vbCrLf & ex.Message)
            Finally
                Cursor = Cursors.Default
            End Try
        End Using
    End Sub

End Class
