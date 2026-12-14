Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization

Public Enum Tone
    Netral
    Sukses
    Peringatan
    Bahaya
End Enum

''' <summary>Helper gambar &amp; easing animasi 60fps untuk kontrol dashboard modern.</summary>
Friend Module DrawUtil

    Public ReadOnly EdgeColor As Color = Color.FromArgb(230, 236, 248)
    Public ReadOnly GridColor As Color = Color.FromArgb(232, 237, 248)
    Public ReadOnly Navy As Color = Color.FromArgb(11, 42, 107)
    Public ReadOnly RoyalBlue As Color = Color.FromArgb(26, 75, 168)
    Public ReadOnly Coral As Color = Color.FromArgb(235, 77, 75)
    Public ReadOnly SoftCoral As Color = Color.FromArgb(247, 138, 136)
    Public ReadOnly SoftIce As Color = Color.FromArgb(245, 247, 253)

    Public Function EaseOut(t As Single) As Single
        Dim c As Single = Math.Max(0.0F, Math.Min(1.0F, t))
        Dim inv As Single = 1.0F - c
        Return 1.0F - (inv * inv * inv)
    End Function

    Public Function ToneColor(t As Tone) As Color
        Select Case t
            Case Tone.Sukses
                Return Color.FromArgb(16, 150, 105)
            Case Tone.Peringatan
                Return Color.FromArgb(217, 119, 6)
            Case Tone.Bahaya
                Return Coral
            Case Else
                Return Theme.TextMuted
        End Select
    End Function

    Public Function ToneBg(t As Tone) As Color
        Select Case t
            Case Tone.Sukses
                Return Color.FromArgb(232, 250, 243)
            Case Tone.Peringatan
                Return Color.FromArgb(254, 246, 229)
            Case Tone.Bahaya
                Return Color.FromArgb(254, 236, 236)
            Case Else
                Return SoftIce
        End Select
    End Function

    Public Sub Setup(g As Graphics)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
    End Sub

    Public Function RoundRect(r As RectangleF, radius As Single) As GraphicsPath
        Dim rad As Single = Math.Min(radius, Math.Min(r.Width / 2.0F, r.Height / 2.0F))
        Dim d As Single = rad * 2.0F
        Dim p As New GraphicsPath()
        If rad < 0.5F Then
            p.AddRectangle(r)
            Return p
        End If
        p.AddArc(r.X, r.Y, d, d, 180.0F, 90.0F)
        p.AddArc(r.Right - d, r.Y, d, d, 270.0F, 90.0F)
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0.0F, 90.0F)
        p.AddArc(r.X, r.Bottom - d, d, d, 90.0F, 90.0F)
        p.CloseFigure()
        Return p
    End Function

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

    Public Sub PaintCardBackground(g As Graphics, w As Integer, h As Integer, parentBack As Color, fill As Color, edge As Color, Optional yOffset As Single = 0.0F)
        g.Clear(parentBack)
        Using s1 As GraphicsPath = RoundRect(New RectangleF(3.0F, 6.0F + yOffset, w - 6.0F, h - 8.0F), 18.0F),
              br1 As New SolidBrush(Color.FromArgb(10, 11, 42, 107))
            g.FillPath(br1, s1)
        End Using
        Using s2 As GraphicsPath = RoundRect(New RectangleF(2.0F, 4.0F + yOffset, w - 4.0F, h - 6.0F), 18.0F),
              br2 As New SolidBrush(Color.FromArgb(14, 11, 42, 107))
            g.FillPath(br2, s2)
        End Using
        Using path As GraphicsPath = RoundRect(New RectangleF(1.0F, 1.0F + yOffset, w - 3.0F, h - 5.0F), 18.0F)
            Using br As New SolidBrush(fill)
                g.FillPath(br, path)
            End Using
            Using pen As New Pen(edge, 1.0F)
                g.DrawPath(pen, path)
            End Using
        End Using
    End Sub

End Module

''' <summary>
''' Kartu KPI gaya Dribbble: kotak ikon Royal Navy/Coral di kiri, angka count-up animasi,
''' pill status di kanan atas (proporsional di 1080p!), serta watermark halus &amp; hover lift.
''' </summary>
Friend Class StatCard
    Inherits Control

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private ReadOnly title As String
    Private ReadOnly glyph As String
    Private targetVal As Integer = 0
    Private caption As String = ""
    Private captionTone As Tone = Tone.Netral
    Private alert As Boolean = False
    Private isHover As Boolean = False
    Private animProg As Single = 1.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Sub New(title As String, glyph As String)
        Me.title = title
        Me.glyph = glyph
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        Cursor = Cursors.Hand
        AddHandler animTimer.Tick,
            Sub(s, e)
                animProg += 0.045F
                If animProg >= 1.0F Then
                    animProg = 1.0F
                    animTimer.Stop()
                End If
                Invalidate()
            End Sub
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

    Public Sub SetData(v As Integer, cap As String, t As Tone, Optional isAlert As Boolean = False)
        targetVal = v
        caption = cap
        captionTone = t
        alert = isAlert
        animProg = 0.0F
        animTimer.Start()
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        Dim pb As Color = If(Parent IsNot Nothing, Parent.BackColor, Theme.PageBack)
        Dim accent As Color = If(alert, DrawUtil.Coral, DrawUtil.Navy)
        Dim edge As Color = If(isHover, accent, DrawUtil.EdgeColor)
        Dim lift As Single = If(isHover, -2.0F, 0.0F)

        DrawUtil.PaintCardBackground(g, Width, Height, pb, Color.White, edge, lift)

        ' Watermark ikon sangat halus di kanan bawah agar layar lebar (1080p) terasa terisi & elegan
        If Width > 260 Then
            Using fWm As New Font("Segoe MDL2 Assets", 38.0F),
                  brWm As New SolidBrush(Color.FromArgb(11, accent))
                g.DrawString(glyph, fWm, brWm, Width - 62.0F, Height - 58.0F + lift)
            End Using
        End If

        ' Kotak ikon besar membulat di kiri
        Dim boxSize As Single = 54.0F
        Dim bx As Single = 18.0F
        Dim by As Single = (Height - boxSize) / 2.0F - 2.0F + lift
        Dim iconRect As New RectangleF(bx, by, boxSize, boxSize)

        Using glowPath As GraphicsPath = DrawUtil.RoundRect(New RectangleF(bx + 2.0F, by + 5.0F, boxSize - 4.0F, boxSize - 2.0F), 14.0F),
              glowBr As New SolidBrush(Color.FromArgb(48, accent))
            g.FillPath(glowBr, glowPath)
        End Using
        Using iconPath As GraphicsPath = DrawUtil.RoundRect(iconRect, 14.0F),
              grad As New LinearGradientBrush(iconRect, ControlPaint.Light(accent, 0.14F), accent, 135.0F)
            g.FillPath(grad, iconPath)
        End Using

        Dim eased As Single = DrawUtil.EaseOut(animProg)
        Dim displayNum As Integer = CInt(Math.Round(targetVal * eased))
        Dim tx As Single = bx + boxSize + 16.0F
        Dim wideMode As Boolean = (Width >= 310)
        Dim tw As Single = Math.Max(40.0F, Width - tx - 14.0F)

        Using fIcon As New Font("Segoe MDL2 Assets", 19.0F),
              fVal As Font = Theme.UiFont(21.0F, FontStyle.Bold),
              fTitle As Font = Theme.SemiBold(9.0F),
              fCap As Font = Theme.SemiBold(7.5F),
              brWhite As New SolidBrush(Color.White),
              brVal As New SolidBrush(If(alert, DrawUtil.Coral, Theme.TextDark)),
              brTitle As New SolidBrush(Theme.TextMuted),
              brCap As New SolidBrush(DrawUtil.ToneColor(captionTone)),
              brCapBg As New SolidBrush(DrawUtil.ToneBg(captionTone)),
              sfCenter As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              sfTrim As New StringFormat With {.Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}

            g.DrawString(glyph, fIcon, brWhite, iconRect, sfCenter)

            If wideMode Then
                ' Mode layar lebar (1080p): Angka & judul di tengah-kiri, pill caption rapi di kanan atas!
                Dim textTop As Single = (Height - 4.0F - 52.0F) / 2.0F + lift
                g.DrawString(displayNum.ToString("N0", Idn), fVal, brVal, New RectangleF(tx, textTop, tw * 0.55F, 34.0F), sfTrim)
                g.DrawString(title, fTitle, brTitle, New RectangleF(tx, textTop + 33.0F, tw * 0.72F, 19.0F), sfTrim)

                If caption <> "" Then
                    Dim capSz As SizeF = g.MeasureString(caption, fCap)
                    Dim pw As Single = Math.Min(tw * 0.58F, capSz.Width + 16.0F)
                    Dim ph As Single = 22.0F
                    Dim px As Single = Width - pw - 16.0F
                    Dim py As Single = 14.0F + lift
                    Dim pr As New RectangleF(px, py, pw, ph)
                    Using pp As GraphicsPath = DrawUtil.RoundRect(pr, 9.0F)
                        g.FillPath(brCapBg, pp)
                    End Using
                    g.DrawString(caption, fCap, brCap, pr, sfCenter)
                End If
            Else
                ' Mode standar (1366/720p): 3 baris rapi terpusat
                Dim textTop As Single = (Height - 4.0F - 66.0F) / 2.0F + lift
                g.DrawString(displayNum.ToString("N0", Idn), fVal, brVal, New RectangleF(tx, textTop, tw, 32.0F), sfTrim)
                g.DrawString(title, fTitle, brTitle, New RectangleF(tx, textTop + 31.0F, tw, 18.0F), sfTrim)
                g.DrawString(caption, fCap, brCap, New RectangleF(tx, textTop + 49.0F, tw, 17.0F), sfTrim)
            End If
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            animTimer.Stop()
            animTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

''' <summary>Panel kartu putih bersudut membulat besar dengan judul &amp; subjudul opsional.</summary>
Friend Class CardPanel
    Inherits Panel

    Private ReadOnly title As String
    Private ReadOnly subtitle As String

    Public Sub New(title As String, Optional subtitle As String = "")
        Me.title = title
        Me.subtitle = subtitle
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        Padding = New Padding(20, 48, 20, 18)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        Dim pb As Color = If(Parent IsNot Nothing, Parent.BackColor, Theme.PageBack)
        DrawUtil.PaintCardBackground(g, Width, Height, pb, Color.White, DrawUtil.EdgeColor)
        Using br As New SolidBrush(Theme.TextDark),
              fTitle As Font = Theme.UiFont(10.75F, FontStyle.Bold)
            g.DrawString(title, fTitle, br, 20.0F, 15.0F)
        End Using
        If subtitle <> "" Then
            Using brSub As New SolidBrush(Theme.TextMuted),
                  fSub As Font = Theme.UiFont(8.0F),
                  sfR As New StringFormat With {.Alignment = StringAlignment.Far}
                g.DrawString(subtitle, fSub, brSub, New RectangleF(20.0F, 18.0F, Width - 40.0F, 22.0F), sfR)
            End Using
        End If
    End Sub

End Class

''' <summary>
''' Widget "Status Hari Ini": 3 mini-tile berikon dengan angka count-up + banner alert aksen Coral Red.
''' </summary>
Friend Class TodayStatusControl
    Inherits Control

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private m1Val As Integer = 0
    Private m2Val As Integer = 0
    Private m3Val As Integer = 0
    Private bannerLeft As String = "Perlu Perhatian"
    Private bannerRightTitle As String = "Semua Aman"
    Private bannerRightSub As String = "Tidak ada keterlambatan"
    Private bannerAlert As Boolean = False
    Private hoverBanner As Boolean = False
    Private bannerRect As RectangleF = RectangleF.Empty
    Private animProg As Single = 1.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Event BannerClicked As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        BackColor = Color.White
        AddHandler animTimer.Tick,
            Sub(s, e)
                animProg += 0.045F
                If animProg >= 1.0F Then
                    animProg = 1.0F
                    animTimer.Stop()
                End If
                Invalidate()
            End Sub
    End Sub

    Public Sub SetData(aktif As Integer, tempo7 As Integer, stokHabis As Integer,
                       bLeft As String, bTitle As String, bSub As String, isAlert As Boolean)
        m1Val = aktif
        m2Val = tempo7
        m3Val = stokHabis
        bannerLeft = bLeft
        bannerRightTitle = bTitle
        bannerRightSub = bSub
        bannerAlert = isAlert
        animProg = 0.0F
        animTimer.Start()
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim inside As Boolean = bannerRect.Contains(e.Location)
        If inside <> hoverBanner Then
            hoverBanner = inside
            Cursor = If(inside, Cursors.Hand, Cursors.Default)
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If hoverBanner Then
            hoverBanner = False
            Cursor = Cursors.Default
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        If bannerRect.Contains(e.Location) Then
            RaiseEvent BannerClicked(Me, EventArgs.Empty)
        End If
        MyBase.OnMouseClick(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(Color.White)

        Dim eased As Single = DrawUtil.EaseOut(animProg)
        Dim gap As Single = 14.0F
        Dim tileW As Single = (Width - gap * 2.0F) / 3.0F
        Dim tileH As Single = Math.Max(82.0F, Height * 0.54F)
        Dim labels() As String = {"Buku Dipinjam", "Tempo 7 Hari", "Stok Habis"}
        Dim glyphs() As String = {ChrW(&HE736), ChrW(&HE823), ChrW(&HE7BA)}
        Dim accents() As Color = {DrawUtil.Navy, Theme.Amber, DrawUtil.Coral}
        Dim vals() As Integer = {m1Val, m2Val, m3Val}

        Using fIcon As New Font("Segoe MDL2 Assets", 12.0F),
              fNum As Font = Theme.UiFont(19.0F, FontStyle.Bold),
              fLbl As Font = Theme.SemiBold(8.25F),
              brTile As New SolidBrush(DrawUtil.SoftIce),
              brLbl As New SolidBrush(Theme.TextMuted),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            Dim tileMidY As Single = 4.0F + tileH / 2.0F
            For i As Integer = 0 To 2
                Dim rx As Single = i * (tileW + gap)
                Dim r As New RectangleF(rx, 4.0F, tileW, tileH)
                Using tp As GraphicsPath = DrawUtil.RoundRect(r, 14.0F)
                    g.FillPath(brTile, tp)
                End Using

                ' Badge ikon lingkaran lembut di atas angka
                Dim dotSz As Single = 28.0F
                Dim dotRect As New RectangleF(rx + (tileW - dotSz) / 2.0F, tileMidY - 46.0F, dotSz, dotSz)
                Dim acc As Color = accents(i)
                Using brDotBg As New SolidBrush(Color.FromArgb(26, acc)),
                      brAcc As New SolidBrush(acc)
                    g.FillEllipse(brDotBg, dotRect)
                    g.DrawString(glyphs(i), fIcon, brAcc, dotRect, sfC)
                    Dim n As Integer = CInt(Math.Round(vals(i) * eased))
                    Dim numBrush As Brush = If(i = 2 AndAlso vals(i) > 0, brAcc, New SolidBrush(DrawUtil.Navy))
                    g.DrawString(n.ToString("N0", Idn), fNum, numBrush, New RectangleF(rx, tileMidY - 12.0F, tileW, 30.0F), sfC)
                    If Not Object.ReferenceEquals(numBrush, brAcc) Then numBrush.Dispose()
                End Using
                g.DrawString(labels(i), fLbl, brLbl, New RectangleF(rx, tileMidY + 20.0F, tileW, 18.0F), sfC)
            Next
        End Using

        ' Banner bawah dengan aksen Coral Red di kiri + chevron klik di kanan
        Dim by As Single = tileH + 16.0F
        Dim bh As Single = Math.Max(60.0F, Height - by - 4.0F)
        bannerRect = New RectangleF(0.0F, by, Width - 1.0F, bh)
        Dim barColor As Color = If(bannerAlert, DrawUtil.Coral, DrawUtil.Navy)

        Using bp As GraphicsPath = DrawUtil.RoundRect(bannerRect, 14.0F),
              bg As New SolidBrush(If(hoverBanner, Color.FromArgb(236, 241, 255), DrawUtil.SoftIce)),
              penB As New Pen(If(hoverBanner, Color.FromArgb(140, barColor), Color.Transparent), 1.0F)
            g.FillPath(bg, bp)
            If hoverBanner Then g.DrawPath(penB, bp)
        End Using
        Using stripe As GraphicsPath = DrawUtil.RoundRect(New RectangleF(0.0F, by, 7.0F, bh), 4.0F),
              sBr As New SolidBrush(barColor)
            g.FillPath(sBr, stripe)
        End Using

        Dim bMidY As Single = by + bh / 2.0F
        Using fLeft As Font = Theme.SemiBold(9.75F),
              fRight As Font = Theme.UiFont(12.0F, FontStyle.Bold),
              fSub As Font = Theme.UiFont(8.25F),
              fChev As New Font("Segoe MDL2 Assets", 10.0F),
              brDark As New SolidBrush(Theme.TextDark),
              brAcc As New SolidBrush(barColor),
              brMuted As New SolidBrush(Theme.TextMuted),
              sfMidL As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
              sfR As New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap},
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString(bannerLeft, fLeft, brDark, New RectangleF(22.0F, by, Width * 0.36F, bh), sfMidL)
            g.DrawString(bannerRightTitle, fRight, brAcc, New RectangleF(Width * 0.36F, bMidY - 21.0F, Width * 0.56F, 24.0F), sfR)
            g.DrawString(bannerRightSub, fSub, brMuted, New RectangleF(Width * 0.36F, bMidY + 4.0F, Width * 0.56F, 18.0F), sfR)
            g.DrawString(ChrW(&HE76C), fChev, brMuted, New RectangleF(Width - 30.0F, by, 24.0F, bh), sfC)
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            animTimer.Stop()
            animTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

''' <summary>Grafik batang 2 seri beranimasi (Royal Navy &amp; Coral Red) dengan gradient, angka di atas batang, &amp; tooltip.</summary>
Friend Class BarChart
    Inherits Control

    Private ReadOnly legendA As String
    Private ReadOnly legendB As String
    Private labels As String() = Array.Empty(Of String)()
    Private serA As Double() = Array.Empty(Of Double)()
    Private serB As Double() = Array.Empty(Of Double)()
    Private hoverIdx As Integer = -1
    Private animProg As Single = 1.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Sub New(nameA As String, nameB As String)
        legendA = nameA
        legendB = nameB
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        BackColor = Color.White
        AddHandler animTimer.Tick,
            Sub(s, e)
                animProg += 0.04F
                If animProg >= 1.0F Then
                    animProg = 1.0F
                    animTimer.Stop()
                End If
                Invalidate()
            End Sub
    End Sub

    Public Sub SetData(xLabels As String(), a As Double(), b As Double())
        labels = xLabels
        serA = a
        serB = b
        animProg = 0.0F
        animTimer.Start()
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        If labels.Length > 0 Then
            Dim leftPad As Single = 32.0F
            Dim plotW As Single = Math.Max(1.0F, Width - leftPad - 8.0F)
            Dim groupW As Single = plotW / labels.Length
            Dim idx As Integer = CInt(Math.Floor((e.X - leftPad) / groupW))
            If idx < 0 OrElse idx >= labels.Length Then idx = -1
            If idx <> hoverIdx Then
                hoverIdx = idx
                Invalidate()
            End If
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If hoverIdx <> -1 Then
            hoverIdx = -1
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(Color.White)

        ' Legend
        Using fLeg As Font = Theme.SemiBold(8.0F),
              brA As New SolidBrush(DrawUtil.Navy),
              brB As New SolidBrush(DrawUtil.Coral),
              brTxt As New SolidBrush(Theme.TextMuted)
            Dim x As Single = 2.0F
            Using p1 As GraphicsPath = DrawUtil.RoundRect(New RectangleF(x, 3.0F, 12.0F, 12.0F), 3.0F)
                g.FillPath(brA, p1)
            End Using
            g.DrawString(legendA, fLeg, brTxt, x + 17.0F, 1.0F)
            x += 110.0F
            Using p2 As GraphicsPath = DrawUtil.RoundRect(New RectangleF(x, 3.0F, 12.0F, 12.0F), 3.0F)
                g.FillPath(brB, p2)
            End Using
            g.DrawString(legendB, fLeg, brTxt, x + 17.0F, 1.0F)
        End Using

        If labels.Length = 0 Then Return

        Dim leftPad As Single = 32.0F
        Dim topPad As Single = 30.0F
        Dim bottomPad As Single = 26.0F
        Dim plotW As Single = Width - leftPad - 8.0F
        Dim plotH As Single = Height - topPad - bottomPad
        If plotW <= 20 OrElse plotH <= 20 Then Return

        Dim maxV As Double = 1.0
        For Each v As Double In serA
            If v > maxV Then maxV = v
        Next
        For Each v As Double In serB
            If v > maxV Then maxV = v
        Next
        Dim yMax As Integer = Math.Max(4, CInt(Math.Ceiling(maxV / 4.0) * 4))

        Using penGrid As New Pen(DrawUtil.GridColor, 1.0F) With {.DashStyle = DashStyle.Dash},
              penBase As New Pen(DrawUtil.GridColor, 1.0F),
              brLbl As New SolidBrush(Theme.TextMuted),
              fAxis As Font = Theme.UiFont(7.5F),
              sfR As New StringFormat With {.Alignment = StringAlignment.Far}
            For stepIdx As Integer = 0 To 4
                Dim val As Integer = CInt(yMax * stepIdx / 4.0)
                Dim y As Single = topPad + plotH - (plotH * stepIdx / 4.0F)
                g.DrawLine(If(stepIdx = 0, penBase, penGrid), leftPad, y, leftPad + plotW, y)
                g.DrawString(val.ToString(), fAxis, brLbl, New RectangleF(0.0F, y - 7.0F, leftPad - 6.0F, 14.0F), sfR)
            Next
        End Using

        Dim eased As Single = DrawUtil.EaseOut(animProg)
        Dim groupW As Single = plotW / labels.Length
        Dim barW As Single = Math.Min(28.0F, Math.Max(11.0F, groupW * 0.28F))
        Dim gap As Single = Math.Min(8.0F, Math.Max(4.0F, groupW * 0.06F))

        Using brHi As New SolidBrush(Color.FromArgb(242, 246, 255)),
              brLbl As New SolidBrush(Theme.TextMuted),
              brNavyTxt As New SolidBrush(DrawUtil.Navy),
              brCoralTxt As New SolidBrush(DrawUtil.Coral),
              fAxis As Font = Theme.SemiBold(8.0F),
              fVal As Font = Theme.SemiBold(7.25F),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center}
            For i As Integer = 0 To labels.Length - 1
                Dim gx As Single = leftPad + i * groupW
                If i = hoverIdx Then
                    Using hp As GraphicsPath = DrawUtil.RoundRect(New RectangleF(gx + 4.0F, topPad - 6.0F, groupW - 8.0F, plotH + 8.0F), 10.0F)
                        g.FillPath(brHi, hp)
                    End Using
                End If
                Dim cx As Single = gx + groupW / 2.0F
                Dim ha As Single = CSng((serA(i) / yMax) * plotH * eased)
                Dim hb As Single = CSng((serB(i) / yMax) * plotH * eased)

                If ha > 1.0F Then
                    Dim ra As New RectangleF(cx - barW - gap / 2.0F, topPad + plotH - ha, barW, ha)
                    Using p As GraphicsPath = DrawUtil.TopRound(ra, 7.0F),
                          brA As New LinearGradientBrush(ra, DrawUtil.RoyalBlue, DrawUtil.Navy, 90.0F)
                        g.FillPath(brA, p)
                    End Using
                    If animProg > 0.85F AndAlso serA(i) > 0 Then
                        g.DrawString(CInt(serA(i)).ToString(), fVal, brNavyTxt, New RectangleF(ra.X - 4.0F, ra.Y - 15.0F, ra.Width + 8.0F, 14.0F), sfC)
                    End If
                End If
                If hb > 1.0F Then
                    Dim rb As New RectangleF(cx + gap / 2.0F, topPad + plotH - hb, barW, hb)
                    Using p As GraphicsPath = DrawUtil.TopRound(rb, 7.0F),
                          brB As New LinearGradientBrush(rb, DrawUtil.SoftCoral, DrawUtil.Coral, 90.0F)
                        g.FillPath(brB, p)
                    End Using
                    If animProg > 0.85F AndAlso serB(i) > 0 Then
                        g.DrawString(CInt(serB(i)).ToString(), fVal, brCoralTxt, New RectangleF(rb.X - 4.0F, rb.Y - 15.0F, rb.Width + 8.0F, 14.0F), sfC)
                    End If
                End If
                g.DrawString(labels(i), fAxis, brLbl, New RectangleF(gx, topPad + plotH + 6.0F, groupW, 18.0F), sfC)
            Next
        End Using

        ' Tooltip hover
        If hoverIdx >= 0 AndAlso hoverIdx < labels.Length Then
            Dim tipText As String = $"{labels(hoverIdx)}: {CInt(serA(hoverIdx))} pinjam • {CInt(serB(hoverIdx))} kembali"
            Using fTip As Font = Theme.SemiBold(7.8F),
                  brBg As New SolidBrush(DrawUtil.Navy),
                  brW As New SolidBrush(Color.White)
                Dim sz As SizeF = g.MeasureString(tipText, fTip)
                Dim tx As Single = Math.Min(Width - sz.Width - 18.0F, Math.Max(leftPad, leftPad + hoverIdx * groupW))
                Dim rTip As New RectangleF(tx, 0.0F, sz.Width + 14.0F, 22.0F)
                Using tp As GraphicsPath = DrawUtil.RoundRect(rTip, 7.0F)
                    g.FillPath(brBg, tp)
                End Using
                g.DrawString(tipText, fTip, brW, tx + 7.0F, 3.0F)
            End Using
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            animTimer.Stop()
            animTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

''' <summary>Donut chart beranimasi dengan legenda berbentuk kartu-pil modern di sisi kiri.</summary>
Friend Class DonutChart
    Inherits Control

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private vKembali As Integer
    Private vPinjam As Integer
    Private vTelat As Integer
    Private animProg As Single = 1.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        BackColor = Color.White
        AddHandler animTimer.Tick,
            Sub(s, e)
                animProg += 0.038F
                If animProg >= 1.0F Then
                    animProg = 1.0F
                    animTimer.Stop()
                End If
                Invalidate()
            End Sub
    End Sub

    Public Sub SetData(kembali As Integer, dipinjam As Integer, terlambat As Integer)
        vKembali = kembali
        vPinjam = dipinjam
        vTelat = terlambat
        animProg = 0.0F
        animTimer.Start()
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(Color.White)

        Dim total As Integer = vKembali + vPinjam + vTelat
        Dim eased As Single = DrawUtil.EaseOut(animProg)
        Dim legW As Single = Math.Min(250.0F, Math.Max(170.0F, Width * 0.44F))
        Dim availW As Single = Width - legW - 14.0F
        Dim size As Single = Math.Min(availW, Height - 14.0F)
        If size < 60.0F Then Return

        Dim dx As Single = legW + (availW - size) / 2.0F
        Dim dy As Single = (Height - size) / 2.0F
        Dim thick As Single = Math.Max(18.0F, size * 0.21F)
        Dim ring As New RectangleF(dx + thick / 2.0F, dy + thick / 2.0F, size - thick, size - thick)

        Using pTrack As New Pen(DrawUtil.SoftIce, thick)
            g.DrawArc(pTrack, ring, 0.0F, 360.0F)
        End Using

        If total > 0 Then
            Dim vals() As Integer = {vKembali, vPinjam, vTelat}
            Dim cols() As Color = {DrawUtil.Navy, DrawUtil.SoftCoral, DrawUtil.Coral}
            Dim nonZero As Integer = vals.Where(Function(x) x > 0).Count()
            Dim gapDeg As Single = If(nonZero > 1, 2.2F, 0.0F)
            Dim angle As Single = -90.0F
            For i As Integer = 0 To 2
                If vals(i) <= 0 Then Continue For
                Dim sweep As Single = CSng(vals(i) / total * 360.0 * eased)
                Dim drawSweep As Single = Math.Max(0.5F, sweep - gapDeg)
                Using pen As New Pen(cols(i), thick)
                    g.DrawArc(pen, ring, angle + gapDeg / 2.0F, drawSweep)
                End Using
                angle += sweep
            Next
        End If

        ' Angka total tepat di pusat donut
        Dim donutCenterY As Single = dy + size / 2.0F
        Using fNum As Font = Theme.UiFont(21.0F, FontStyle.Bold),
              fSub As Font = Theme.UiFont(8.5F),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            Dim dispTot As Integer = CInt(Math.Round(total * eased))
            g.DrawString(dispTot.ToString("N0", Idn), fNum, brDark, New RectangleF(dx, donutCenterY - 25.0F, size, 32.0F), sf)
            g.DrawString("transaksi", fSub, brMuted, New RectangleF(dx, donutCenterY + 8.0F, size, 18.0F), sf)
        End Using

        ' Legenda pil lembut di sisi kiri (rapi & seimbang di 1080p!)
        Dim items As (String, Integer, Color)() = {
            ("Dikembalikan", vKembali, DrawUtil.Navy),
            ("Sedang dipinjam", vPinjam, DrawUtil.SoftCoral),
            ("Terlambat", vTelat, DrawUtil.Coral)
        }
        Dim rowH As Single = 48.0F
        Dim rowGap As Single = 10.0F
        Dim totalLegH As Single = items.Length * rowH + (items.Length - 1) * rowGap
        Dim ly As Single = (Height - totalLegH) / 2.0F

        Using fLbl As Font = Theme.SemiBold(8.5F),
              fSub As Font = Theme.UiFont(7.75F),
              fPct As Font = Theme.UiFont(9.5F, FontStyle.Bold),
              brRow As New SolidBrush(DrawUtil.SoftIce),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              sfR As New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            For Each it In items
                Dim rr As New RectangleF(0.0F, ly, legW - 6.0F, rowH)
                Using rp As GraphicsPath = DrawUtil.RoundRect(rr, 12.0F)
                    g.FillPath(brRow, rp)
                End Using
                Using bp As GraphicsPath = DrawUtil.RoundRect(New RectangleF(12.0F, ly + 17.0F, 12.0F, 12.0F), 4.0F),
                      brDot As New SolidBrush(it.Item3)
                    g.FillPath(brDot, bp)
                End Using
                Dim pct As Integer = If(total > 0, CInt(Math.Round(it.Item2 * 100.0 / total)), 0)
                g.DrawString(it.Item1, fLbl, brDark, 32.0F, ly + 7.0F)
                g.DrawString($"{it.Item2} buku", fSub, brMuted, 32.0F, ly + 25.0F)
                g.DrawString($"{pct}%", fPct, brDark, New RectangleF(legW - 66.0F, ly, 50.0F, rowH), sfR)
                ly += rowH + rowGap
            Next
        End Using
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            animTimer.Stop()
            animTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class

Friend Class TopBookItem
    Public Property Judul As String = ""
    Public Property Pengarang As String = ""
    Public Property Jumlah As Integer = 0
End Class

''' <summary>
''' Widget "Top 3 Buku Terpopuler": 3 kartu vertikal berwarna (Coral Red, Royal Navy, Soft Coral)
''' dengan progress bar popularitas, animasi slide-up bertahap, dan hover lift.
''' </summary>
Friend Class TopBooksControl
    Inherits Control

    Private items As New List(Of TopBookItem)()
    Private hoverIdx As Integer = -1
    Private animProg As Single = 1.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.UserPaint Or ControlStyles.ResizeRedraw, True)
        Dock = DockStyle.Fill
        BackColor = Color.White
        AddHandler animTimer.Tick,
            Sub(s, e)
                animProg += 0.045F
                If animProg >= 1.0F Then
                    animProg = 1.0F
                    animTimer.Stop()
                End If
                Invalidate()
            End Sub
    End Sub

    Public Sub SetData(list As List(Of TopBookItem))
        items = list
        animProg = 0.0F
        animTimer.Start()
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim gap As Single = 14.0F
        Dim w As Single = (Width - gap * 2.0F) / 3.0F
        Dim idx As Integer = CInt(Math.Floor(e.X / (w + gap)))
        If idx < 0 OrElse idx >= Math.Min(3, items.Count) Then idx = -1
        If idx <> hoverIdx Then
            hoverIdx = idx
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If hoverIdx <> -1 Then
            hoverIdx = -1
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(Color.White)

        If items.Count = 0 Then
            Using br As New SolidBrush(Theme.TextMuted),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString("Belum ada peminjaman bulan ini", Theme.BaseFont, br, ClientRectangle, sf)
            End Using
            Return
        End If

        Dim cardColors() As Color = {DrawUtil.Coral, DrawUtil.Navy, DrawUtil.SoftCoral}
        Dim gap As Single = 14.0F
        Dim count As Integer = Math.Min(3, items.Count)
        Dim cardW As Single = (Width - gap * 2.0F) / 3.0F
        Dim cardH As Single = Math.Max(140.0F, Height - 10.0F)
        Dim maxJml As Integer = Math.Max(1, items(0).Jumlah)

        For i As Integer = 0 To count - 1
            Dim item As TopBookItem = items(i)
            Dim delay As Single = i * 0.14F
            Dim localT As Single = DrawUtil.EaseOut((animProg - delay) / Math.Max(0.2F, 1.0F - delay))
            Dim slideY As Single = (1.0F - localT) * 22.0F
            Dim liftY As Single = If(i = hoverIdx, -3.0F, 0.0F)
            Dim cx As Single = i * (cardW + gap)
            Dim cy As Single = 6.0F + slideY + liftY
            Dim rect As New RectangleF(cx, cy, cardW, cardH - 6.0F)

            Using shP As GraphicsPath = DrawUtil.RoundRect(New RectangleF(cx + 2.0F, cy + 5.0F, cardW - 4.0F, cardH - 6.0F), 16.0F),
                  shBr As New SolidBrush(Color.FromArgb(36, cardColors(i)))
                g.FillPath(shBr, shP)
            End Using
            Using cp As GraphicsPath = DrawUtil.RoundRect(rect, 16.0F),
                  bg As New LinearGradientBrush(rect, ControlPaint.Light(cardColors(i), 0.08F), cardColors(i), 135.0F)
                g.FillPath(bg, cp)
            End Using

            ' Ornamen lingkaran lembut + watermark ikon buku
            Using brOrb As New SolidBrush(Color.FromArgb(20, 255, 255, 255)),
                  fWm As New Font("Segoe MDL2 Assets", 28.0F),
                  brWm As New SolidBrush(Color.FromArgb(36, 255, 255, 255))
                g.FillEllipse(brOrb, cx + cardW - 56.0F, cy - 22.0F, 82.0F, 82.0F)
                g.DrawString(ChrW(&HE82D), fWm, brWm, cx + cardW - 44.0F, cy + 10.0F)
            End Using

            Dim usableH As Single = rect.Height - 66.0F
            Dim contentTop As Single = cy + Math.Max(14.0F, (usableH - 122.0F) / 2.0F)

            ' Badge lingkaran peringkat
            Dim avSize As Single = 44.0F
            Dim avRect As New RectangleF(cx + (cardW - avSize) / 2.0F, contentTop, avSize, avSize)
            Using brAv As New SolidBrush(Color.FromArgb(55, 255, 255, 255)),
                  fRk As Font = Theme.UiFont(11.5F, FontStyle.Bold),
                  brW As New SolidBrush(Color.White),
                  sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.FillEllipse(brAv, avRect)
                g.DrawString("#" & (i + 1), fRk, brW, avRect, sfC)
            End Using

            ' Judul + Pengarang + Progress Bar Popularitas + Pill Badge
            Using fTitle As Font = Theme.SemiBold(9.75F),
                  fAuth As Font = Theme.UiFont(8.25F),
                  fPill As Font = Theme.SemiBold(8.25F),
                  brW As New SolidBrush(Color.White),
                  brSoft As New SolidBrush(Color.FromArgb(225, 255, 255, 255)),
                  brTrack As New SolidBrush(Color.FromArgb(48, 255, 255, 255)),
                  sfTitle As New StringFormat With {.Alignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter},
                  sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString(item.Judul, fTitle, brW, New RectangleF(cx + 12.0F, contentTop + 52.0F, cardW - 24.0F, 42.0F), sfTitle)
                g.DrawString(item.Pengarang, fAuth, brSoft, New RectangleF(cx + 12.0F, contentTop + 96.0F, cardW - 24.0F, 20.0F), sfTitle)

                ' Progress bar popularitas relatif
                Dim barY As Single = cy + rect.Height - 54.0F
                Dim barW As Single = cardW - 32.0F
                Dim ratio As Single = CSng(item.Jumlah) / CSng(maxJml) * localT
                Using trk As GraphicsPath = DrawUtil.RoundRect(New RectangleF(cx + 16.0F, barY, barW, 5.0F), 2.5F)
                    g.FillPath(brTrack, trk)
                End Using
                If barW * ratio > 4.0F Then
                    Using fillP As GraphicsPath = DrawUtil.RoundRect(New RectangleF(cx + 16.0F, barY, barW * ratio, 5.0F), 2.5F)
                        g.FillPath(brW, fillP)
                    End Using
                End If

                Dim pillRect As New RectangleF(cx + 14.0F, cy + rect.Height - 40.0F, cardW - 28.0F, 28.0F)
                Using pp As GraphicsPath = DrawUtil.RoundRect(pillRect, 10.0F),
                      brPill As New SolidBrush(Color.FromArgb(58, 255, 255, 255))
                    g.FillPath(brPill, pp)
                End Using
                g.DrawString($"{item.Jumlah}x dipinjam", fPill, brW, pillRect, sfC)
            End Using
        Next
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            animTimer.Stop()
            animTimer.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

End Class
