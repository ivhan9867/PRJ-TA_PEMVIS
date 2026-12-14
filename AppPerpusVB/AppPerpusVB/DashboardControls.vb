Imports System.Drawing.Drawing2D
Imports System.Drawing.Text

Public Enum Tone
    Netral
    Sukses
    Peringatan
    Bahaya
End Enum

''' <summary>Helper gambar untuk kontrol dashboard.</summary>
Friend Module DrawUtil

    Public ReadOnly EdgeColor As Color = Color.FromArgb(225, 229, 232)
    Public ReadOnly GridColor As Color = Color.FromArgb(232, 236, 239)
    Public ReadOnly ColBlue As Color = Color.FromArgb(42, 120, 214)
    Public ReadOnly ColAqua As Color = Color.FromArgb(27, 175, 122)
    Public ReadOnly ColRed As Color = Color.FromArgb(208, 59, 59)

    Public Function ToneColor(t As Tone) As Color
        Select Case t
            Case Tone.Sukses
                Return Color.FromArgb(20, 130, 80)
            Case Tone.Peringatan
                Return Color.FromArgb(170, 105, 0)
            Case Tone.Bahaya
                Return Color.FromArgb(190, 40, 55)
            Case Else
                Return Theme.TextMuted
        End Select
    End Function

    Public Sub Setup(g As Graphics)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
    End Sub

    Public Function RoundRect(r As RectangleF, radius As Single) As GraphicsPath
        Dim d As Single = radius * 2.0F
        Dim p As New GraphicsPath()
        p.AddArc(r.X, r.Y, d, d, 180.0F, 90.0F)
        p.AddArc(r.Right - d, r.Y, d, d, 270.0F, 90.0F)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0.0F, 90.0F)
        p.AddArc(r.X, r.Bottom - d, d, d, 90.0F, 90.0F)
        p.CloseFigure()
        Return p
    End Function

    ''' <summary>Batang dengan sudut atas membulat, sudut bawah siku.</summary>
    Public Function TopRound(r As RectangleF, radius As Single) As GraphicsPath
        Dim rad As Single = Math.Min(radius, Math.Min(r.Width / 2.0F, r.Height))
        Dim d As Single = rad * 2.0F
        Dim p As New GraphicsPath()
        If rad < 0.5F Then
            p.AddRectangle(r)
            Return p
        End If
        p.AddArc(r.X, r.Y, d, d, 180.0F, 90.0F)
        p.AddArc(r.Right - d, r.Y, d, d, 270.0F, 90.0F)
        p.AddLine(r.Right, r.Y + rad, r.Right, r.Bottom)
        p.AddLine(r.Right, r.Bottom, r.X, r.Bottom)
        p.CloseFigure()
        Return p
    End Function

    Public Sub PaintCardBackground(g As Graphics, w As Integer, h As Integer, parentBack As Color, fill As Color, edge As Color)
        g.Clear(parentBack)
        ' Soft drop shadow
        Using shPath As GraphicsPath = RoundRect(New RectangleF(2.0F, 3.5F, w - 4.0F, h - 4.5F), 12.0F),
              shBr As New SolidBrush(Color.FromArgb(14, 15, 23, 42))
            g.FillPath(shBr, shPath)
        End Using
        Using path As GraphicsPath = RoundRect(New RectangleF(0.5F, 0.5F, w - 3.0F, h - 4.0F), 12.0F)
            Using br As New SolidBrush(fill)
                g.FillPath(br, path)
            End Using
            Using pen As New Pen(edge, 1.0F)
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub

End Module

''' <summary>Kartu angka ringkasan (judul, angka besar, keterangan, ikon).</summary>
Friend Class StatCard
    Inherits Control

    Private ReadOnly title As String
    Private ReadOnly glyph As String
    Private value As String = "-"
    Private caption As String = ""
    Private captionTone As Tone = Tone.Netral
    Private alert As Boolean = False
    Private isHover As Boolean = False

    Public Sub New(title As String, glyph As String)
        Me.title = title
        Me.glyph = glyph
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        isHover = True
        Invalidate()
        MyBase.OnMouseEnter(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        isHover = False
        Invalidate()
        MyBase.OnMouseLeave(e)
    End Sub

    Public Sub SetData(v As String, cap As String, t As Tone, Optional isAlert As Boolean = False)
        value = v
        caption = cap
        captionTone = t
        alert = isAlert
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        Dim pb As Color = If(Parent IsNot Nothing, Parent.BackColor, Theme.PageBack)
        Dim fill As Color = If(alert, Color.FromArgb(254, 242, 242), Color.White)
        Dim accent As Color = If(alert, Color.FromArgb(205, 43, 59), Theme.Teal)
        Dim edge As Color = If(isHover, accent, If(alert, Color.FromArgb(244, 199, 205), DrawUtil.EdgeColor))
        DrawUtil.PaintCardBackground(g, Width, Height, pb, fill, edge)

        ' Soft-tinted rounded icon badge
        Dim badgeRect As New RectangleF(Width - 52.0F, 12.0F, 36.0F, 36.0F)
        Using bp As GraphicsPath = DrawUtil.RoundRect(badgeRect, 9.0F),
              bBr As New SolidBrush(Color.FromArgb(28, accent))
            g.FillPath(bBr, bp)
        End Using

        Using brTitle As New SolidBrush(If(alert, accent, Theme.TextMuted)),
              brValue As New SolidBrush(If(alert, accent, Theme.TextDark)),
              brAccent As New SolidBrush(accent),
              brCap As New SolidBrush(DrawUtil.ToneColor(captionTone)),
              fValue As New Font("Segoe UI", 22.0F, FontStyle.Bold),
              fCap As New Font("Segoe UI", 9.0F),
              sfCenter As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(title, Theme.BaseFont, brTitle, 16.0F, 12.0F)
            g.DrawString(glyph, Theme.IconFont, brAccent, badgeRect, sfCenter)
            g.DrawString(value, fValue, brValue, 14.0F, 32.0F)
            g.DrawString(caption, fCap, brCap, 16.0F, Height - 28.0F)
        End Using
    End Sub

End Class

''' <summary>Panel kartu putih bersudut membulat dengan judul.</summary>
Friend Class CardPanel
    Inherits Panel

    Private ReadOnly title As String

    Public Sub New(title As String)
        Me.title = title
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        Padding = New Padding(14, 44, 14, 12)
        BackColor = Color.White
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        Dim pb As Color = If(Parent IsNot Nothing, Parent.BackColor, Theme.PageBack)
        DrawUtil.PaintCardBackground(g, Width, Height, pb, Color.White, DrawUtil.EdgeColor)
        Using br As New SolidBrush(Theme.TextDark)
            g.DrawString(title, Theme.BoldFont, br, 16.0F, 14.0F)
        End Using
    End Sub

End Class

''' <summary>Grafik batang berpasangan (dua seri) dengan tooltip saat disorot.</summary>
Friend Class BarChart
    Inherits Control

    Private labels As String() = New String() {}
    Private a As Double() = New Double() {}
    Private b As Double() = New Double() {}
    Private hover As Integer = -1
    Private ReadOnly nameA As String
    Private ReadOnly nameB As String

    Public Sub New(nameA As String, nameB As String)
        Me.nameA = nameA
        Me.nameB = nameB
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Dock = DockStyle.Fill
    End Sub

    Public Sub SetData(lbl As String(), s1 As Double(), s2 As Double())
        labels = lbl
        a = s1
        b = s2
        hover = -1
        Invalidate()
    End Sub

    Private Function TopValue() As Double
        Dim m As Double = 0
        For Each v As Double In a
            m = Math.Max(m, v)
        Next
        For Each v As Double In b
            m = Math.Max(m, v)
        Next
        Return Math.Max(4.0, Math.Ceiling(m / 4.0) * 4.0)
    End Function

    Private Function IsEmptyData() As Boolean
        For Each v As Double In a
            If v > 0 Then Return False
        Next
        For Each v As Double In b
            If v > 0 Then Return False
        Next
        Return True
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(BackColor)

        Dim px0 As Single = 30.0F
        Dim px1 As Single = Width - 4.0F
        Dim py0 As Single = 28.0F
        Dim py1 As Single = Height - 24.0F
        If px1 - px0 < 40.0F OrElse py1 - py0 < 30.0F Then Return

        Using fSmall As New Font("Segoe UI", 8.5F),
              brMuted As New SolidBrush(Theme.TextMuted),
              brText As New SolidBrush(Theme.TextDark),
              penGrid As New Pen(DrawUtil.GridColor, 1.0F),
              sfRight As New StringFormat With {.Alignment = StringAlignment.Far},
              sfCenter As New StringFormat With {.Alignment = StringAlignment.Center}

            ' legenda (kanan atas)
            Dim lx As Single = Width - 6.0F
            For k As Integer = 1 To 0 Step -1
                Dim nm As String = If(k = 1, nameB, nameA)
                Dim col As Color = If(k = 1, DrawUtil.ColAqua, DrawUtil.ColBlue)
                Dim tw As Single = g.MeasureString(nm, fSmall).Width
                lx -= tw
                g.DrawString(nm, fSmall, brText, lx, 4.0F)
                lx -= 14.0F
                Using br As New SolidBrush(col)
                    g.FillRectangle(br, lx, 8.0F, 10.0F, 10.0F)
                End Using
                lx -= 10.0F
            Next

            Dim topV As Double = TopValue()
            For k As Integer = 0 To 2
                Dim y As Single = py1 - (py1 - py0) * k / 2.0F
                g.DrawLine(penGrid, px0, y, px1, y)
                g.DrawString(CInt(topV * k / 2.0).ToString(), fSmall, brMuted, New RectangleF(0.0F, y - 8.0F, px0 - 6.0F, 16.0F), sfRight)
            Next

            Dim n As Integer = labels.Length
            If n = 0 Then Return

            Dim groupW As Single = (px1 - px0) / n
            Dim barW As Single = Math.Min(20.0F, groupW * 0.3F)

            For i As Integer = 0 To n - 1
                Dim cx As Single = px0 + groupW * (i + 0.5F)
                If i = hover Then
                    Using brHover As New SolidBrush(Color.FromArgb(244, 247, 248)),
                          p As GraphicsPath = DrawUtil.RoundRect(New RectangleF(cx - groupW / 2.0F + 2.0F, py0 - 6.0F, groupW - 4.0F, py1 - py0 + 6.0F), 6.0F)
                        g.FillPath(brHover, p)
                    End Using
                End If
                DrawBar(g, a(i), topV, cx - barW - 1.5F, barW, py0, py1, DrawUtil.ColBlue)
                DrawBar(g, b(i), topV, cx + 1.5F, barW, py0, py1, DrawUtil.ColAqua)
                g.DrawString(labels(i), fSmall, brMuted, New RectangleF(cx - groupW / 2.0F, py1 + 5.0F, groupW, 16.0F), sfCenter)
            Next

            If IsEmptyData() Then
                g.DrawString("Belum ada aktivitas dalam 7 hari terakhir", Theme.BaseFont, brMuted,
                             New RectangleF(px0, py0, px1 - px0, py1 - py0), New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
            End If

            If hover >= 0 AndAlso hover < n Then DrawTooltip(g, fSmall, hover, px0 + groupW * (hover + 0.5F), groupW, py0)
        End Using
    End Sub

    Private Sub DrawBar(g As Graphics, v As Double, topV As Double, x As Single, w As Single, py0 As Single, py1 As Single, col As Color)
        If v <= 0 Then Return
        Dim h As Single = CSng(v / topV * (py1 - py0))
        h = Math.Max(h, 3.0F)
        Using p As GraphicsPath = DrawUtil.TopRound(New RectangleF(x, py1 - h, w, h), 4.0F),
              br As New SolidBrush(col)
            g.FillPath(br, p)
        End Using
    End Sub

    Private Sub DrawTooltip(g As Graphics, f As Font, i As Integer, cx As Single, groupW As Single, py0 As Single)
        Dim l1 As String = labels(i)
        Dim l2 As String = nameA & ": " & a(i).ToString("0")
        Dim l3 As String = nameB & ": " & b(i).ToString("0")
        Dim w As Single = Math.Max(g.MeasureString(l2, f).Width, Math.Max(g.MeasureString(l3, f).Width, g.MeasureString(l1, f).Width)) + 20.0F
        Dim h As Single = 62.0F
        Dim x As Single = cx + groupW / 2.0F + 4.0F
        If x + w > Width - 2.0F Then x = cx - groupW / 2.0F - 4.0F - w
        If x < 2.0F Then x = 2.0F
        Dim y As Single = py0 + 2.0F
        Using p As GraphicsPath = DrawUtil.RoundRect(New RectangleF(x, y, w, h), 6.0F),
              brBox As New SolidBrush(Color.FromArgb(35, 45, 56)),
              brWhite As New SolidBrush(Color.White),
              brSoft As New SolidBrush(Color.FromArgb(190, 200, 210))
            g.FillPath(brBox, p)
            g.DrawString(l1, f, brSoft, x + 10.0F, y + 6.0F)
            g.DrawString(l2, f, brWhite, x + 10.0F, y + 24.0F)
            g.DrawString(l3, f, brWhite, x + 10.0F, y + 42.0F)
        End Using
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim idx As Integer = -1
        If labels.Length > 0 Then
            Dim px0 As Single = 30.0F
            Dim px1 As Single = Width - 4.0F
            If e.X >= px0 AndAlso e.X <= px1 Then
                idx = Math.Min(labels.Length - 1, CInt(Math.Floor((e.X - px0) / ((px1 - px0) / labels.Length))))
            End If
        End If
        If idx <> hover Then
            hover = idx
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        If hover <> -1 Then
            hover = -1
            Invalidate()
        End If
    End Sub

End Class

''' <summary>Donat tiga segmen dengan legenda di sampingnya.</summary>
Friend Class DonutChart
    Inherits Control

    Private ReadOnly names As String() = New String() {"Dikembalikan", "Dipinjam", "Terlambat"}
    Private values As Integer() = New Integer() {0, 0, 0}

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Dock = DockStyle.Fill
    End Sub

    Public Sub SetData(kembali As Integer, dipinjam As Integer, terlambat As Integer)
        values = New Integer() {kembali, dipinjam, terlambat}
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(BackColor)

        Dim cols As Color() = New Color() {DrawUtil.ColAqua, DrawUtil.ColBlue, DrawUtil.ColRed}
        Dim total As Integer = values(0) + values(1) + values(2)
        Dim dia As Single = Math.Max(60.0F, Math.Min(Height - 8.0F, 150.0F))
        Dim legendW As Single = 150.0F
        Dim contentW As Single = dia + 22.0F + legendW
        Dim x0 As Single = Math.Max(0.0F, (Width - contentW) / 2.0F)
        Dim y0 As Single = (Height - dia) / 2.0F
        Dim pw As Single = dia * 0.14F

        Dim rc As New RectangleF(x0 + pw / 2.0F, y0 + pw / 2.0F, dia - pw, dia - pw)

        Using fBig As New Font("Segoe UI", 17.0F, FontStyle.Bold),
              fSmall As New Font("Segoe UI", 8.5F),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              brSec As New SolidBrush(Theme.TextDark),
              sfCenter As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            If total = 0 Then
                Using pen As New Pen(DrawUtil.GridColor, pw)
                    g.DrawEllipse(pen, rc)
                End Using
            Else
                Dim start As Single = -90.0F
                Dim nonZero As Integer = 0
                For Each v As Integer In values
                    If v > 0 Then nonZero += 1
                Next
                Dim gap As Single = If(nonZero > 1, 2.0F, 0.0F)
                For i As Integer = 0 To 2
                    If values(i) <= 0 Then Continue For
                    Dim sweep As Single = CSng(values(i) / total * 360.0)
                    Using pen As New Pen(cols(i), pw)
                        pen.StartCap = LineCap.Flat
                        pen.EndCap = LineCap.Flat
                        g.DrawArc(pen, rc, start + gap / 2.0F, Math.Max(0.5F, sweep - gap))
                    End Using
                    start += sweep
                Next
            End If

            g.DrawString(total.ToString(), fBig, brDark, New RectangleF(x0, y0 + dia / 2.0F - 16.0F, dia, 24.0F), sfCenter)
            g.DrawString("transaksi", fSmall, brMuted, New RectangleF(x0, y0 + dia / 2.0F + 6.0F, dia, 16.0F), sfCenter)

            Dim rowStep As Single = Theme.BaseFont.GetHeight(g) + fSmall.GetHeight(g) + 12.0F
            Dim ly As Single = (Height - 3 * rowStep) / 2.0F
            Dim lx As Single = x0 + dia + 22.0F
            For i As Integer = 0 To 2
                Using br As New SolidBrush(cols(i))
                    g.FillRectangle(br, lx, ly + 5.0F, 10.0F, 10.0F)
                End Using
                Dim pct As String = If(total > 0, " (" & Math.Round(values(i) / total * 100.0).ToString("0") & "%)", "")
                g.DrawString(names(i), Theme.BaseFont, brSec, lx + 16.0F, ly)
                g.DrawString(values(i).ToString() & pct, fSmall, brMuted, lx + 16.0F, ly + Theme.BaseFont.GetHeight(g) + 1.0F)
                ly += rowStep
            Next
        End Using
    End Sub

End Class

''' <summary>Daftar batang horizontal (peringkat).</summary>
Friend Class HBarList
    Inherits Control

    Private items As New List(Of KeyValuePair(Of String, Integer))()
    Private ReadOnly emptyText As String

    Public Sub New(emptyText As String)
        Me.emptyText = emptyText
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Dock = DockStyle.Fill
    End Sub

    Public Sub SetData(data As List(Of KeyValuePair(Of String, Integer)))
        items = data
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(BackColor)

        Using brMuted As New SolidBrush(Theme.TextMuted),
              brDark As New SolidBrush(Theme.TextDark),
              brTrack As New SolidBrush(Color.FromArgb(238, 241, 243)),
              brFill As New SolidBrush(DrawUtil.ColBlue),
              sfCenter As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              sfName As New StringFormat With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap, .LineAlignment = StringAlignment.Center},
              sfRight As New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}

            If items.Count = 0 Then
                g.DrawString(emptyText, Theme.BaseFont, brMuted, New RectangleF(0.0F, 0.0F, Width, Height), sfCenter)
                Return
            End If

            Dim maxV As Integer = 1
            For Each kv As KeyValuePair(Of String, Integer) In items
                maxV = Math.Max(maxV, kv.Value)
            Next

            Dim rowH As Single = Math.Min(34.0F, CSng(Height) / Math.Max(1, items.Count))
            Dim nameW As Single = Math.Min(150.0F, Width * 0.36F)
            Dim valW As Single = 30.0F
            Dim trackX As Single = nameW + 8.0F
            Dim trackW As Single = Width - trackX - valW - 6.0F
            Dim y As Single = 0.0F
            For Each kv As KeyValuePair(Of String, Integer) In items
                g.DrawString(kv.Key, Theme.BaseFont, brDark, New RectangleF(0.0F, y, nameW, rowH), sfName)
                If trackW > 10.0F Then
                    Using pTrack As GraphicsPath = DrawUtil.RoundRect(New RectangleF(trackX, y + rowH / 2.0F - 5.0F, trackW, 10.0F), 4.0F)
                        g.FillPath(brTrack, pTrack)
                    End Using
                    Dim fw As Single = Math.Max(8.0F, trackW * kv.Value / maxV)
                    Using pFill As GraphicsPath = DrawUtil.RoundRect(New RectangleF(trackX, y + rowH / 2.0F - 5.0F, fw, 10.0F), 4.0F)
                        g.FillPath(brFill, pFill)
                    End Using
                End If
                g.DrawString(kv.Value.ToString(), Theme.BaseFont, brMuted, New RectangleF(Width - valW, y, valW, rowH), sfRight)
                y += rowH
            Next
        End Using
    End Sub

End Class

Friend Class AttnItem
    Public Property Kind As Tone = Tone.Netral
    Public Property Badge As String = ""
    Public Property Text As String = ""
End Class

''' <summary>Daftar "perlu perhatian": lencana berwarna + keterangan.</summary>
Friend Class AttentionList
    Inherits Control

    Private items As New List(Of AttnItem)()

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        Dock = DockStyle.Fill
    End Sub

    Public Sub SetData(data As List(Of AttnItem))
        items = data
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(BackColor)

        Using fBadge As New Font("Segoe UI", 8.5F, FontStyle.Bold),
              brDark As New SolidBrush(Theme.TextDark),
              brOk As New SolidBrush(DrawUtil.ToneColor(Tone.Sukses)),
              brMuted As New SolidBrush(Theme.TextMuted),
              sfName As New StringFormat With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap, .LineAlignment = StringAlignment.Center},
              fIcon As New Font("Segoe MDL2 Assets", 26.0F),
              sfMsg As New StringFormat With {.Alignment = StringAlignment.Center},
              sfCenter As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

            If items.Count = 0 Then
                g.DrawString(ChrW(&HE73E), fIcon, brOk, New RectangleF(0.0F, Height / 2.0F - 44.0F, Width, 40.0F), sfCenter)
                g.DrawString("Semua aman" & vbCrLf & "Tidak ada buku terlambat atau stok menipis.", Theme.BaseFont, brMuted,
                             New RectangleF(0.0F, Height / 2.0F - 4.0F, Width, 50.0F), sfMsg)
                Return
            End If

            Dim rowH As Single = Math.Min(32.0F, CSng(Height) / Math.Max(1, items.Count))
            Dim y As Single = 0.0F
            For Each it As AttnItem In items
                Dim bg As Color
                Dim fg As Color
                Select Case it.Kind
                    Case Tone.Bahaya
                        bg = Color.FromArgb(253, 236, 238)
                        fg = Color.FromArgb(176, 42, 55)
                    Case Tone.Peringatan
                        bg = Color.FromArgb(255, 243, 214)
                        fg = Color.FromArgb(150, 95, 0)
                    Case Else
                        bg = Color.FromArgb(238, 241, 243)
                        fg = Color.FromArgb(90, 98, 105)
                End Select

                Dim bw As Single = g.MeasureString(it.Badge, fBadge).Width + 14.0F
                Using p As GraphicsPath = DrawUtil.RoundRect(New RectangleF(0.0F, y + rowH / 2.0F - 10.0F, bw, 20.0F), 6.0F),
                      brBg As New SolidBrush(bg),
                      brFg As New SolidBrush(fg)
                    g.FillPath(brBg, p)
                    g.DrawString(it.Badge, fBadge, brFg, New RectangleF(0.0F, y + rowH / 2.0F - 10.0F, bw, 20.0F), sfCenter)
                End Using
                g.DrawString(it.Text, Theme.BaseFont, brDark, New RectangleF(bw + 10.0F, y, Width - bw - 10.0F, rowH), sfName)
                y += rowH
            Next
        End Using
    End Sub

End Class
