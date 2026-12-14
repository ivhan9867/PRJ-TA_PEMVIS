Imports System.IO
Imports MySqlConnector

''' <summary>
''' Panel CRUD generik (daftar + pencarian + paging + form tambah/ubah + hapus).
''' Perilakunya diatur oleh MasterConfig, jadi satu kelas ini melayani semua master data.
''' </summary>
Public Class MasterPanel
    Inherits UserControl

    Private ReadOnly cfg As MasterConfig
    Private page As Integer = 1
    Private perPage As Integer = 14
    Private totalPages As Integer = 1
    Private editId As String = Nothing
    Private imageBytes As Byte() = Nothing
    Private imageChanged As Boolean = False
    Private nextRow As Integer = 0

    ' halaman daftar
    Private ReadOnly pnlList As New Panel With {.Dock = DockStyle.Fill}
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly txtSearch As New TextBox With {.Width = 260, .PlaceholderText = "Pencarian", .Font = Theme.BaseFont}
    Private ReadOnly btnAdd As Button = Theme.MakeButton("TAMBAH", Theme.Teal)
    Private ReadOnly btnEdit As Button = Theme.MakeButton("UBAH", Theme.Amber)
    Private ReadOnly btnDelete As Button = Theme.MakeButton("HAPUS", Theme.Danger)
    Private ReadOnly btnExtra As Button = Theme.MakeButton("AKSI", Theme.TealDark, 190)
    Private ReadOnly lblPage As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Anchor = AnchorStyles.Left}
    Private ReadOnly btnFirst As Button = Theme.MakeButton("<<", Theme.Gray, 44)
    Private ReadOnly btnPrev As Button = Theme.MakeButton("<", Theme.Gray, 44)
    Private ReadOnly btnNext As Button = Theme.MakeButton(">", Theme.Gray, 44)
    Private ReadOnly btnLast As Button = Theme.MakeButton(">>", Theme.Gray, 44)
    Private ReadOnly cboPerPage As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 70}
    Private ReadOnly searchTimer As New System.Windows.Forms.Timer With {.Interval = 250}

    ' halaman form
    Private ReadOnly pnlForm As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True, .Visible = False}
    Private ReadOnly tbl As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 2}
    Private ReadOnly lblFormTitle As New Label With {.AutoSize = True, .Font = Theme.SubTitleFont, .ForeColor = Theme.Teal, .Margin = New Padding(0, 0, 0, 16)}
    Private ReadOnly txtId As New TextBox With {.ReadOnly = True, .Width = 380, .Font = Theme.BaseFont}
    Private ReadOnly btnSave As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 120)
    Private ReadOnly btnCancel As Button = Theme.MakeButton("BATAL", Theme.Gray, 120)
    Private ReadOnly pbImage As New PictureBox With {.Size = New Size(120, 150), .SizeMode = PictureBoxSizeMode.Zoom, .BorderStyle = BorderStyle.FixedSingle, .BackColor = Color.White}
    Private ReadOnly inputs As New Dictionary(Of String, Control)()
    Private ReadOnly errProv As New ErrorProvider With {.BlinkStyle = ErrorBlinkStyle.NeverBlink}
    Private ReadOnly rowCtrls As New Dictionary(Of String, Control())()

    Public Sub New(config As MasterConfig)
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

        Dim lblTitle As New Label With {.Text = "Master " & cfg.Title, .Font = Theme.TitleFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 0, 0, 12)}
        root.Controls.Add(lblTitle, 0, 0)

        Dim host As New Panel With {.Dock = DockStyle.Fill}
        Theme.HideScrollBars(pnlForm)
        host.Controls.Add(pnlList)
        host.Controls.Add(pnlForm)
        root.Controls.Add(host, 0, 1)
        Controls.Add(root)

        BuildList()
        BuildForm()
        LoadData()
    End Sub

#Region "Tampilan daftar"

    Private Sub BuildList()
        Dim t As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        t.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))

        ' toolbar
        Dim bar As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
        bar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        bar.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim pnlButtons As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .WrapContents = False}
        pnlButtons.Controls.AddRange(New Control() {btnAdd, btnEdit, btnDelete})
        If cfg.ExtraButtonAction IsNot Nothing Then
            btnExtra.Text = cfg.ExtraButtonText
            pnlButtons.Controls.Add(btnExtra)
        End If
        Dim searchBox As Panel = Theme.WrapInput(txtSearch, 270, 38, ChrW(&HE721))
        searchBox.Margin = New Padding(0, 0, 0, 0)
        bar.Controls.Add(pnlButtons, 0, 0)
        bar.Controls.Add(searchBox, 1, 0)
        t.Controls.Add(bar, 0, 0)

        ' tabel
        Theme.StyleGrid(grid)
        grid.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colNo", .HeaderText = "No", .Width = 50,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None})
        For Each c As GridCol In cfg.Columns
            If c.IsImage Then
                Dim ic As New DataGridViewImageColumn With {
                    .Name = c.Source, .HeaderText = c.Header,
                    .ImageLayout = DataGridViewImageCellLayout.Zoom, .Width = 70,
                    .AutoSizeMode = DataGridViewAutoSizeColumnMode.None}
                ic.DefaultCellStyle.NullValue = Nothing
                grid.Columns.Add(ic)
                grid.RowTemplate.Height = 60
            Else
                grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = c.Source, .HeaderText = c.Header})
            End If
        Next
        t.Controls.Add(Theme.WrapCard(grid, 6), 0, 1)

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
        t.Controls.Add(pager, 0, 2)

        pnlList.Controls.Add(t)

        AddHandler btnAdd.Click, Sub(s, e) ShowForm(Nothing)
        AddHandler btnEdit.Click, Sub(s, e) EditSelected()
        AddHandler btnDelete.Click, Sub(s, e) DeleteSelected()
        AddHandler btnExtra.Click, Sub(s, e) ExtraClick()
        AddHandler grid.SelectionChanged, Sub(s, e) UpdateButtons()
        AddHandler grid.CellDoubleClick,
            Sub(s, e)
                If e.RowIndex >= 0 Then EditSelected()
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
        UpdateButtons()
    End Sub

    Private Sub UpdateButtons()
        Dim ada As Boolean = grid.SelectedRows.Count > 0
        btnEdit.Enabled = ada
        btnDelete.Enabled = ada
        btnExtra.Enabled = ada
    End Sub

    Private Function WhereClause(ps As List(Of MySqlParameter)) As String
        Dim q As String = txtSearch.Text.Trim()
        If q = "" OrElse cfg.SearchColumns.Length = 0 Then Return ""
        ps.Add(Db.P("@q", "%" & q & "%"))
        Dim parts As New List(Of String)()
        For Each c As String In cfg.SearchColumns
            parts.Add(c & " LIKE @q")
        Next
        Return " WHERE " & String.Join(" OR ", parts)
    End Function

    Private Sub LoadData()
        Try
            Dim ps As New List(Of MySqlParameter)()
            Dim w As String = WhereClause(ps)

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
                    Dim v As Object = r(c.Source)
                    If c.IsImage Then
                        If IsDBNull(v) Then
                            vals.Add(Nothing)
                        Else
                            vals.Add(BytesToThumb(DirectCast(v, Byte()), 40, 52))
                        End If
                    ElseIf IsDBNull(v) Then
                        vals.Add("")
                    ElseIf TypeOf v Is DateTime Then
                        vals.Add(CDate(v).ToString("dd-MM-yyyy"))
                    Else
                        vals.Add(v.ToString())
                    End If
                Next
                Dim idx As Integer = grid.Rows.Add(vals.ToArray())
                grid.Rows(idx).Tag = r(cfg.PkColumn).ToString()
            Next
            grid.ClearSelection()

            lblPage.Text = $"Halaman {page} dari {totalPages}   |   Total data: {total}"
            btnFirst.Enabled = page > 1
            btnPrev.Enabled = page > 1
            btnNext.Enabled = page < totalPages
            btnLast.Enabled = page < totalPages
            UpdateButtons()
        Catch ex As Exception
            Theme.Fail("Gagal memuat data." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Function SelectedId() As String
        If grid.SelectedRows.Count = 0 Then Return Nothing
        Return TryCast(grid.SelectedRows(0).Tag, String)
    End Function

    Private Sub EditSelected()
        Dim id As String = SelectedId()
        If id Is Nothing Then
            Theme.Warn("Pilih dahulu data yang akan diubah")
            Return
        End If
        ShowForm(id)
    End Sub

    Private Sub ExtraClick()
        Dim id As String = SelectedId()
        If id Is Nothing OrElse cfg.ExtraButtonAction Is Nothing Then Return
        cfg.ExtraButtonAction.Invoke(FindForm(), id)
        LoadData()
    End Sub

    Private Sub DeleteSelected()
        Dim id As String = SelectedId()
        If id Is Nothing Then
            Theme.Warn("Pilih dahulu data yang akan dihapus")
            Return
        End If
        If cfg.Table = "user" AndAlso id = Session.UserId Then
            Theme.Warn("Akun yang sedang digunakan tidak dapat dihapus")
            Return
        End If
        Dim pesan As String = "Apakah yakin ingin menghapus data ini ?"
        If cfg.DeleteWarning <> "" Then pesan &= vbCrLf & vbCrLf & cfg.DeleteWarning
        If Not Theme.Ask(pesan, "Konfirmasi Hapus Data") Then Return
        Try
            Dim n As Integer = Db.Execute($"DELETE FROM `{cfg.Table}` WHERE `{cfg.PkColumn}` = @id", Db.P("@id", id))
            If n > 0 Then
                Theme.Toast("Data berhasil dihapus")
            Else
                Theme.Warn("Data Gagal Dihapus")
            End If
        Catch ex As MySqlException
            Theme.Warn("Data gagal dihapus. Kemungkinan data ini masih dipakai oleh data lain." & vbCrLf & vbCrLf & ex.Message)
        End Try
        LoadData()
    End Sub

#End Region

#Region "Form tambah / ubah"

    Private Sub BuildForm()
        errProv.ContainerControl = Me
        Dim card As New Panel With {
            .Dock = DockStyle.Top, .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.White, .Padding = New Padding(28)}

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tbl.Controls.Add(lblFormTitle, 0, 0)
        tbl.SetColumnSpan(lblFormTitle, 2)
        nextRow = 1

        AddRow(cfg.IdLabel, txtId, "__id")
        For Each f As FieldDef In cfg.Fields
            Dim ctl As Control = MakeInput(f)
            inputs(f.Column) = ctl
            errProv.SetIconAlignment(ctl, ErrorIconAlignment.MiddleRight)
            errProv.SetIconPadding(ctl, If(TypeOf ctl Is ComboBox, -42, -22))
            AddRow(f.Label, ctl, f.Column)
        Next

        Dim pnlBtn As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Margin = New Padding(0, 16, 0, 0)}
        pnlBtn.Controls.AddRange(New Control() {btnSave, btnCancel})
        tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tbl.Controls.Add(pnlBtn, 1, nextRow)
        nextRow += 1
        tbl.RowCount = nextRow

        card.Controls.Add(tbl)
        pnlForm.Controls.Add(card)

        AddHandler btnSave.Click, Sub(s, e) Save()
        AddHandler btnCancel.Click, Sub(s, e) ShowList()
    End Sub

    Private Sub AddRow(labelText As String, ctl As Control, key As String)
        Dim lbl As New Label With {.Text = labelText, .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 10, 12, 0)}
        ctl.Margin = New Padding(0, 4, 0, 8)
        tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tbl.Controls.Add(lbl, 0, nextRow)
        tbl.Controls.Add(ctl, 1, nextRow)
        rowCtrls(key) = New Control() {lbl, ctl}
        nextRow += 1
    End Sub

    Private Function MakeInput(f As FieldDef) As Control
        Select Case f.Kind
            Case FieldKind.Teks, FieldKind.Angka, FieldKind.Sandi
                Dim tb As New TextBox With {.Width = 380, .Font = Theme.BaseFont, .PlaceholderText = f.Placeholder}
                If f.MaxLength > 0 Then tb.MaxLength = f.MaxLength
                If f.Kind = FieldKind.Sandi Then tb.UseSystemPasswordChar = True
                If f.Kind = FieldKind.Angka Then AddHandler tb.KeyPress, AddressOf DigitsOnly
                Return tb

            Case FieldKind.Pilihan
                Dim cb As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 380, .Font = Theme.BaseFont}
                cb.Items.Add("Pilih " & f.Label)
                For Each it As String In f.Items
                    cb.Items.Add(it)
                Next
                cb.SelectedIndex = 0
                Return cb

            Case FieldKind.PilihanSql
                Return New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Width = 380, .Font = Theme.BaseFont}

            Case FieldKind.Radio
                Dim fl As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False}
                For Each it As String In f.Items
                    fl.Controls.Add(New RadioButton With {.Text = it, .AutoSize = True, .Margin = New Padding(0, 4, 20, 0)})
                Next
                Return fl

            Case FieldKind.Tanggal
                Return New DateTimePicker With {.Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy", .Width = 160, .Font = Theme.BaseFont}

            Case FieldKind.Gambar
                Dim fl As New FlowLayoutPanel With {.AutoSize = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False}
                Dim btnPick As Button = Theme.MakeButton("Pilih Gambar...", Theme.Gray, 140)
                btnPick.Margin = New Padding(0, 8, 0, 0)
                AddHandler btnPick.Click, Sub(s, e) PickImage()
                fl.Controls.Add(pbImage)
                fl.Controls.Add(btnPick)
                Return fl
        End Select
        Return New Label()
    End Function

    Private Sub DigitsOnly(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then e.Handled = True
    End Sub

    Private Sub PickImage()
        Using dlg As New OpenFileDialog With {.Filter = "Gambar|*.jpg;*.jpeg;*.png;*.gif;*.bmp", .Title = "Pilih gambar sampul"}
            If dlg.ShowDialog() <> DialogResult.OK Then Return
            Dim data As Byte() = File.ReadAllBytes(dlg.FileName)
            Dim img As Image = BytesToImage(data)
            If img Is Nothing Then
                Theme.Warn("File yang dipilih bukan gambar yang valid")
                Return
            End If
            imageBytes = data
            imageChanged = True
            pbImage.Image = img
        End Using
    End Sub

    Private Sub FillComboSql()
        For Each f As FieldDef In cfg.Fields
            If f.Kind <> FieldKind.PilihanSql Then Continue For
            Dim cb As ComboBox = DirectCast(inputs(f.Column), ComboBox)
            cb.Items.Clear()
            cb.Items.Add(New ComboItem("", "Pilih " & f.Label))
            For Each r As DataRow In Db.GetTable(f.ComboSql).Rows
                cb.Items.Add(New ComboItem(r(0).ToString(), r(1).ToString()))
            Next
            cb.SelectedIndex = 0
        Next
    End Sub

    Private Sub ClearInputs()
        txtId.Text = ""
        imageBytes = Nothing
        imageChanged = False
        pbImage.Image = Nothing
        For Each f As FieldDef In cfg.Fields
            Dim ctl As Control = inputs(f.Column)
            Select Case f.Kind
                Case FieldKind.Teks, FieldKind.Angka, FieldKind.Sandi
                    DirectCast(ctl, TextBox).Text = ""
                Case FieldKind.Pilihan, FieldKind.PilihanSql
                    Dim cb As ComboBox = DirectCast(ctl, ComboBox)
                    If cb.Items.Count > 0 Then cb.SelectedIndex = 0
                Case FieldKind.Radio
                    For Each rb As Control In ctl.Controls
                        DirectCast(rb, RadioButton).Checked = False
                    Next
                Case FieldKind.Tanggal
                    DirectCast(ctl, DateTimePicker).Value = Date.Today
            End Select
        Next
    End Sub

    Public Sub BukaFormTambah()
        ShowForm(Nothing)
    End Sub

    Private Sub ShowForm(id As String)
        Try
            editId = id
            For Each c As Control In inputs.Values
                errProv.SetError(c, "")
            Next
            FillComboSql()
            ClearInputs()
            If id Is Nothing Then
                lblFormTitle.Text = "Tambah Data " & cfg.Title & " Perpustakaan"
                txtId.Text = NextId(cfg.Table, cfg.PkColumn, cfg.IdPrefix, cfg.IdDigits)
                btnSave.Text = "SIMPAN"
            Else
                lblFormTitle.Text = "Perbarui Data " & cfg.Title & " Perpustakaan"
                txtId.Text = id
                LoadRecord(id)
                btnSave.Text = "PERBARUI"
            End If
            For Each f As FieldDef In cfg.Fields
                Dim visible As Boolean = (id Is Nothing) OrElse f.EditableOnUpdate
                For Each c As Control In rowCtrls(f.Column)
                    c.Visible = visible
                Next
            Next
            pnlList.Visible = False
            pnlForm.Visible = True
        Catch ex As Exception
            Theme.Fail("Gagal membuka form." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub ShowList()
        pnlForm.Visible = False
        pnlList.Visible = True
        LoadData()
    End Sub

    Private Sub LoadRecord(id As String)
        Dim dt As DataTable = Db.GetTable($"SELECT * FROM `{cfg.Table}` WHERE `{cfg.PkColumn}` = @id", Db.P("@id", id))
        If dt.Rows.Count = 0 Then Return
        Dim r As DataRow = dt.Rows(0)
        For Each f As FieldDef In cfg.Fields
            Dim v As Object = r(f.Column)
            Dim ctl As Control = inputs(f.Column)
            Dim s As String = If(IsDBNull(v), "", v.ToString())
            Select Case f.Kind
                Case FieldKind.Teks, FieldKind.Angka
                    DirectCast(ctl, TextBox).Text = s
                Case FieldKind.Pilihan
                    Dim cb As ComboBox = DirectCast(ctl, ComboBox)
                    Dim idx As Integer = cb.Items.IndexOf(s)
                    cb.SelectedIndex = If(idx < 0, 0, idx)
                Case FieldKind.PilihanSql
                    Dim cbs As ComboBox = DirectCast(ctl, ComboBox)
                    cbs.SelectedIndex = 0
                    For j As Integer = 0 To cbs.Items.Count - 1
                        Dim itm As ComboItem = TryCast(cbs.Items(j), ComboItem)
                        If itm IsNot Nothing AndAlso itm.Value = s Then
                            cbs.SelectedIndex = j
                            Exit For
                        End If
                    Next
                Case FieldKind.Radio
                    For Each rb As Control In ctl.Controls
                        DirectCast(rb, RadioButton).Checked = (rb.Text = s)
                    Next
                Case FieldKind.Tanggal
                    If Not IsDBNull(v) Then DirectCast(ctl, DateTimePicker).Value = CDate(v)
                Case FieldKind.Gambar
                    If Not IsDBNull(v) Then
                        imageBytes = DirectCast(v, Byte())
                        pbImage.Image = BytesToImage(imageBytes)
                    End If
            End Select
        Next
    End Sub

    Private Function ReadValue(f As FieldDef) As Object
        Dim ctl As Control = inputs(f.Column)
        Select Case f.Kind
            Case FieldKind.Teks, FieldKind.Angka
                Return DirectCast(ctl, TextBox).Text.Trim()
            Case FieldKind.Sandi
                Return DirectCast(ctl, TextBox).Text
            Case FieldKind.Pilihan
                Dim cb As ComboBox = DirectCast(ctl, ComboBox)
                If cb.SelectedIndex <= 0 Then Return ""
                Return cb.SelectedItem.ToString()
            Case FieldKind.PilihanSql
                Dim pilih As ComboItem = TryCast(DirectCast(ctl, ComboBox).SelectedItem, ComboItem)
                If pilih Is Nothing Then Return ""
                Return pilih.Value
            Case FieldKind.Radio
                For Each rb As Control In ctl.Controls
                    If DirectCast(rb, RadioButton).Checked Then Return rb.Text
                Next
                Return ""
            Case FieldKind.Tanggal
                Return DirectCast(ctl, DateTimePicker).Value.Date
            Case FieldKind.Gambar
                Return imageBytes
        End Select
        Return ""
    End Function

    Private Function IsEmptyValue(f As FieldDef, v As Object) As Boolean
        If f.Kind = FieldKind.Gambar Then Return imageBytes Is Nothing
        If f.Kind = FieldKind.Tanggal Then Return False
        Return TypeOf v Is String AndAlso CStr(v) = ""
    End Function

#End Region

#Region "Simpan"

    Private Sub Save()
        Dim isEdit As Boolean = (editId IsNot Nothing)

        Dim pertama As Control = Nothing
        For Each f As FieldDef In cfg.Fields
            Dim ctl As Control = inputs(f.Column)
            errProv.SetError(ctl, "")
            If isEdit AndAlso Not f.EditableOnUpdate Then Continue For

            Dim nilai As Object = ReadValue(f)
            Dim pesan As String = ""
            If IsEmptyValue(f, nilai) Then
                pesan = "Wajib diisi"
            ElseIf f.IsEmail AndAlso Not System.Text.RegularExpressions.Regex.IsMatch(CStr(nilai), "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then
                pesan = "Format email tidak valid, contoh: nama@domain.com"
            ElseIf f.Kind = FieldKind.Sandi AndAlso CStr(nilai).Length < 6 Then
                pesan = "Minimal 6 karakter"
            End If
            If pesan <> "" Then
                errProv.SetError(ctl, pesan)
                If pertama Is Nothing Then pertama = ctl
            End If
        Next
        If pertama IsNot Nothing Then
            Theme.Toast("Lengkapi kolom yang bertanda merah", Tone.Bahaya)
            pertama.Focus()
            Return
        End If

        Try
            If cfg.UniqueColumn <> "" Then
                Dim uf As FieldDef = cfg.Fields.Find(Function(x) x.Column = cfg.UniqueColumn)
                Dim uv As String = CStr(ReadValue(uf))
                Dim dup As Integer = Db.ScalarInt(
                    $"SELECT COUNT(*) FROM `{cfg.Table}` WHERE `{cfg.UniqueColumn}` = @v AND `{cfg.PkColumn}` <> @id",
                    Db.P("@v", uv), Db.P("@id", txtId.Text))
                If dup > 0 Then
                    errProv.SetError(inputs(cfg.UniqueColumn), cfg.UniqueLabel & " sudah digunakan, gunakan yang berbeda")
                    Theme.Toast(cfg.UniqueLabel & " sudah ada", Tone.Bahaya)
                    inputs(cfg.UniqueColumn).Focus()
                    Return
                End If
            End If

            If isEdit Then
                DoUpdate()
                Theme.Toast("Data berhasil diperbarui")
            Else
                DoInsert()
                Theme.Toast("Data berhasil ditambahkan")
            End If
            ShowList()
        Catch ex As MySqlException
            Theme.Fail("Data gagal disimpan." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub DoInsert()
        Dim cols As New List(Of String)()
        Dim marks As New List(Of String)()
        Dim ps As New List(Of MySqlParameter)()

        cols.Add("`" & cfg.PkColumn & "`")
        marks.Add("@id")
        ps.Add(Db.P("@id", txtId.Text))

        For i As Integer = 0 To cfg.Fields.Count - 1
            Dim f As FieldDef = cfg.Fields(i)
            Dim v As Object = ReadValue(f)
            If f.Kind = FieldKind.Sandi Then v = PasswordHasher.Hash(CStr(v))
            cols.Add("`" & f.Column & "`")
            marks.Add("@p" & i)
            ps.Add(Db.P("@p" & i, v))
        Next

        Dim colList As String = String.Join(", ", cols)
        Dim markList As String = String.Join(", ", marks)
        Db.Execute($"INSERT INTO `{cfg.Table}` ({colList}) VALUES ({markList})", ps.ToArray())
    End Sub

    Private Sub DoUpdate()
        Dim sets As New List(Of String)()
        Dim ps As New List(Of MySqlParameter)()

        For i As Integer = 0 To cfg.Fields.Count - 1
            Dim f As FieldDef = cfg.Fields(i)
            If Not f.EditableOnUpdate Then Continue For
            If f.Kind = FieldKind.Gambar AndAlso Not imageChanged Then Continue For
            sets.Add("`" & f.Column & "` = @p" & i)
            ps.Add(Db.P("@p" & i, ReadValue(f)))
        Next
        ps.Add(Db.P("@id", editId))

        Dim setList As String = String.Join(", ", sets)
        Db.Execute($"UPDATE `{cfg.Table}` SET {setList} WHERE `{cfg.PkColumn}` = @id", ps.ToArray())
    End Sub

#End Region

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            searchTimer.Stop()
            searchTimer.Dispose()
            errProv.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
