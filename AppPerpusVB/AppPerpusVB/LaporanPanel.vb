Imports System.Globalization
Imports System.IO
Imports System.Text
Imports MySqlConnector

''' <summary>Item combo berisi nilai (id) dan teks tampilan, tanpa data-binding.</summary>
Friend Class ComboItem
    Public ReadOnly Value As String
    Public ReadOnly Text As String

    Public Sub New(value As String, text As String)
        Me.Value = value
        Me.Text = text
    End Sub

    Public Overrides Function ToString() As String
        Return Text
    End Function
End Class

''' <summary>Satu filter berbentuk daftar pilihan (combo).</summary>
Public Class ComboFilter
    Public Property Label As String = ""
    Public Property AllText As String = "Semua"
    ''' <summary>Daftar tetap (tanpa item "Semua", ditambahkan otomatis).</summary>
    Public Property Items As String() = New String() {}
    ''' <summary>Alternatif: daftar dari database, kolom 1 = id, kolom 2 = nama.</summary>
    Public Property SqlItems As String = ""
    ''' <summary>Kondisi SQL, gunakan @v untuk nilai yang dipilih (teks item / id).</summary>
    Public Property Condition As String = ""
    ''' <summary>Alternatif: kondisi per item, urutannya sama dengan [Semua] + Items. "" = tanpa filter.</summary>
    Public Property Conditions As String() = New String() {}
End Class

Public Class LaporanConfig
    Public Property Title As String = ""
    Public Property FileName As String = "Laporan"
    Public Property Landscape As Boolean = False
    ''' <summary>Batas jumlah baris yang dimuat.</summary>
    Public Property MaxRows As Integer = 3000
    ''' <summary>Query gambar per baris (parameter @id), dimuat bertahap agar ringan.</summary>
    Public Property ImageSql As String = ""
    ''' <summary>Kolom pada query utama yang menjadi @id untuk ImageSql.</summary>
    Public Property ImageKeyColumn As String = ""
    Public Property SelectSql As String = ""
    ''' <summary>Kondisi tetap yang selalu dipakai (di-AND dengan filter lain).</summary>
    Public Property BaseWhere As String = ""
    ''' <summary>Parameter tetap untuk SelectSql / BaseWhere, contoh @today.</summary>
    Public Property StaticParams As Func(Of MySqlParameter()) = Nothing
    Public Property OrderBy As String = ""
    Public Property SearchColumns As String() = New String() {}
    Public Property PkColumn As String = ""
    Public Property DateColumn As String = ""
    Public Property DateLabel As String = "Periode"
    Public Property DateDefaultOn As Boolean = False
    Public Property Combos As New List(Of ComboFilter)()
    Public Property Columns As New List(Of ReportColumn)()
    Public Property ImageRowHeight As Integer = 0
    Public Property AllowCard As Boolean = False
    Public Property Summary As Func(Of DataTable, List(Of String)) = Nothing
End Class

''' <summary>
''' Halaman laporan generik: filter, tabel hasil, ringkasan, pratinjau/cetak (PDF), ekspor CSV.
''' </summary>
Public Class LaporanPanel
    Inherits UserControl

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")

    Private ReadOnly cfg As LaporanConfig
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly chkTanggal As New CheckBox With {.Text = "Filter tanggal", .AutoSize = True, .ForeColor = Theme.TextDark}
    Private ReadOnly dtpDari As New DateTimePicker With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy", .Width = 120, .Font = Theme.BaseFont}
    Private ReadOnly dtpSampai As New DateTimePicker With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy", .Width = 120, .Font = Theme.BaseFont}
    Private ReadOnly txtSearch As New TextBox With {.Width = 240, .PlaceholderText = "Pencarian", .Font = Theme.BaseFont}
    Private ReadOnly combos As New List(Of ComboBox)()
    Private ReadOnly lblSummary As New Label With {.AutoSize = True, .ForeColor = Theme.TextDark, .Font = Theme.SemiBold(8.75F), .Anchor = AnchorStyles.Left, .BackColor = Color.White}
    Private ReadOnly btnPrint As Button = Theme.MakeButton("PRATINJAU / CETAK", Theme.SidebarBack, 185)
    Private ReadOnly btnCsv As Button = Theme.MakeButton("EKSPOR CSV", Theme.Gray, 138)
    Private ReadOnly btnKartu As Button = Theme.MakeButton("CETAK KARTU", Theme.Coral, 148)

    Private data As DataTable = Nothing
    Private ReadOnly rows As New List(Of Object())()
    Private loading As Boolean = True
    Private ReadOnly thumbCache As New Dictionary(Of String, Image)()
    Private loadVersion As Integer = 0
    Private ReadOnly searchTimer As New System.Windows.Forms.Timer With {.Interval = 350}

    Public Sub New(config As LaporanConfig)
        cfg = config
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Dock = DockStyle.Fill
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4, .Padding = New Padding(22, 12, 22, 16), .BackColor = Theme.PageBack}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 70.0F))

        Dim hdrRow As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Margin = New Padding(0, 0, 0, 10), .BackColor = Theme.PageBack}
        hdrRow.Controls.Add(New Label With {.Text = cfg.Title, .Font = Theme.TitleFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0)})
        root.Controls.Add(hdrRow, 0, 0)

        ' ---- filter (floating rounded card) ----
        Dim card As New DoubleBufferedCard With {
            .Dock = DockStyle.Fill, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .Padding = New Padding(18, 12, 18, 8), .Margin = New Padding(0, 0, 0, 12)}
        Dim flow As New FlowLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .WrapContents = True, .BackColor = Color.White}

        If cfg.DateColumn <> "" Then
            Dim pnlDate As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Margin = New Padding(0, 0, 16, 8)}
            pnlDate.Controls.Add(chkTanggal)
            dtpDari.Value = New Date(Date.Today.Year, 1, 1)
            dtpSampai.Value = Date.Today
            chkTanggal.Checked = cfg.DateDefaultOn
            dtpDari.Enabled = cfg.DateDefaultOn
            dtpSampai.Enabled = cfg.DateDefaultOn
            dtpDari.Margin = New Padding(12, 0, 0, 0)
            pnlDate.Controls.Add(dtpDari)
            pnlDate.Controls.Add(New Label With {.Text = "s/d", .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(8, 6, 8, 0)})
            pnlDate.Controls.Add(dtpSampai)
            flow.Controls.Add(Field(cfg.DateLabel, pnlDate))
        End If

        For Each f As ComboFilter In cfg.Combos
            Dim cb As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 190, .Font = Theme.BaseFont}
            FillCombo(cb, f)
            combos.Add(cb)
            flow.Controls.Add(Field(f.Label, cb))
        Next

        flow.Controls.Add(Field("Pencarian", Theme.WrapInput(txtSearch, 250, 34, ChrW(&HE721))))
        card.Controls.Add(flow)
        root.Controls.Add(card, 0, 1)

        ' ---- tabel ----
        Theme.StyleGrid(grid)
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .Width = 50, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})
        For Each c As ReportColumn In cfg.Columns
            If c.IsImage Then
                Dim ic As New DataGridViewImageColumn With {
                    .Name = c.Source, .HeaderText = c.Header, .ImageLayout = DataGridViewImageCellLayout.Zoom,
                    .Width = 76, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None}
                ic.DefaultCellStyle.NullValue = Nothing
                grid.Columns.Add(ic)
                grid.RowTemplate.Height = 72
            Else
                Dim tc As New DataGridViewTextBoxColumn With {.Name = c.Source, .HeaderText = c.Header, .FillWeight = c.Weight * 100.0F}
                If c.Align = ColAlign.Tengah Then tc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                If c.Align = ColAlign.Kanan Then tc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                grid.Columns.Add(tc)
            End If
        Next
        GridBadges.Attach(grid, "Status_Peminjaman")
        root.Controls.Add(Theme.WrapCard(grid, 6), 0, 2)

        ' ---- bawah (floating summary & action bar) ----
        Dim bottomCard As New DoubleBufferedCard With {.Dock = DockStyle.Fill, .Padding = New Padding(16, 10, 12, 10), .Margin = New Padding(0, 10, 0, 0)}
        Dim bottom As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .BackColor = Color.White}
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim pnlBtn As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Anchor = AnchorStyles.Right, .BackColor = Color.White}
        If cfg.AllowCard Then pnlBtn.Controls.Add(btnKartu)
        pnlBtn.Controls.Add(btnCsv)
        pnlBtn.Controls.Add(btnPrint)
        bottom.Controls.Add(lblSummary, 0, 0)
        bottom.Controls.Add(pnlBtn, 1, 0)
        bottomCard.Controls.Add(bottom)
        root.Controls.Add(bottomCard, 0, 3)

        Controls.Add(root)

        AddHandler chkTanggal.CheckedChanged,
            Sub(s, e)
                dtpDari.Enabled = chkTanggal.Checked
                dtpSampai.Enabled = chkTanggal.Checked
                LoadData()
            End Sub
        AddHandler dtpDari.ValueChanged, Sub(s, e) LoadData()
        AddHandler dtpSampai.ValueChanged, Sub(s, e) LoadData()
        AddHandler txtSearch.TextChanged,
            Sub(s, e)
                searchTimer.Stop()
                searchTimer.Start()
            End Sub
        AddHandler searchTimer.Tick,
            Sub(s, e)
                searchTimer.Stop()
                LoadData()
            End Sub
        For Each cb As ComboBox In combos
            AddHandler cb.SelectedIndexChanged, Sub(s, e) LoadData()
        Next
        AddHandler btnPrint.Click, Sub(s, e) Cetak()
        AddHandler btnCsv.Click, Sub(s, e) EksporCsv()
        AddHandler btnKartu.Click, Sub(s, e) CetakKartu()

        loading = False
        LoadData()
    End Sub

    Private Shared Function Field(labelText As String, ctl As Control) As Control
        Dim p As New FlowLayoutPanel With {.AutoSize = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .Margin = New Padding(0, 0, 18, 6), .BackColor = Color.White}
        p.Controls.Add(New Label With {.Text = labelText, .AutoSize = True, .ForeColor = Theme.TextMuted, .Font = Theme.SemiBold(8.0F), .Margin = New Padding(0, 0, 0, 3), .BackColor = Color.White})
        ctl.Margin = New Padding(0)
        p.Controls.Add(ctl)
        Return p
    End Function

    Private Sub FillCombo(cb As ComboBox, f As ComboFilter)
        Try
            If f.SqlItems <> "" Then
                cb.Items.Add(New ComboItem("", f.AllText))
                For Each r As DataRow In Db.GetTable(f.SqlItems).Rows
                    cb.Items.Add(New ComboItem(r(0).ToString(), r(1).ToString()))
                Next
            Else
                cb.Items.Add(f.AllText)
                For Each it As String In f.Items
                    cb.Items.Add(it)
                Next
            End If
            If cb.Items.Count > 0 Then cb.SelectedIndex = 0
        Catch ex As Exception
            Theme.Fail("Gagal memuat pilihan filter." & vbCrLf & ex.Message)
        End Try
    End Sub

    ' ---------------- data ----------------

    Private Sub LoadData()
        If loading Then Return
        Try
            Dim ps As New List(Of MySqlParameter)()
            Dim conds As New List(Of String)()
            If cfg.BaseWhere <> "" Then conds.Add("(" & cfg.BaseWhere & ")")
            If cfg.StaticParams IsNot Nothing Then ps.AddRange(cfg.StaticParams.Invoke())

            If cfg.DateColumn <> "" AndAlso chkTanggal.Checked Then
                If dtpDari.Value.Date > dtpSampai.Value.Date Then
                    Theme.Warn("Tanggal awal tidak boleh lebih besar dari tanggal akhir")
                    Return
                End If
                conds.Add(cfg.DateColumn & " BETWEEN @d1 AND @d2")
                ps.Add(Db.P("@d1", dtpDari.Value.Date))
                ps.Add(Db.P("@d2", dtpSampai.Value.Date))
            End If

            For i As Integer = 0 To cfg.Combos.Count - 1
                Dim f As ComboFilter = cfg.Combos(i)
                Dim cb As ComboBox = combos(i)
                If cb.SelectedIndex <= 0 Then Continue For
                If f.Conditions.Length > 0 Then
                    If f.Conditions(cb.SelectedIndex) <> "" Then conds.Add(f.Conditions(cb.SelectedIndex))
                Else
                    Dim pn As String = "@c" & i
                    Dim pilih As ComboItem = TryCast(cb.SelectedItem, ComboItem)
                    Dim val As String = If(pilih IsNot Nothing, pilih.Value, cb.SelectedItem.ToString())
                    conds.Add(f.Condition.Replace("@v", pn))
                    ps.Add(Db.P(pn, val.ToString()))
                End If
            Next

            Dim q As String = txtSearch.Text.Trim()
            If q <> "" AndAlso cfg.SearchColumns.Length > 0 Then
                Dim parts As New List(Of String)()
                For Each c As String In cfg.SearchColumns
                    parts.Add(c & " LIKE @q")
                Next
                conds.Add("(" & String.Join(" OR ", parts) & ")")
                ps.Add(Db.P("@q", "%" & q & "%"))
            End If

            Dim sql As String = cfg.SelectSql
            If conds.Count > 0 Then sql &= " WHERE " & String.Join(" AND ", conds)
            sql &= " ORDER BY " & cfg.OrderBy & " LIMIT " & cfg.MaxRows.ToString()

            data = Db.GetTable(sql, ps.ToArray())
            BuildRows()
            FillGrid()
            LoadImagesAsync()

            Dim lines As List(Of String) = If(cfg.Summary IsNot Nothing, cfg.Summary.Invoke(data), New List(Of String)())
            lblSummary.Text = If(lines.Count > 0, String.Join("     |     ", lines), data.Rows.Count & " data")
            If data.Rows.Count >= cfg.MaxRows Then lblSummary.Text &= "     (dibatasi " & cfg.MaxRows & " data pertama)"
        Catch ex As Exception
            Theme.Fail("Gagal memuat laporan." & vbCrLf & vbCrLf & ex.GetType().Name & ": " & ex.Message)
        End Try
    End Sub

    Private Sub BuildRows()
        rows.Clear()
        For Each r As DataRow In data.Rows
            Dim cells(cfg.Columns.Count - 1) As Object
            For i As Integer = 0 To cfg.Columns.Count - 1
                Dim c As ReportColumn = cfg.Columns(i)
                If c.IsImage Then
                    If cfg.ImageSql <> "" Then
                        Dim key As String = r(cfg.ImageKeyColumn).ToString()
                        If thumbCache.ContainsKey(key) Then
                            cells(i) = thumbCache(key)
                        Else
                            cells(i) = Nothing
                        End If
                    Else
                        Dim raw As Object = r(c.Source)
                        If IsDBNull(raw) Then
                            cells(i) = Nothing
                        Else
                            cells(i) = BytesToThumb(DirectCast(raw, Byte()), 120, 160)
                        End If
                    End If
                    Continue For
                End If

                Dim v As Object = r(c.Source)
                If IsDBNull(v) Then
                    cells(i) = ""
                ElseIf TypeOf v Is DateTime Then
                    cells(i) = CDate(v).ToString("dd-MM-yyyy")
                ElseIf c.NumFormat <> "" Then
                    cells(i) = Convert.ToDouble(v).ToString(c.NumFormat, Idn)
                Else
                    cells(i) = v.ToString()
                End If
            Next
            rows.Add(cells)
        Next
    End Sub

    Private Function ImageColumnIndex() As Integer
        For i As Integer = 0 To cfg.Columns.Count - 1
            If cfg.Columns(i).IsImage Then Return i
        Next
        Return -1
    End Function

    Private Function FetchThumb(key As String) As Image
        Dim v As Object = Db.Scalar(cfg.ImageSql, Db.P("@id", key))
        If v Is Nothing OrElse IsDBNull(v) Then Return Nothing
        Return BytesToThumb(DirectCast(v, Byte()), 120, 160)
    End Function

    ''' <summary>Memuat gambar satu per satu di latar belakang agar tabel langsung tampil.</summary>
    Private Async Sub LoadImagesAsync()
        If cfg.ImageSql = "" Then Return
        Dim imgCol As Integer = ImageColumnIndex()
        If imgCol < 0 Then Return

        loadVersion += 1
        Dim ver As Integer = loadVersion
        Dim keys As New List(Of String)()
        For Each r As DataRow In data.Rows
            keys.Add(r(cfg.ImageKeyColumn).ToString())
        Next

        Try
            For i As Integer = 0 To keys.Count - 1
                If ver <> loadVersion OrElse IsDisposed Then Return
                Dim key As String = keys(i)
                If thumbCache.ContainsKey(key) Then Continue For

                Dim thumb As Image = Nothing
                Try
                    thumb = Await Task.Run(Function() FetchThumb(key))
                Catch
                    thumb = Nothing
                End Try

                If ver <> loadVersion OrElse IsDisposed Then
                    If thumb IsNot Nothing Then thumb.Dispose()
                    Return
                End If

                thumbCache(key) = thumb
                If i < rows.Count Then rows(i)(imgCol) = thumb
                If i < grid.Rows.Count Then grid.Rows(i).Cells(imgCol + 1).Value = thumb
            Next
        Catch
            ' pemuatan gambar tidak boleh menjatuhkan aplikasi
        End Try
    End Sub

    ''' <summary>Dipanggil sebelum cetak: pastikan semua gambar sudah termuat.</summary>
    Private Sub EnsureImagesSync()
        If cfg.ImageSql = "" Then Return
        Dim imgCol As Integer = ImageColumnIndex()
        If imgCol < 0 Then Return
        Cursor = Cursors.WaitCursor
        Try
            For i As Integer = 0 To rows.Count - 1
                Dim key As String = data.Rows(i)(cfg.ImageKeyColumn).ToString()
                If Not thumbCache.ContainsKey(key) Then thumbCache(key) = FetchThumb(key)
                rows(i)(imgCol) = thumbCache(key)
            Next
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            loadVersion += 1
            searchTimer.Stop()
            searchTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub FillGrid()
        grid.Rows.Clear()
        For i As Integer = 0 To rows.Count - 1
            Dim vals As New List(Of Object)()
            vals.Add((i + 1).ToString())
            vals.AddRange(rows(i))
            Dim idx As Integer = grid.Rows.Add(vals.ToArray())
            If cfg.PkColumn <> "" Then grid.Rows(idx).Tag = data.Rows(i)(cfg.PkColumn).ToString()
        Next
        grid.ClearSelection()
    End Sub

    ' ---------------- cetak & ekspor ----------------

    Private Function FilterInfo() As List(Of String)
        Dim info As New List(Of String)()
        If cfg.DateColumn <> "" AndAlso chkTanggal.Checked Then
            info.Add(cfg.DateLabel & ": " & dtpDari.Value.ToString("dd MMMM yyyy", Idn) & " s/d " & dtpSampai.Value.ToString("dd MMMM yyyy", Idn))
        End If
        For i As Integer = 0 To cfg.Combos.Count - 1
            If combos(i).SelectedIndex > 0 Then
                info.Add(cfg.Combos(i).Label & ": " & combos(i).Text)
            End If
        Next
        If txtSearch.Text.Trim() <> "" Then info.Add("Pencarian: " & txtSearch.Text.Trim())
        Return info
    End Function

    Private Sub Cetak()
        If rows.Count = 0 Then
            Theme.Warn("Tidak ada data untuk dicetak. Ubah filter terlebih dahulu.")
            Return
        End If
        EnsureImagesSync()
        Dim doc As New ReportDoc With {
            .Title = cfg.Title,
            .Landscape = cfg.Landscape,
            .ImageRowHeight = cfg.ImageRowHeight
        }
        doc.Subtitle.AddRange(FilterInfo())
        doc.Columns.AddRange(cfg.Columns)
        doc.Rows.AddRange(rows)
        If cfg.Summary IsNot Nothing Then doc.Summary.AddRange(cfg.Summary.Invoke(data))
        doc.ShowPreview(FindForm())
    End Sub

    Private Shared Function Q(s As String) As String
        Return """" & s.Replace("""", """""") & """"
    End Function

    Private Sub EksporCsv()
        If rows.Count = 0 Then
            Theme.Warn("Tidak ada data untuk diekspor.")
            Return
        End If
        Using dlg As New SaveFileDialog With {
            .Filter = "File CSV (bisa dibuka di Excel)|*.csv",
            .FileName = cfg.FileName & "_" & Date.Now.ToString("yyyyMMdd") & ".csv"}
            If dlg.ShowDialog() <> DialogResult.OK Then Return
            Try
                Dim sb As New StringBuilder()
                Dim hdr As New List(Of String)()
                For Each c As ReportColumn In cfg.Columns
                    If Not c.IsImage Then hdr.Add(Q(c.Header))
                Next
                sb.AppendLine(String.Join(";", hdr))
                For Each r As Object() In rows
                    Dim line As New List(Of String)()
                    For i As Integer = 0 To cfg.Columns.Count - 1
                        If cfg.Columns(i).IsImage Then Continue For
                        line.Add(Q(If(r(i) Is Nothing, "", r(i).ToString())))
                    Next
                    sb.AppendLine(String.Join(";", line))
                Next
                File.WriteAllText(dlg.FileName, sb.ToString(), New UTF8Encoding(True))
                Theme.Info("Data berhasil diekspor ke:" & vbCrLf & dlg.FileName)
            Catch ex As Exception
                Theme.Fail("Gagal mengekspor data." & vbCrLf & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub CetakKartu()
        If grid.SelectedRows.Count = 0 Then
            Theme.Warn("Pilih dahulu anggota pada tabel untuk dicetak kartunya")
            Return
        End If
        Dim id As String = TryCast(grid.SelectedRows(0).Tag, String)
        If id Is Nothing Then Return
        KartuAnggota.Preview(FindForm(), id)
    End Sub

End Class
