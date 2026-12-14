Imports System.Drawing.Drawing2D
Imports System.IO

''' <summary>Warna, font, dan helper UI modern yang dipakai semua form.</summary>
Public Module Theme

    Public ReadOnly Teal As Color = Color.FromArgb(0, 153, 153)
    Public ReadOnly TealDark As Color = Color.FromArgb(0, 120, 120)
    Public ReadOnly SidebarBack As Color = Color.FromArgb(26, 35, 46)
    Public ReadOnly PageBack As Color = Color.FromArgb(241, 245, 249)
    Public ReadOnly TextDark As Color = Color.FromArgb(30, 41, 59)
    Public ReadOnly TextMuted As Color = Color.FromArgb(100, 116, 139)
    Public ReadOnly Danger As Color = Color.FromArgb(220, 53, 69)
    Public ReadOnly Amber As Color = Color.FromArgb(240, 160, 40)
    Public ReadOnly Gray As Color = Color.FromArgb(108, 117, 125)
    Public ReadOnly GridHoverBack As Color = Color.FromArgb(232, 247, 247)

    Public ReadOnly BaseFont As New Font("Segoe UI", 10.0F)
    Public ReadOnly BoldFont As New Font("Segoe UI", 10.0F, FontStyle.Bold)
    Public ReadOnly TitleFont As New Font("Segoe UI", 16.0F, FontStyle.Bold)
    Public ReadOnly SubTitleFont As New Font("Segoe UI", 13.0F, FontStyle.Bold)
    Public ReadOnly IconFont As New Font("Segoe MDL2 Assets", 13.0F)

    Public Function RoundPath(r As Rectangle, radius As Integer) As GraphicsPath
        Dim p As New GraphicsPath()
        Dim d As Integer = radius * 2
        If r.Width <= d OrElse r.Height <= d OrElse radius <= 0 Then
            p.AddRectangle(r)
            Return p
        End If
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        p.CloseFigure()
        Return p
    End Function

    Public Sub ApplyRounded(ctl As Control, Optional radius As Integer = 8)
        Dim updateRegion As Action =
            Sub()
                If ctl.Width <= 0 OrElse ctl.Height <= 0 Then Return
                Using path As GraphicsPath = RoundPath(New Rectangle(0, 0, ctl.Width, ctl.Height), radius)
                    ctl.Region = New Region(path)
                End Using
            End Sub
        updateRegion()
        AddHandler ctl.SizeChanged, Sub(s, e) updateRegion()
    End Sub

    Public Function MakeButton(text As String, back As Color, Optional width As Integer = 110) As Button
        Dim b As New Button With {
            .Text = text,
            .BackColor = back,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Font = BoldFont,
            .Size = New Size(width, 36),
            .Cursor = Cursors.Hand,
            .UseVisualStyleBackColor = False,
            .Margin = New Padding(0, 0, 8, 0)
        }
        b.FlatAppearance.BorderSize = 0
        b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(back, 0.08F)
        b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.16F)
        AddHandler b.EnabledChanged,
            Sub(s, e)
                b.BackColor = If(b.Enabled, back, Color.FromArgb(190, 196, 200))
            End Sub
        ApplyRounded(b, 8)
        Return b
    End Function

    Private Sub EnableDoubleBuffer(g As DataGridView)
        Try
            Dim pi As System.Reflection.PropertyInfo = GetType(DataGridView).GetProperty(
                "DoubleBuffered", System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
            If pi IsNot Nothing Then pi.SetValue(g, True)
        Catch
        End Try
    End Sub

    Public Sub StyleGrid(g As DataGridView)
        g.Dock = DockStyle.Fill
        g.ReadOnly = True
        g.AllowUserToAddRows = False
        g.AllowUserToDeleteRows = False
        g.AllowUserToResizeRows = False
        g.RowHeadersVisible = False
        g.MultiSelect = False
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        g.BackgroundColor = Color.White
        g.BorderStyle = BorderStyle.None
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.GridColor = Color.FromArgb(230, 236, 240)
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = 42
        g.ColumnHeadersDefaultCellStyle.BackColor = Teal
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        g.ColumnHeadersDefaultCellStyle.Font = BoldFont
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Teal
        g.DefaultCellStyle.Font = BaseFont
        g.DefaultCellStyle.ForeColor = TextDark
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 235, 235)
        g.DefaultCellStyle.SelectionForeColor = TextDark
        g.RowTemplate.Height = 36
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        g.DefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        g.ColumnHeadersDefaultCellStyle.Padding = New Padding(6, 0, 6, 0)
        EnableDoubleBuffer(g)

        ' Efek hover baris yang halus
        Dim hoverRow As Integer = -1
        AddHandler g.CellMouseEnter,
            Sub(s, e)
                If e.RowIndex >= 0 AndAlso e.RowIndex <> hoverRow Then
                    If hoverRow >= 0 AndAlso hoverRow < g.Rows.Count Then
                        g.Rows(hoverRow).DefaultCellStyle.BackColor = Color.Empty
                    End If
                    hoverRow = e.RowIndex
                    g.Rows(hoverRow).DefaultCellStyle.BackColor = GridHoverBack
                End If
            End Sub
        AddHandler g.MouseLeave,
            Sub(s, e)
                If hoverRow >= 0 AndAlso hoverRow < g.Rows.Count Then
                    g.Rows(hoverRow).DefaultCellStyle.BackColor = Color.Empty
                End If
                hoverRow = -1
            End Sub

        ' Empty state saat tabel kosong
        AddHandler g.Paint,
            Sub(s, e)
                If g.Rows.Count = 0 Then
                    Dim area As New Rectangle(0, g.ColumnHeadersHeight, g.Width, Math.Max(40, g.Height - g.ColumnHeadersHeight))
                    Using br As New SolidBrush(TextMuted),
                          sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                        e.Graphics.DrawString("Tidak ada data untuk ditampilkan", BaseFont, br, area, sf)
                    End Using
                End If
            End Sub
    End Sub

    ''' <summary>Membungkus kontrol (mis. DataGridView) dalam kartu putih berbingkai halus.</summary>
    Public Function WrapCard(child As Control, Optional pad As Integer = 8) As Panel
        Dim p As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(pad)
        }
        AddHandler p.Paint,
            Sub(s, e)
                Using pen As New Pen(Color.FromArgb(226, 232, 240), 1.0F)
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1)
                End Using
            End Sub
        p.Controls.Add(child)
        Return p
    End Function

    Public Function LoadImage(fileName As String) As Image
        Try
            Dim path As String = System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", fileName)
            If File.Exists(path) Then Return BytesToImage(File.ReadAllBytes(path))
        Catch
        End Try
        Return Nothing
    End Function

    ''' <summary>Logo untuk kop laporan: Resources\LogoInstansi.png jika ada, jika tidak logo aplikasi.</summary>
    Public Function LoadLogoInstansi() As Image
        Dim img As Image = LoadImage("LogoInstansi.png")
        If img Is Nothing Then img = LoadImage("LogoAppPerpus.png")
        Return img
    End Function

    ''' <summary>Notifikasi kecil yang hilang sendiri (untuk pesan sukses / info ringan).</summary>
    Public Sub Toast(text As String, Optional kind As Tone = Tone.Sukses)
        ToastForm.Tampil(text, kind)
    End Sub

    Public Sub Info(text As String)
        MessageBox.Show(text, "Pesan", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub Warn(text As String)
        MessageBox.Show(text, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub Fail(text As String)
        MessageBox.Show(text, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Function Ask(text As String, title As String) As Boolean
        Return MessageBox.Show(text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

End Module
