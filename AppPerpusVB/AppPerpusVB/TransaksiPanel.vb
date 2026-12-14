Imports System.Globalization
Imports MySqlConnector

''' <summary>Satu tombol aksi untuk baris terpilih di daftar transaksi.</summary>
Public Class RowActionDef
    Public Property Text As String = ""
    Public Property Handler As Action(Of IWin32Window, String) = Nothing
    Public Property Back As Color = Theme.Amber
    Public Property AdminOnly As Boolean = False
    ''' <summary>True = daftar dimuat ulang setelah aksi selesai.</summary>
    Public Property RefreshAfter As Boolean = False
End Class

''' <summary>Pengaturan satu halaman transaksi (daftar + detail + form tambah).</summary>
Public Class TransaksiConfig
    Public Property Title As String = ""
    Public Property PkColumn As String = ""
    Public Property ListSelect As String = ""
    Public Property OrderBy As String = ""
    Public Property SearchColumns As String() = New String() {}
    Public Property Columns As List(Of GridCol) = New List(Of GridCol)()
    Public Property DetailTitle As String = "Detail"
    Public Property DetailSql As String = ""
    Public Property DetailColumns As List(Of GridCol) = New List(Of GridCol)()
    ''' <summary>Membuat form tambah. Parameter Action dipanggil form saat selesai / dibatalkan.</summary>
    Public Property FormFactory As Func(Of Action, Control) = Nothing
    ''' <summary>Tombol aksi untuk baris terpilih (cetak bukti, perpanjang, batalkan, dst.).</summary>
    Public Property RowActions As New List(Of RowActionDef)()
End Class

''' <summary>
''' Halaman transaksi: daftar dengan pencarian + paging, panel detail di bawahnya,
''' dan tombol TAMBAH yang membuka form dari FormFactory.
''' </summary>
Public Class TransaksiPanel
    Inherits UserControl

    Private ReadOnly cfg As TransaksiConfig
    Private page As Integer = 1
    Private perPage As Integer = 14
    Private totalPages As Integer = 1

    Private ReadOnly pnlList As New Panel With {.Dock = DockStyle.Fill}
    Private ReadOnly pnlForm As New Panel With {.Dock = DockStyle.Fill, .Visible = False}
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly gridDetail As New DataGridView()
    Private ReadOnly lblDetail As New Label With {.AutoSize = True, .Font = Theme.BoldFont, .ForeColor = Theme.TextDark, .Margin = New Padding(0, 8, 0, 6)}
    Private ReadOnly txtSearch As New TextBox With {.Width = 260, .PlaceholderText = "Pencarian", .Font = Theme.BaseFont}
    Private ReadOnly btnAdd As Button = Theme.MakeButton("TAMBAH", Theme.Teal)
    Private ReadOnly rowButtons As New List(Of Button)()
    Private ReadOnly lblPage As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Anchor = AnchorStyles.Left}
    Private ReadOnly btnFirst As Button = Theme.MakeButton("<<", Theme.Gray, 44)
    Private ReadOnly btnPrev As Button = Theme.MakeButton("<", Theme.Gray, 44)
    Private ReadOnly btnNext As Button = Theme.MakeButton(">", Theme.Gray, 44)
    Private ReadOnly btnLast As Button = Theme.MakeButton(">>", Theme.Gray, 44)
    Private ReadOnly cboPerPage As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 70}
    Private ReadOnly searchTimer As New System.Windows.Forms.Timer With {.Interval = 250}

    Public Sub New(config As TransaksiConfig)
        cfg = config
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Dock = DockStyle.Fill
        BackColor = Theme.PageBack
        Font = Theme.BaseFont

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Padding = New Padding(24, 16, 24, 16)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.Controls.Add(New Label With {.Text = "Transaksi " & cfg.Title, .Font = Theme.TitleFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 0, 0, 12)}, 0, 0)

        Dim host As New Panel With {.Dock = DockStyle.Fill}
        host.Controls.Add(pnlList)
        host.Controls.Add(pnlForm)
        root.Controls.Add(host, 0, 1)
        Controls.Add(root)

        BuildList()
        LoadData()
    End Sub

    Private Shared Sub AddCols(g As DataGridView, cols As List(Of GridCol))
        g.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colNo", .HeaderText = "No", .Width = 50,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})
        For Each c As GridCol In cols
            g.Columns.Add(New DataGridViewTextBoxColumn With {.Name = c.Source, .HeaderText = c.Header})
        Next
    End Sub

    Private Shared Function Fmt(v As Object) As String
        If IsDBNull(v) Then Return ""
        If TypeOf v Is DateTime Then Return CDate(v).ToString("dd-MM-yyyy")
        If TypeOf v Is Double OrElse TypeOf v Is Decimal Then Return Convert.ToDouble(v).ToString("N0", New CultureInfo("id-ID"))
        Return v.ToString()
    End Function

    Private Sub BuildList()
        Dim t As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Percent, 58.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Percent, 42.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))

        ' toolbar
        Dim bar As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
        bar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        bar.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim pnlButtons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False}
        pnlButtons.Controls.Add(btnAdd)
        For Each a As RowActionDef In cfg.RowActions
            If a.AdminOnly AndAlso Not Session.IsAdmin Then Continue For
            Dim act As RowActionDef = a
            Dim b As Button = Theme.MakeButton(a.Text, a.Back, 160)
            b.Enabled = False
            AddHandler b.Click, Sub(s2, e2) RunRowAction(act)
            rowButtons.Add(b)
            pnlButtons.Controls.Add(b)
        Next
        Dim searchBox As Panel = Theme.WrapInput(txtSearch, 270, 38, ChrW(&HE721))
        searchBox.Margin = New Padding(0, 0, 0, 0)
        bar.Controls.Add(pnlButtons, 0, 0)
        bar.Controls.Add(searchBox, 1, 0)
        t.Controls.Add(bar, 0, 0)

        ' tabel utama
        Theme.StyleGrid(grid)
        AddCols(grid, cfg.Columns)
        t.Controls.Add(Theme.WrapCard(grid, 6), 0, 1)

        ' detail
        Dim pnlDetail As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2}
        pnlDetail.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pnlDetail.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        pnlDetail.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        lblDetail.Text = cfg.DetailTitle & " (klik salah satu baris di atas)"
        pnlDetail.Controls.Add(lblDetail, 0, 0)
        Theme.StyleGrid(gridDetail)
        AddCols(gridDetail, cfg.DetailColumns)
        GridBadges.Attach(gridDetail, "Status_Peminjaman")
        pnlDetail.Controls.Add(Theme.WrapCard(gridDetail, 6), 0, 1)
        t.Controls.Add(pnlDetail, 0, 2)

        ' paging
        Dim pager As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
        pager.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        pager.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim pnlNav As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Anchor = AnchorStyles.Right}
        cboPerPage.Items.AddRange(New Object() {"14", "28", "54", "108"})
        cboPerPage.SelectedIndex = 0
        cboPerPage.Margin = New Padding(0, 6, 12, 0)
        pnlNav.Controls.AddRange(New Control() {cboPerPage, btnFirst, btnPrev, btnNext, btnLast})
        pager.Controls.Add(lblPage, 0, 0)
        pager.Controls.Add(pnlNav, 1, 0)
        t.Controls.Add(pager, 0, 3)

        pnlList.Controls.Add(t)

        AddHandler btnAdd.Click, Sub(s, e) ShowForm()
        AddHandler grid.SelectionChanged,
            Sub(s, e)
                For Each rb As Button In rowButtons
                    rb.Enabled = grid.SelectedRows.Count > 0
                Next
                LoadDetail()
            End Sub
        AddHandler txtSearch.TextChanged,
            Sub(s, e)
                searchTimer.Stop()
                searchTimer.Start()
            End Sub
        AddHandler searchTimer.Tick,
            Sub(s, e)
                searchTimer.Stop()
                page = 1
                LoadData()
            End Sub
        AddHandler btnFirst.Click,
            Sub(s, e)
                page = 1
                LoadData()
            End Sub
        AddHandler btnPrev.Click,
            Sub(s, e)
                If page > 1 Then page -= 1
                LoadData()
            End Sub
        AddHandler btnNext.Click,
            Sub(s, e)
                If page < totalPages Then page += 1
                LoadData()
            End Sub
        AddHandler btnLast.Click,
            Sub(s, e)
                page = totalPages
                LoadData()
            End Sub
        AddHandler cboPerPage.SelectedIndexChanged,
            Sub(s, e)
                perPage = Integer.Parse(cboPerPage.SelectedItem.ToString())
                page = 1
                LoadData()
            End Sub
    End Sub

    Private Sub LoadData()
        Try
            Dim ps As New List(Of MySqlParameter)()
            Dim w As String = ""
            Dim q As String = txtSearch.Text.Trim()
            If q <> "" AndAlso cfg.SearchColumns.Length > 0 Then
                Dim parts As New List(Of String)()
                For Each c As String In cfg.SearchColumns
                    parts.Add(c & " LIKE @q")
                Next
                w = " WHERE " & String.Join(" OR ", parts)
                ps.Add(Db.P("@q", "%" & q & "%"))
            End If

            Dim total As Integer = Db.ScalarInt("SELECT COUNT(*) FROM (" & cfg.ListSelect & w & ") t", ps.ToArray())
            totalPages = Math.Max(1, CInt(Math.Ceiling(total / perPage)))
            If page > totalPages Then page = totalPages
            If page < 1 Then page = 1

            ps.Add(Db.P("@s", (page - 1) * perPage))
            ps.Add(Db.P("@n", perPage))
            Dim dt As DataTable = Db.GetTable(
                cfg.ListSelect & w & " ORDER BY " & cfg.OrderBy & " LIMIT @s,@n", ps.ToArray())

            grid.Rows.Clear()
            Dim no As Integer = (page - 1) * perPage
            For Each r As DataRow In dt.Rows
                no += 1
                Dim vals As New List(Of Object)()
                vals.Add(no.ToString())
                For Each c As GridCol In cfg.Columns
                    vals.Add(Fmt(r(c.Source)))
                Next
                Dim idx As Integer = grid.Rows.Add(vals.ToArray())
                grid.Rows(idx).Tag = r(cfg.PkColumn).ToString()
            Next
            grid.ClearSelection()
            gridDetail.Rows.Clear()
            lblDetail.Text = cfg.DetailTitle & " (klik salah satu baris di atas)"

            lblPage.Text = $"Halaman {page} dari {totalPages}   |   Total data: {total}"
            btnFirst.Enabled = page > 1
            btnPrev.Enabled = page > 1
            btnNext.Enabled = page < totalPages
            btnLast.Enabled = page < totalPages
        Catch ex As Exception
            Theme.Fail("Gagal memuat data." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub LoadDetail()
        If cfg.DetailSql = "" OrElse grid.SelectedRows.Count = 0 Then Return
        Dim id As String = TryCast(grid.SelectedRows(0).Tag, String)
        If id Is Nothing Then Return
        Try
            Dim dt As DataTable = Db.GetTable(cfg.DetailSql, Db.P("@id", id))
            gridDetail.Rows.Clear()
            Dim no As Integer = 0
            For Each r As DataRow In dt.Rows
                no += 1
                Dim vals As New List(Of Object)()
                vals.Add(no.ToString())
                For Each c As GridCol In cfg.DetailColumns
                    vals.Add(Fmt(r(c.Source)))
                Next
                gridDetail.Rows.Add(vals.ToArray())
            Next
            gridDetail.ClearSelection()
            lblDetail.Text = cfg.DetailTitle & " - " & id
        Catch ex As Exception
            Theme.Fail("Gagal memuat detail." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub RunRowAction(a As RowActionDef)
        If a.Handler Is Nothing OrElse grid.SelectedRows.Count = 0 Then Return
        Dim id As String = TryCast(grid.SelectedRows(0).Tag, String)
        If id Is Nothing Then Return
        a.Handler.Invoke(FindForm(), id)
        If a.RefreshAfter Then LoadData()
    End Sub

    Public Sub BukaFormTambah()
        ShowForm()
    End Sub

    Private Sub ShowForm()
        If cfg.FormFactory Is Nothing Then Return
        Dim f As Control = cfg.FormFactory(Sub() BeginInvoke(New Action(AddressOf CloseForm)))
        f.Dock = DockStyle.Fill
        pnlForm.Controls.Add(f)
        pnlList.Visible = False
        pnlForm.Visible = True
    End Sub

    Private Sub CloseForm()
        For Each c As Control In pnlForm.Controls.Cast(Of Control).ToList()
            pnlForm.Controls.Remove(c)
            c.Dispose()
        Next
        pnlForm.Visible = False
        pnlList.Visible = True
        LoadData()
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            searchTimer.Stop()
            searchTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
