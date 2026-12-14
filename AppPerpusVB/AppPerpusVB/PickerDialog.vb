Imports MySqlConnector

''' <summary>
''' Dialog pencarian generik: dipakai untuk memilih anggota, buku, dan data peminjaman aktif.
''' </summary>
Public Class PickerDialog
    Inherits Form

    Private Const MaxRows As Integer = 200

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property SelectedRow As DataRow = Nothing

    Private ReadOnly selectSql As String
    Private ReadOnly baseWhere As String
    Private ReadOnly orderBy As String
    Private ReadOnly searchCols As String()
    Private ReadOnly cols As List(Of GridCol)
    Private data As DataTable = Nothing

    Private ReadOnly txtSearch As New TextBox With {.Dock = DockStyle.Fill, .PlaceholderText = "Ketik untuk mencari...", .Font = Theme.BaseFont}
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly lblInfo As New Label With {.AutoSize = True, .ForeColor = Theme.TextMuted, .Anchor = AnchorStyles.Left}
    Private ReadOnly btnPilih As Button = Theme.MakeButton("PILIH", Theme.Teal, 110)
    Private ReadOnly btnBatal As Button = Theme.MakeButton("BATAL", Theme.Gray, 110)

    Public Sub New(title As String, selectSql As String, baseWhere As String,
                   searchCols As String(), orderBy As String, cols As List(Of GridCol))
        Me.selectSql = selectSql
        Me.baseWhere = baseWhere
        Me.searchCols = searchCols
        Me.orderBy = orderBy
        Me.cols = cols

        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Text = title
        ClientSize = New Size(960, 540)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        Font = Theme.BaseFont
        BackColor = Theme.PageBack

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(16)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))

        root.Controls.Add(txtSearch, 0, 0)

        Theme.StyleGrid(grid)
        For Each c As GridCol In cols
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = c.Source, .HeaderText = c.Header})
        Next
        root.Controls.Add(grid, 0, 1)

        Dim bottom As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1}
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        bottom.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        Dim pnlBtn As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Anchor = AnchorStyles.Right}
        pnlBtn.Controls.AddRange(New Control() {btnPilih, btnBatal})
        bottom.Controls.Add(lblInfo, 0, 0)
        bottom.Controls.Add(pnlBtn, 1, 0)
        root.Controls.Add(bottom, 0, 2)

        Controls.Add(root)

        AcceptButton = btnPilih
        CancelButton = btnBatal
        AddHandler txtSearch.TextChanged, Sub(s, e) LoadData()
        AddHandler btnPilih.Click, Sub(s, e) PilihBaris()
        AddHandler btnBatal.Click, Sub(s, e) DialogResult = DialogResult.Cancel
        AddHandler grid.CellDoubleClick,
            Sub(s, e)
                If e.RowIndex >= 0 Then PilihBaris()
            End Sub

        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim ps As New List(Of MySqlParameter)()
            Dim conds As New List(Of String)()
            If baseWhere <> "" Then conds.Add("(" & baseWhere & ")")

            Dim q As String = txtSearch.Text.Trim()
            If q <> "" AndAlso searchCols.Length > 0 Then
                Dim parts As New List(Of String)()
                For Each c As String In searchCols
                    parts.Add(c & " LIKE @q")
                Next
                conds.Add("(" & String.Join(" OR ", parts) & ")")
                ps.Add(Db.P("@q", "%" & q & "%"))
            End If

            Dim sql As String = selectSql
            If conds.Count > 0 Then sql &= " WHERE " & String.Join(" AND ", conds)
            sql &= " ORDER BY " & orderBy & " LIMIT " & MaxRows.ToString()

            data = Db.GetTable(sql, ps.ToArray())

            grid.Rows.Clear()
            For i As Integer = 0 To data.Rows.Count - 1
                Dim vals As New List(Of Object)()
                For Each c As GridCol In cols
                    Dim v As Object = data.Rows(i)(c.Source)
                    If IsDBNull(v) Then
                        vals.Add("")
                    ElseIf TypeOf v Is DateTime Then
                        vals.Add(CDate(v).ToString("dd-MM-yyyy"))
                    Else
                        vals.Add(v.ToString())
                    End If
                Next
                Dim idx As Integer = grid.Rows.Add(vals.ToArray())
                grid.Rows(idx).Tag = i
            Next
            grid.ClearSelection()

            lblInfo.Text = If(data.Rows.Count >= MaxRows,
                              $"Menampilkan {MaxRows} data pertama, gunakan pencarian untuk mempersempit.",
                              $"{data.Rows.Count} data ditemukan.")
        Catch ex As Exception
            Theme.Fail("Gagal memuat data." & vbCrLf & ex.Message)
        End Try
    End Sub

    Private Sub PilihBaris()
        If grid.SelectedRows.Count = 0 Then
            Theme.Warn("Pilih dahulu salah satu data")
            Return
        End If
        SelectedRow = data.Rows(CInt(grid.SelectedRows(0).Tag))
        DialogResult = DialogResult.OK
    End Sub

End Class
