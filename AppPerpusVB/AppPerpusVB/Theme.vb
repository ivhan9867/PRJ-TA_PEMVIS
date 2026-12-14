Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO
Imports System.Runtime.InteropServices

''' <summary>
''' Palet Royal Navy + Coral Red + Ice White, font Poppins (bundled via PrivateFontCollection),
''' modern SaaS DataGridView, anti-aliased RoundedButton, dan hidden smooth scroll helper.
''' </summary>
Public Module Theme

    <DllImport("user32.dll")>
    Private Function ShowScrollBar(hWnd As IntPtr, wBar As Integer, bShow As Boolean) As Boolean
    End Function

    Private Const SB_BOTH As Integer = 3

    ' ---- Palet Utama (Royal Navy + Coral Red + Soft Ice) ----
    Public ReadOnly Teal As Color = Color.FromArgb(16, 52, 122)         ' Primary Royal Blue
    Public ReadOnly TealDark As Color = Color.FromArgb(11, 42, 107)     ' Deep Royal Navy
    Public ReadOnly SidebarBack As Color = Color.FromArgb(11, 42, 107)  ' Sidebar Royal Navy
    Public ReadOnly PageBack As Color = Color.FromArgb(244, 246, 251)   ' Soft Ice White
    Public ReadOnly TextDark As Color = Color.FromArgb(17, 28, 68)      ' Deep Navy Text
    Public ReadOnly TextMuted As Color = Color.FromArgb(112, 126, 174)  ' Cool Slate Muted
    Public ReadOnly Coral As Color = Color.FromArgb(235, 77, 75)        ' Coral Red Accent
    Public ReadOnly SoftCoral As Color = Color.FromArgb(247, 138, 136)  ' Soft Peach Accent
    Public ReadOnly Danger As Color = Color.FromArgb(235, 77, 75)       ' Coral Red Danger
    Public ReadOnly Amber As Color = Color.FromArgb(245, 158, 11)       ' Warm Amber
    Public ReadOnly Gray As Color = Color.FromArgb(100, 116, 139)       ' Neutral Slate
    Public ReadOnly GridHoverBack As Color = Color.FromArgb(244, 247, 255)
    Public ReadOnly GridSelectBack As Color = Color.FromArgb(233, 240, 255)
    Public ReadOnly GridHeaderBack As Color = Color.FromArgb(243, 246, 253)
    Public ReadOnly CardEdge As Color = Color.FromArgb(228, 234, 246)
    Public ReadOnly InputEdge As Color = Color.FromArgb(214, 222, 238)

    ' ---- Bundled Poppins Font Engine ----
    Private ReadOnly FontColl As New PrivateFontCollection()
    Private ReadOnly FamRegular As FontFamily
    Private ReadOnly FamMedium As FontFamily
    Private ReadOnly FamSemiBold As FontFamily

    Public ReadOnly BaseFont As Font
    Public ReadOnly BoldFont As Font
    Public ReadOnly TitleFont As Font
    Public ReadOnly SubTitleFont As Font
    Public ReadOnly IconFont As New Font("Segoe MDL2 Assets", 13.0F)

    Sub New()
        Try
            Dim dir As String = Path.Combine(AppContext.BaseDirectory, "Resources", "Fonts")
            If Directory.Exists(dir) Then
                For Each f As String In Directory.GetFiles(dir, "Poppins-*.ttf")
                    FontColl.AddFontFile(f)
                Next
            End If
        Catch
        End Try

        For Each fam As FontFamily In FontColl.Families
            If fam.Name.Equals("Poppins", StringComparison.OrdinalIgnoreCase) Then
                FamRegular = fam
            ElseIf fam.Name.Equals("Poppins Medium", StringComparison.OrdinalIgnoreCase) Then
                FamMedium = fam
            ElseIf fam.Name.Equals("Poppins SemiBold", StringComparison.OrdinalIgnoreCase) Then
                FamSemiBold = fam
            End If
        Next

        BaseFont = UiFont(9.25F, FontStyle.Regular)
        BoldFont = SemiBold(9.25F)
        TitleFont = UiFont(15.0F, FontStyle.Bold)
        SubTitleFont = UiFont(11.5F, FontStyle.Bold)
    End Sub

    ''' <summary>Membuat font Poppins (memakai bundled TTF, fallback ke system Poppins / Segoe UI).</summary>
    Public Function UiFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
        If FamRegular IsNot Nothing Then
            If FamRegular.IsStyleAvailable(style) Then
                Return New Font(FamRegular, size, style)
            End If
            Return New Font(FamRegular, size, FontStyle.Regular)
        End If
        Try
            Return New Font("Poppins", size, style)
        Catch
            Return New Font("Segoe UI", size, style)
        End Try
    End Function

    Public Function MediumFont(size As Single) As Font
        If FamMedium IsNot Nothing Then Return New Font(FamMedium, size, FontStyle.Regular)
        Return UiFont(size, FontStyle.Regular)
    End Function

    Public Function SemiBold(size As Single) As Font
        If FamSemiBold IsNot Nothing Then Return New Font(FamSemiBold, size, FontStyle.Regular)
        Return UiFont(size, FontStyle.Bold)
    End Function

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

    ''' <summary>Menyembunyikan scrollbar bawaan Windows pada Panel/UserControl sambil mempertahankan scroll mouse-wheel.</summary>
    Public Sub HideScrollBars(ctl As ScrollableControl)
        Dim hide As Action =
            Sub()
                If ctl.IsHandleCreated Then
                    ShowScrollBar(ctl.Handle, SB_BOTH, False)
                End If
            End Sub
        AddHandler ctl.HandleCreated, Sub(s, e) hide()
        AddHandler ctl.Layout, Sub(s, e) hide()
        AddHandler ctl.Resize, Sub(s, e) hide()
        AddHandler ctl.Scroll, Sub(s, e) hide()
        AddHandler ctl.MouseWheel, Sub(s, e) hide()
        hide()
    End Sub

    ''' <summary>Membungkus TextBox menjadi input modern membulat dengan efek fokus Royal Navy.</summary>
    Public Function WrapInput(tb As TextBox, Optional width As Integer = 280, Optional height As Integer = 38, Optional leadingIcon As String = "") As Panel
        Dim focused As Boolean = False
        Dim box As New Panel With {
            .Size = New Size(width, height),
            .BackColor = Color.Transparent,
            .Cursor = Cursors.IBeam
        }
        tb.BorderStyle = BorderStyle.None
        tb.BackColor = Color.White
        tb.ForeColor = TextDark
        tb.Font = UiFont(9.5F)

        Dim leftPad As Integer = If(leadingIcon <> "", 34, 12)
        tb.Location = New Point(leftPad, Math.Max(4, (height - tb.PreferredHeight) \ 2))
        tb.Width = Math.Max(40, width - leftPad - 12)
        tb.Anchor = AnchorStyles.Left Or AnchorStyles.Right

        AddHandler box.Paint,
            Sub(s, e)
                Dim g As Graphics = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                Dim borderCol As Color = If(focused, Teal, InputEdge)
                Dim penW As Single = If(focused, 1.6F, 1.0F)
                Using path As GraphicsPath = RoundPath(New Rectangle(1, 1, box.Width - 3, box.Height - 3), 10),
                      br As New SolidBrush(Color.White),
                      pen As New Pen(borderCol, penW)
                    g.FillPath(br, path)
                    g.DrawPath(pen, path)
                End Using
                If leadingIcon <> "" Then
                    Using fIc As New Font("Segoe MDL2 Assets", 10.5F),
                          brIc As New SolidBrush(If(focused, Teal, TextMuted)),
                          sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                        g.DrawString(leadingIcon, fIc, brIc, New RectangleF(8, 0, 22, box.Height), sfC)
                    End Using
                End If
            End Sub
        AddHandler box.Click, Sub(s, e) tb.Focus()
        AddHandler tb.GotFocus,
            Sub(s, e)
                focused = True
                box.Invalidate()
            End Sub
        AddHandler tb.LostFocus,
            Sub(s, e)
                focused = False
                box.Invalidate()
            End Sub
        box.Controls.Add(tb)
        Return box
    End Function

    ''' <summary>Animasi fade-in halus saat Form dibuka.</summary>
    Public Sub FadeInForm(f As Form, Optional stepAmt As Double = 0.14)
        f.Opacity = 0.0
        Dim t As New System.Windows.Forms.Timer With {.Interval = 16}
        AddHandler t.Tick,
            Sub(s, e)
                If f.IsDisposed Then
                    t.Stop()
                    t.Dispose()
                    Return
                End If
                If f.Opacity + stepAmt >= 1.0 Then
                    f.Opacity = 1.0
                    t.Stop()
                    t.Dispose()
                Else
                    f.Opacity += stepAmt
                End If
            End Sub
        AddHandler f.Shown, Sub(s, e) t.Start()
    End Sub

    Public Function MakeButton(text As String, back As Color, Optional width As Integer = 114) As Button
        Return New RoundedButton(back, Color.White, 10) With {
            .Text = text,
            .Font = SemiBold(8.75F),
            .Size = New Size(width, 38),
            .Margin = New Padding(0, 0, 8, 0)
        }
    End Function

    Private Sub EnableDoubleBuffer(g As DataGridView)
        Try
            Dim pi As System.Reflection.PropertyInfo = GetType(DataGridView).GetProperty(
                "DoubleBuffered", System.Reflection.BindingFlags.Instance Or System.Reflection.BindingFlags.NonPublic)
            If pi IsNot Nothing Then pi.SetValue(g, True)
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Redesign tabel modern bergaya SaaS (header soft-ice dengan teks Navy, garis pemisah halus,
    ''' ID pill badge, indikator aksen kiri pada baris terpilih, hover halus, dan scrollbar tersembunyi + wheel scroll).
    ''' </summary>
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
        g.ScrollBars = ScrollBars.None
        g.BackgroundColor = Color.White
        g.BorderStyle = BorderStyle.None
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.GridColor = Color.FromArgb(238, 242, 250)
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = 44
        g.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack
        g.ColumnHeadersDefaultCellStyle.ForeColor = SidebarBack
        g.ColumnHeadersDefaultCellStyle.Font = SemiBold(8.5F)
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderBack
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = SidebarBack
        g.DefaultCellStyle.Font = UiFont(8.85F)
        g.DefaultCellStyle.ForeColor = TextDark
        g.DefaultCellStyle.SelectionBackColor = GridSelectBack
        g.DefaultCellStyle.SelectionForeColor = TextDark
        g.RowTemplate.Height = 42
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 254)
        g.DefaultCellStyle.Padding = New Padding(10, 0, 10, 0)
        g.ColumnHeadersDefaultCellStyle.Padding = New Padding(10, 0, 10, 0)
        EnableDoubleBuffer(g)

        ' Smooth mouse-wheel scrolling tanpa scrollbar bawaan Windows
        AddHandler g.MouseWheel,
            Sub(s, e)
                If g.RowCount = 0 Then Return
                Dim delta As Integer = If(e.Delta > 0, -2, 2)
                Dim cur As Integer = If(g.FirstDisplayedScrollingRowIndex < 0, 0, g.FirstDisplayedScrollingRowIndex)
                Dim target As Integer = Math.Max(0, Math.Min(g.RowCount - 1, cur + delta))
                Try
                    g.FirstDisplayedScrollingRowIndex = target
                Catch
                End Try
            End Sub

        ' Efek hover baris halus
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

        ' Custom CellPainting: garis bawah header tegas, aksen kiri baris terpilih, dan ID pill badge!
        AddHandler g.CellPainting,
            Sub(s, e)
                If e.RowIndex = -1 AndAlso e.ColumnIndex >= 0 Then
                    e.PaintBackground(e.CellBounds, False)
                    e.PaintContent(e.CellBounds)
                    Using penHdr As New Pen(Color.FromArgb(220, 229, 245), 1.5F)
                        e.Graphics.DrawLine(penHdr, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1)
                    End Using
                    e.Handled = True
                    Return
                End If

                If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

                Dim colName As String = g.Columns(e.ColumnIndex).Name
                Dim isSel As Boolean = (e.State And DataGridViewElementStates.Selected) = DataGridViewElementStates.Selected

                ' ID pill badge otomatis untuk kolom ID_*
                If colName.StartsWith("ID_", StringComparison.OrdinalIgnoreCase) AndAlso e.FormattedValue IsNot Nothing Then
                    Dim txt As String = e.FormattedValue.ToString()
                    If txt <> "" Then
                        e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)
                        Dim gr As Graphics = e.Graphics
                        gr.SmoothingMode = SmoothingMode.AntiAlias
                        gr.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                        Using fId As Font = SemiBold(8.0F),
                              brBg As New SolidBrush(If(isSel, Color.White, Color.FromArgb(240, 244, 253))),
                              brFg As New SolidBrush(SidebarBack),
                              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .FormatFlags = StringFormatFlags.NoWrap}
                            Dim pw As Single = Math.Min(e.CellBounds.Width - 14.0F, gr.MeasureString(txt, fId).Width + 16.0F)
                            Dim ph As Single = 24.0F
                            Dim pr As New RectangleF(e.CellBounds.X + 8.0F, e.CellBounds.Y + (e.CellBounds.Height - ph) / 2.0F, pw, ph)
                            Using pp As GraphicsPath = DrawUtil.RoundRect(pr, 7.0F)
                                gr.FillPath(brBg, pp)
                            End Using
                            gr.DrawString(txt, fId, brFg, pr, sf)
                        End Using
                        If e.ColumnIndex = 0 AndAlso isSel Then
                            Using brBar As New SolidBrush(SidebarBack)
                                e.Graphics.FillRectangle(brBar, e.CellBounds.X, e.CellBounds.Y + 4, 3, e.CellBounds.Height - 8)
                            End Using
                        End If
                        e.Handled = True
                        Return
                    End If
                End If

                ' Garis aksen Royal Navy di sisi kiri kolom pertama saat baris dipilih
                If e.ColumnIndex = 0 AndAlso isSel Then
                    e.Paint(e.CellBounds, DataGridViewPaintParts.All)
                    Using brBar As New SolidBrush(SidebarBack)
                        e.Graphics.FillRectangle(brBar, e.CellBounds.X, e.CellBounds.Y + 4, 3, e.CellBounds.Height - 8)
                    End Using
                    e.Handled = True
                End If
            End Sub

        ' Empty state bersih saat tabel kosong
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

    ''' <summary>Membungkus kontrol dalam kartu putih bersudut membulat dan bayangan lembut.</summary>
    Public Function WrapCard(child As Control, Optional pad As Integer = 10) As Panel
        Dim p As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = PageBack,
            .Padding = New Padding(pad + 2, pad + 2, pad + 4, pad + 4)
        }
        AddHandler p.Paint,
            Sub(s, e)
                Dim g As Graphics = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                Using sh As GraphicsPath = RoundPath(New Rectangle(3, 4, p.Width - 6, p.Height - 6), 16),
                      shBr As New SolidBrush(Color.FromArgb(14, 17, 28, 68))
                    g.FillPath(shBr, sh)
                End Using
                Using path As GraphicsPath = RoundPath(New Rectangle(1, 1, p.Width - 5, p.Height - 5), 16),
                      br As New SolidBrush(Color.White),
                      pen As New Pen(CardEdge, 1.0F)
                    g.FillPath(br, path)
                    g.DrawPath(pen, path)
                End Using
            End Sub
        AddHandler p.Resize, Sub(s, e) p.Invalidate()
        p.Controls.Add(child)
        Return p
    End Function

    Public Function LoadAppIcon() As Icon
        Try
            Dim icoPath As String = System.IO.Path.Combine(AppContext.BaseDirectory, "Resources", "AppIcon.ico")
            If File.Exists(icoPath) Then Return New Icon(icoPath)
            Dim logo As Image = LoadImage("LogoAppPerpus.png")
            If logo IsNot Nothing Then Return Icon.FromHandle(DirectCast(logo, Bitmap).GetHicon())
        Catch
        End Try
        Return Nothing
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

''' <summary>
''' Tombol 100% anti-aliased (GDI+ penuh tanpa Control.Region clipping),
''' sehingga sudut dan teks tetap tajam tanpa pecah-pecah di ukuran mini, normal, maupun maximize.
''' </summary>
Public Class RoundedButton
    Inherits Button

    Private ReadOnly baseBack As Color
    Private ReadOnly radius As Integer
    Private isHover As Boolean = False
    Private isDown As Boolean = False

    Public Sub New(fill As Color, fore As Color, Optional cornerRadius As Integer = 10)
        baseBack = fill
        radius = cornerRadius
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        UseVisualStyleBackColor = False
        BackColor = fill
        ForeColor = fore
        Cursor = Cursors.Hand
    End Sub

    Private Function OuterBackColor() As Color
        Dim p As Control = Parent
        While p IsNot Nothing
            If p.BackColor <> Color.Transparent AndAlso p.BackColor.A = 255 Then
                Return p.BackColor
            End If
            p = p.Parent
        End While
        Return Theme.PageBack
    End Function

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        isHover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        isHover = False
        isDown = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        If mevent.Button = MouseButtons.Left Then
            isDown = True
            Invalidate()
        End If
        MyBase.OnMouseDown(mevent)
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        isDown = False
        Invalidate()
        MyBase.OnMouseUp(mevent)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        Invalidate()
        MyBase.OnEnabledChanged(e)
    End Sub

    Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
        Dim g As Graphics = pevent.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        g.Clear(OuterBackColor())

        Dim fill As Color
        If Not Enabled Then
            fill = Color.FromArgb(198, 206, 222)
        ElseIf isDown Then
            fill = ControlPaint.Dark(baseBack, 0.14F)
        ElseIf isHover Then
            fill = ControlPaint.Dark(baseBack, 0.07F)
        Else
            fill = baseBack
        End If

        Dim rect As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
        Using p As GraphicsPath = DrawUtil.RoundRect(rect, CSng(radius)),
              brFill As New SolidBrush(fill),
              brTxt As New SolidBrush(If(Enabled, ForeColor, Color.FromArgb(245, 247, 252))),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
            g.FillPath(brFill, p)
            g.DrawString(Text, Font, brTxt, rect, sf)
        End Using
    End Sub

End Class
