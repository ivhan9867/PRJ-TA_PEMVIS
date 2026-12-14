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
''' Widget "Status Hari Ini" berornamen modern:
''' - 3 micro-card bertinta lembut dengan border halus, ornamen lingkaran sudut, watermark, dan hover interaktif (bisa diklik!)
''' - Banner bawah bergaya executive alert dengan gradient halus, ornamen lengkung, ikon badge, info detail, dan pill CTA.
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
    Private hoverTile As Integer = -1
    Private hoverBanner As Boolean = False
    Private tileRects(2) As RectangleF
    Private bannerRect As RectangleF = RectangleF.Empty
    Private animProg As Single = 1.0F
    Private ReadOnly animTimer As New System.Windows.Forms.Timer With {.Interval = 16}

    Public Event BannerClicked As EventHandler
    Public Event TileClicked(index As Integer)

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
        Dim newTile As Integer = -1
        For i As Integer = 0 To 2
            If tileRects(i).Contains(e.Location) Then
                newTile = i
                Exit For
            End If
        Next
        Dim insideBanner As Boolean = bannerRect.Contains(e.Location)
        If newTile <> hoverTile OrElse insideBanner <> hoverBanner Then
            hoverTile = newTile
            hoverBanner = insideBanner
            Cursor = If(newTile >= 0 OrElse insideBanner, Cursors.Hand, Cursors.Default)
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If hoverTile <> -1 OrElse hoverBanner Then
            hoverTile = -1
            hoverBanner = False
            Cursor = Cursors.Default
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
        For i As Integer = 0 To 2
            If tileRects(i).Contains(e.Location) Then
                RaiseEvent TileClicked(i)
                Return
            End If
        Next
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
        Dim tileH As Single = Math.Max(92.0F, Height * 0.56F)
        Dim labels() As String = {"Buku Dipinjam", "Tempo 7 Hari", "Stok Habis"}
        Dim subs() As String = {"Sedang aktif", "Jadwal kembali", If(m3Val > 0, "Perlu restok", "Semua aman")}
        Dim glyphs() As String = {ChrW(&HE736), ChrW(&HE823), ChrW(&HE7BA)}
        Dim accents() As Color = {DrawUtil.Navy, Theme.Amber, DrawUtil.Coral}
        Dim bgTop() As Color = {Color.FromArgb(242, 246, 255), Color.FromArgb(255, 250, 239), Color.FromArgb(255, 244, 244)}
        Dim bgBot() As Color = {Color.FromArgb(248, 250, 255), Color.FromArgb(255, 253, 248), Color.FromArgb(255, 250, 250)}
        Dim vals() As Integer = {m1Val, m2Val, m3Val}

        Using fIcon As New Font("Segoe MDL2 Assets", 13.0F),
              fWm As New Font("Segoe MDL2 Assets", 34.0F),
              fNum As Font = Theme.UiFont(21.0F, FontStyle.Bold),
              fLbl As Font = Theme.SemiBold(8.5F),
              fSub As Font = Theme.UiFont(7.25F),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center},
              sfL As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}

            For i As Integer = 0 To 2
                Dim lift As Single = If(i = hoverTile, -2.0F, 0.0F)
                Dim rx As Single = i * (tileW + gap)
                Dim r As New RectangleF(rx, 4.0F + lift, tileW, tileH - 4.0F)
                tileRects(i) = r
                Dim acc As Color = accents(i)

                ' Subtle shadow + soft tinted gradient card + border
                Using shP As GraphicsPath = DrawUtil.RoundRect(New RectangleF(rx + 1.0F, r.Y + 3.0F, tileW - 2.0F, r.Height), 15.0F),
                      shBr As New SolidBrush(Color.FromArgb(If(i = hoverTile, 24, 10), acc))
                    g.FillPath(shBr, shP)
                End Using

                Using tp As GraphicsPath = DrawUtil.RoundRect(r, 15.0F),
                      bg As New LinearGradientBrush(r, bgTop(i), bgBot(i), 135.0F),
                      penB As New Pen(If(i = hoverTile, acc, Color.FromArgb(45, acc)), If(i = hoverTile, 1.3F, 1.0F))
                    g.FillPath(bg, tp)

                    ' Clip ornamen dekoratif ke dalam sudut kartu
                    Dim st As GraphicsState = g.Save()
                    g.SetClip(tp)
                    ' Top colored accent bar (3px)
                    Using brTop As New SolidBrush(acc)
                        g.FillRectangle(brTop, r.X, r.Y, r.Width, 3.5F)
                    End Using
                    ' Decorative corner concentric circles + subtle watermark glyph
                    Using brOrb As New SolidBrush(Color.FromArgb(16, acc)),
                          penRing As New Pen(Color.FromArgb(20, acc), 1.0F),
                          brWm As New SolidBrush(Color.FromArgb(13, acc))
                        g.FillEllipse(brOrb, r.Right - 48.0F, r.Y - 22.0F, 72.0F, 72.0F)
                        g.DrawEllipse(penRing, r.Right - 60.0F, r.Y - 34.0F, 96.0F, 96.0F)
                        g.DrawString(glyphs(i), fWm, brWm, r.Right - 46.0F, r.Bottom - 44.0F)
                    End Using
                    g.Restore(st)
                    g.DrawPath(penB, tp)
                End Using

                ' Konten tile: ikon badge solid lembut di kiri-atas + angka besar & label rapi
                Dim contentMid As Single = r.Y + r.Height / 2.0F
                Dim icSz As Single = 32.0F
                Dim icRect As New RectangleF(r.X + 14.0F, r.Y + 14.0F, icSz, icSz)
                Using icP As GraphicsPath = DrawUtil.RoundRect(icRect, 9.0F),
                      brIcBg As New SolidBrush(acc),
                      brW As New SolidBrush(Color.White),
                      brAcc As New SolidBrush(acc)
                    g.FillPath(brIcBg, icP)
                    g.DrawString(glyphs(i), fIcon, brW, icRect, sfC)

                    Dim n As Integer = CInt(Math.Round(vals(i) * eased))
                    Dim numY As Single = Math.Max(icRect.Bottom + 4.0F, contentMid - 6.0F)
                    g.DrawString(n.ToString("N0", Idn), fNum, If(i = 2 AndAlso vals(i) > 0, brAcc, brDark), New RectangleF(r.X + 14.0F, numY - 8.0F, tileW - 28.0F, 32.0F), sfL)
                    g.DrawString(labels(i), fLbl, brDark, New RectangleF(r.X + 14.0F, numY + 23.0F, tileW - 28.0F, 18.0F), sfL)
                    If r.Height >= 112.0F Then
                        g.DrawString(subs(i), fSub, brMuted, New RectangleF(r.X + 14.0F, numY + 40.0F, tileW - 28.0F, 15.0F), sfL)
                    End If
                End Using
            Next
        End Using

        ' ---- Banner Bawah: Executive Alert Strip berornamen ----
        Dim by As Single = tileH + 14.0F
        Dim bh As Single = Math.Max(66.0F, Height - by - 4.0F)
        bannerRect = New RectangleF(0.0F, by, Width - 1.0F, bh)
        Dim barColor As Color = If(bannerAlert, DrawUtil.Coral, DrawUtil.Navy)
        Dim bBgL As Color = If(bannerAlert, Color.FromArgb(255, 241, 241), Color.FromArgb(241, 245, 255))
        Dim bBgR As Color = If(bannerAlert, Color.FromArgb(255, 248, 248), Color.FromArgb(248, 250, 255))

        Using bp As GraphicsPath = DrawUtil.RoundRect(bannerRect, 15.0F),
              bg As New LinearGradientBrush(bannerRect, bBgL, bBgR, 0.0F),
              penB As New Pen(If(hoverBanner, barColor, Color.FromArgb(65, barColor)), If(hoverBanner, 1.4F, 1.0F))
            g.FillPath(bg, bp)

            ' Ornamen lengkung & gelombang halus di latar banner (tidak lagi polos/flat!)
            Dim st As GraphicsState = g.Save()
            g.SetClip(bp)
            Using brStrip As New SolidBrush(barColor),
                  brOrb1 As New SolidBrush(Color.FromArgb(16, barColor)),
                  penArc As New Pen(Color.FromArgb(22, barColor), 1.2F)
                g.FillRectangle(brStrip, 0.0F, by, 6.0F, bh)
                g.FillEllipse(brOrb1, Width * 0.38F, by - 36.0F, 110.0F, 110.0F)
                g.DrawEllipse(penArc, Width * 0.34F, by - 50.0F, 140.0F, 140.0F)
                g.FillEllipse(brOrb1, Width * 0.56F, by + 18.0F, 76.0F, 76.0F)
            End Using
            g.Restore(st)
            g.DrawPath(penB, bp)
        End Using

        Dim bMidY As Single = by + bh / 2.0F
        ' Ikon badge solid di kiri banner
        Dim bIcSz As Single = 40.0F
        Dim bIcRect As New RectangleF(18.0F, bMidY - bIcSz / 2.0F, bIcSz, bIcSz)
        Using icP As GraphicsPath = DrawUtil.RoundRect(bIcRect, 11.0F),
              brIc As New SolidBrush(barColor),
              brW As New SolidBrush(Color.White),
              fIc As New Font("Segoe MDL2 Assets", 15.0F),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillPath(brIc, icP)
            g.DrawString(If(bannerAlert, ChrW(&HEA8F), ChrW(&HE73E)), fIc, brW, bIcRect, sfC)
        End Using

        ' Tombol pill CTA di kanan banner
        Dim ctaW As Single = 108.0F
        Dim ctaH As Single = 32.0F
        Dim ctaRect As New RectangleF(Width - ctaW - 14.0F, bMidY - ctaH / 2.0F, ctaW, ctaH)
        Using ctaP As GraphicsPath = DrawUtil.RoundRect(ctaRect, 10.0F),
              brCta As New SolidBrush(If(hoverBanner, ControlPaint.Dark(barColor, 0.1F), barColor)),
              brW As New SolidBrush(Color.White),
              fCta As Font = Theme.SemiBold(8.0F),
              sfC As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.FillPath(brCta, ctaP)
            g.DrawString("Lihat Detail  ›", fCta, brW, ctaRect, sfC)
        End Using

        ' Teks judul & detail di tengah-kiri banner
        Dim txtX As Single = bIcRect.Right + 14.0F
        Dim txtW As Single = Math.Max(100.0F, ctaRect.Left - txtX - 12.0F)
        Using fTitle As Font = Theme.UiFont(10.5F, FontStyle.Bold),
              fSub As Font = Theme.UiFont(8.25F),
              brAcc As New SolidBrush(barColor),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              sfL As New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
            g.DrawString(bannerLeft & "  •  " & bannerRightTitle, fTitle, If(bannerAlert, brAcc, brDark), New RectangleF(txtX, bMidY - 21.0F, txtW, 22.0F), sfL)
            g.DrawString(bannerRightSub, fSub, brMuted, New RectangleF(txtX, bMidY + 3.0F, txtW, 18.0F), sfL)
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

''' <summary>
''' Donut chart beranimasi yang menyatu mulus (tanpa celah patah!), bayangan kedalaman halus,
''' piringan tengah elevasi, persentase selalu 100%, serta hover interaktif pada legenda maupun irisan!
''' </summary>
Friend Class DonutChart
    Inherits Control

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private vKembali As Integer
    Private vPinjam As Integer
    Private vTelat As Integer
    Private hoverIdx As Integer = -1
    Private legRects(2) As RectangleF
    Private donutCenter As PointF = PointF.Empty
    Private donutOuterR As Single = 0.0F
    Private donutInnerR As Single = 0.0F
    Private segStart(2) As Single
    Private segSweep(2) As Single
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

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        Dim found As Integer = -1
        ' Cek hover pada 3 kartu legenda
        For i As Integer = 0 To 2
            If legRects(i).Contains(e.Location) Then
                found = i
                Exit For
            End If
        Next
        ' Cek hover langsung di atas irisan cincin donut
        If found = -1 AndAlso donutOuterR > 0.0F Then
            Dim dx As Single = e.X - donutCenter.X
            Dim dy As Single = e.Y - donutCenter.Y
            Dim dist As Single = CSng(Math.Sqrt(dx * dx + dy * dy))
            If dist >= donutInnerR AndAlso dist <= donutOuterR + 6.0F Then
                Dim deg As Single = CSng(Math.Atan2(dy, dx) * 180.0 / Math.PI)
                ' Konversi agar mulai dari -90 derajat (jam 12) searah jarum jam [0..360)
                Dim rel As Single = deg + 90.0F
                If rel < 0.0F Then rel += 360.0F
                For i As Integer = 0 To 2
                    If segSweep(i) > 0.0F Then
                        Dim s0 As Single = segStart(i) + 90.0F
                        If rel >= s0 AndAlso rel <= s0 + segSweep(i) Then
                            found = i
                            Exit For
                        End If
                    End If
                Next
            End If
        End If
        If found <> hoverIdx Then
            hoverIdx = found
            Cursor = If(found >= 0, Cursors.Hand, Cursors.Default)
            Invalidate()
        End If
        MyBase.OnMouseMove(e)
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        If hoverIdx <> -1 Then
            hoverIdx = -1
            Cursor = Cursors.Default
            Invalidate()
        End If
        MyBase.OnMouseLeave(e)
    End Sub

    Private Shared Function CalcPercents(vals() As Integer) As Integer()
        Dim total As Integer = vals(0) + vals(1) + vals(2)
        Dim res(2) As Integer
        If total <= 0 Then Return res
        Dim raw(2) As Double
        Dim sum As Integer = 0
        For i As Integer = 0 To 2
            raw(i) = vals(i) * 100.0 / total
            res(i) = CInt(Math.Floor(raw(i)))
            sum += res(i)
        Next
        ' Bagikan sisa pembulatan ke komponen dengan pecahan terbesar agar selalu pas 100%
        While sum < 100
            Dim best As Integer = 0
            Dim bestFrac As Double = -1.0
            For i As Integer = 0 To 2
                Dim frac As Double = raw(i) - res(i)
                If frac > bestFrac Then
                    bestFrac = frac
                    best = i
                End If
            Next
            res(best) += 1
            raw(best) = res(best)
            sum += 1
        End While
        Return res
    End Function

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)
        g.Clear(Color.White)

        Dim vals() As Integer = {vKembali, vPinjam, vTelat}
        Dim cols() As Color = {DrawUtil.Navy, DrawUtil.SoftCoral, DrawUtil.Coral}
        Dim names() As String = {"Dikembalikan", "Sedang dipinjam", "Terlambat"}
        Dim pcts() As Integer = CalcPercents(vals)
        Dim total As Integer = vKembali + vPinjam + vTelat
        Dim eased As Single = DrawUtil.EaseOut(animProg)

        ' Hitung proporsi grup [Legenda + Gap + Donut] agar terpusat menyatu di 720p maupun 1080p!
        Dim size As Single = Math.Min(224.0F, Math.Min(Height - 24.0F, Width * 0.44F))
        If size < 80.0F Then Return

        Dim legW As Single = Math.Min(260.0F, Math.Max(185.0F, Width * 0.43F))
        Dim midGap As Single = Math.Min(42.0F, Math.Max(18.0F, (Width - legW - size) * 0.35F))
        Dim groupW As Single = legW + midGap + size
        Dim startX As Single = Math.Max(4.0F, (Width - groupW) / 2.0F)

        Dim dx As Single = startX + legW + midGap
        Dim dy As Single = (Height - size) / 2.0F
        donutOuterR = size / 2.0F
        donutInnerR = donutOuterR * 0.57F
        donutCenter = New PointF(dx + donutOuterR, dy + donutOuterR)

        ' 1. Ambient outer shadow & soft ring halo di belakang donut
        Using brShadow As New SolidBrush(Color.FromArgb(14, 11, 42, 107)),
              brHalo As New SolidBrush(DrawUtil.SoftIce)
            g.FillEllipse(brShadow, dx + 2.0F, dy + 5.0F, size, size)
            g.FillEllipse(brHalo, dx - 5.0F, dy - 5.0F, size + 10.0F, size + 10.0F)
        End Using

        ' 2. Gambar irisan PIE penuh yang menyatu 100% tanpa celah patah!
        Dim pieRect As New RectangleF(dx, dy, size, size)
        Array.Clear(segStart, 0, 3)
        Array.Clear(segSweep, 0, 3)

        If total > 0 Then
            Dim angle As Single = -90.0F
            For i As Integer = 0 To 2
                If vals(i) <= 0 Then Continue For
                Dim sweep As Single = CSng(vals(i) / total * 360.0 * eased)
                segStart(i) = angle
                segSweep(i) = sweep
                Dim expand As Single = If(i = hoverIdx, 5.0F, 0.0F)
                Dim rDraw As New RectangleF(dx - expand, dy - expand, size + expand * 2.0F, size + expand * 2.0F)
                ' Tambah overlap mikro 0.6 derajat agar tidak ada garis seam anti-alias di antara irisan
                Dim drawSweep As Single = Math.Min(360.0F, sweep + If(eased >= 0.99F, 0.6F, 0.0F))
                Dim cFill As Color = If(hoverIdx >= 0 AndAlso hoverIdx <> i, Color.FromArgb(185, cols(i)), cols(i))
                Using brSeg As New SolidBrush(cFill)
                    g.FillPie(brSeg, rDraw.X, rDraw.Y, rDraw.Width, rDraw.Height, angle, drawSweep)
                End Using
                angle += sweep
            Next
        Else
            Using brEmpty As New SolidBrush(Color.FromArgb(228, 234, 246))
                g.FillEllipse(brEmpty, pieRect)
            End Using
        End If

        ' 3. Piringan tengah putih elevasi (memotong pie menjadi donut mulus & memberi efek kedalaman!)
        Dim innerDiam As Single = donutInnerR * 2.0F
        Dim ix As Single = donutCenter.X - donutInnerR
        Dim iy As Single = donutCenter.Y - donutInnerR
        Using brInnerSh As New SolidBrush(Color.FromArgb(20, 11, 42, 107)),
              brWhite As New SolidBrush(Color.White),
              penInner As New Pen(Color.FromArgb(238, 242, 250), 2.0F)
            g.FillEllipse(brInnerSh, ix, iy + 2.0F, innerDiam, innerDiam)
            g.FillEllipse(brWhite, ix, iy, innerDiam, innerDiam)
            g.DrawEllipse(penInner, ix + 1.0F, iy + 1.0F, innerDiam - 2.0F, innerDiam - 2.0F)
        End Using

        ' 4. Teks pusat donut (dinamis mengikuti hover!)
        Dim centerVal As Integer = If(hoverIdx >= 0, vals(hoverIdx), CInt(Math.Round(total * eased)))
        Dim centerSub As String = If(hoverIdx >= 0, $"{names(hoverIdx)} ({pcts(hoverIdx)}%)", "total transaksi")
        Dim centerCol As Color = If(hoverIdx >= 0, cols(hoverIdx), Theme.TextDark)

        Using fNum As Font = Theme.UiFont(21.0F, FontStyle.Bold),
              fSub As Font = Theme.SemiBold(7.75F),
              brNum As New SolidBrush(centerCol),
              brMuted As New SolidBrush(Theme.TextMuted),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
            g.DrawString(centerVal.ToString("N0", Idn), fNum, brNum, New RectangleF(ix + 4.0F, donutCenter.Y - 24.0F, innerDiam - 8.0F, 32.0F), sf)
            g.DrawString(centerSub, fSub, brMuted, New RectangleF(ix + 8.0F, donutCenter.Y + 8.0F, innerDiam - 16.0F, 18.0F), sf)
        End Using

        ' 5. Legenda 3 kartu-pil interaktif di sisi kiri (menyatu rapi dengan donut!)
        Dim rowH As Single = 52.0F
        Dim rowGap As Single = 10.0F
        Dim totalLegH As Single = 3 * rowH + 2 * rowGap
        Dim ly As Single = (Height - totalLegH) / 2.0F

        Using fLbl As Font = Theme.SemiBold(8.75F),
              fSub As Font = Theme.UiFont(7.75F),
              fPct As Font = Theme.UiFont(10.0F, FontStyle.Bold),
              brDark As New SolidBrush(Theme.TextDark),
              brMuted As New SolidBrush(Theme.TextMuted),
              sfR As New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
            For i As Integer = 0 To 2
                Dim rr As New RectangleF(startX, ly, legW, rowH)
                legRects(i) = rr
                Dim isH As Boolean = (i = hoverIdx)
                Using rp As GraphicsPath = DrawUtil.RoundRect(rr, 13.0F),
                      brRow As New SolidBrush(If(isH, Color.FromArgb(236, 242, 255), DrawUtil.SoftIce)),
                      penRow As New Pen(If(isH, cols(i), Color.FromArgb(234, 239, 249)), If(isH, 1.3F, 1.0F))
                    g.FillPath(brRow, rp)
                    g.DrawPath(penRow, rp)
                End Using

                ' Dot warna + aksen mini progress strip di bawah teks
                Using bp As GraphicsPath = DrawUtil.RoundRect(New RectangleF(startX + 14.0F, ly + 19.0F, 13.0F, 13.0F), 4.0F),
                      brDot As New SolidBrush(cols(i))
                    g.FillPath(brDot, bp)
                    g.DrawString(names(i), fLbl, brDark, startX + 35.0F, ly + 8.0F)
                    g.DrawString($"{vals(i)} buku", fSub, brMuted, startX + 35.0F, ly + 26.0F)
                    g.DrawString($"{pcts(i)}%", fPct, If(isH, brDot, brDark), New RectangleF(startX + legW - 64.0F, ly, 50.0F, rowH), sfR)
                End Using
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
