Imports System.Drawing.Drawing2D
Imports System.Drawing.Printing
Imports System.Drawing.Text
Imports System.Globalization

Public Enum ColAlign
    Kiri
    Tengah
    Kanan
End Enum

Public Class ReportColumn
    Public ReadOnly Header As String
    Public ReadOnly Source As String
    Public ReadOnly Weight As Single
    Public ReadOnly Align As ColAlign
    Public Property IsImage As Boolean = False
    Public Property NumFormat As String = ""

    Public Sub New(header As String, source As String, weight As Single, Optional align As ColAlign = ColAlign.Kiri)
        Me.Header = header
        Me.Source = source
        Me.Weight = weight
        Me.Align = align
    End Sub
End Class

''' <summary>
''' Mesin laporan tercetak: kop surat, tabel dengan header berulang di tiap halaman,
''' ringkasan, tanda tangan, dan nomor halaman. Ditampilkan lewat PrintPreviewDialog
''' (bisa langsung dicetak atau disimpan sebagai PDF lewat "Microsoft Print to PDF").
''' </summary>
Public Class ReportDoc
    Public Property Title As String = ""
    Public Property Subtitle As New List(Of String)()
    Public Property Landscape As Boolean = False
    Public Property Columns As New List(Of ReportColumn)()
    Public Property Rows As New List(Of Object())()
    Public Property Summary As New List(Of String)()
    Public Property ImageRowHeight As Integer = 0
    ''' <summary>"A5" untuk kertas kecil (bukti transaksi); kosong = A4.</summary>
    Public Property PaperName As String = ""
    ''' <summary>Jabatan / nama penanda tangan kanan. Kosong = pakai LaporanInfo.</summary>
    Public Property SignerRole As String = ""
    Public Property SignerName As String = ""
    ''' <summary>Penanda tangan kiri (opsional), contoh: Peminjam.</summary>
    Public Property LeftSignRole As String = ""
    Public Property LeftSignName As String = ""

    Private Shared ReadOnly Idn As New CultureInfo("id-ID")
    Private ReadOnly teal As Color = Color.FromArgb(0, 153, 153)

    Private rowIndex As Integer = 0
    Private pageNo As Integer = 0
    Private endBlockOnly As Boolean = False
    Private logo As Image
    Private compact As Boolean = False

    Private fInstansi As Font
    Private fUniv As Font
    Private fTitle As Font
    Private fSub As Font
    Private fHead As Font
    Private fBody As Font
    Private fBold As Font
    Private fSign As Font
    Private fFoot As Font
    Private brDark As Brush
    Private brMuted As Brush
    Private brHead As Brush
    Private brZebra As Brush
    Private brWhite As Brush
    Private penGrid As Pen
    Private sfLeft As StringFormat
    Private sfCenter As StringFormat
    Private sfRight As StringFormat

    Public Sub ShowPreview(owner As IWin32Window)
        InitResources()
        Try
            Using pd As New PrintDocument()
                pd.DocumentName = Title
                If PaperName = "A5" Then
                    pd.DefaultPageSettings.PaperSize = New PaperSize("A5", 583, 827)
                    pd.DefaultPageSettings.Landscape = Landscape
                    pd.DefaultPageSettings.Margins = New Margins(45, 45, 40, 55)
                Else
                    pd.DefaultPageSettings.Landscape = Landscape
                    pd.DefaultPageSettings.Margins = New Margins(60, 60, 50, 60)
                End If
                AddHandler pd.BeginPrint,
                    Sub(s, e)
                        rowIndex = 0
                        pageNo = 0
                        endBlockOnly = False
                    End Sub
                AddHandler pd.PrintPage, AddressOf OnPrintPage

                Using dlg As New PrintPreviewDialog()
                    dlg.Document = pd
                    dlg.Text = "Pratinjau - " & Title
                    dlg.WindowState = FormWindowState.Maximized
                    dlg.ShowIcon = False
                    dlg.UseAntiAlias = True
                    dlg.ShowDialog(owner)
                End Using
            End Using
        Finally
            FreeResources()
        End Try
    End Sub

    Private Sub InitResources()
        logo = Theme.LoadLogoInstansi()
        compact = (PaperName = "A5")
        fInstansi = Theme.UiFont(If(compact, 9.5F, 11.5F), FontStyle.Bold)
        fUniv = Theme.UiFont(If(compact, 12.0F, 15.0F), FontStyle.Bold)
        fTitle = Theme.UiFont(If(compact, 12.0F, 14.0F), FontStyle.Bold)
        fSub = Theme.UiFont(8.5F)
        fHead = Theme.SemiBold(8.5F)
        fBody = Theme.UiFont(8.5F)
        fBold = Theme.SemiBold(9.0F)
        fSign = Theme.UiFont(9.5F, FontStyle.Bold Or FontStyle.Underline)
        fFoot = Theme.UiFont(7.5F)
        brDark = New SolidBrush(Theme.TextDark)
        brMuted = New SolidBrush(Theme.TextMuted)
        brHead = New SolidBrush(Theme.SidebarBack)
        brZebra = New SolidBrush(Color.FromArgb(245, 247, 253))
        brWhite = New SolidBrush(Color.White)
        penGrid = New Pen(Color.FromArgb(215, 222, 225), 1.0F)
        sfLeft = New StringFormat With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center}
        sfCenter = New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        sfRight = New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center}
    End Sub

    Private Sub FreeResources()
        For Each f As Font In New Font() {fInstansi, fUniv, fTitle, fSub, fHead, fBody, fBold, fSign, fFoot}
            If f IsNot Nothing Then f.Dispose()
        Next
        For Each b As Brush In New Brush() {brDark, brMuted, brHead, brZebra, brWhite}
            If b IsNot Nothing Then b.Dispose()
        Next
        If penGrid IsNot Nothing Then penGrid.Dispose()
        If sfLeft IsNot Nothing Then sfLeft.Dispose()
        If sfCenter IsNot Nothing Then sfCenter.Dispose()
        If sfRight IsNot Nothing Then sfRight.Dispose()
        If logo IsNot Nothing Then logo.Dispose()
    End Sub

    Private Sub OnPrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
        pageNo += 1

        Dim m As Rectangle = e.MarginBounds
        Dim y As Single = m.Top

        If pageNo = 1 Then
            y = DrawKop(g, m, y)
        Else
            y = DrawMiniHeader(g, m, y)
        End If

        ' halaman terakhir yang hanya berisi ringkasan + tanda tangan
        If endBlockOnly Then
            DrawEndBlock(g, m, y + 6)
            DrawFooter(g, m)
            endBlockOnly = False
            e.HasMorePages = False
            Return
        End If

        Dim widths As Single() = ColumnWidths(m.Width)
        y = DrawHeaderRow(g, m, y, widths)

        If Rows.Count = 0 Then
            g.DrawString("Tidak ada data untuk ditampilkan.", fBody, brMuted, m.Left + 6, y + 8)
            y += 34
        End If

        Do While rowIndex < Rows.Count
            Dim h As Single = RowHeight(g, Rows(rowIndex), widths)
            If y + h > m.Bottom - 6 Then Exit Do
            DrawRow(g, m, y, h, widths, Rows(rowIndex), (rowIndex Mod 2) = 1)
            y += h
            rowIndex += 1
        Loop

        If rowIndex < Rows.Count Then
            DrawFooter(g, m)
            e.HasMorePages = True
            Return
        End If

        g.DrawLine(penGrid, m.Left, y, m.Right, y)

        If y + 16 + EndBlockHeight() > m.Bottom - 6 Then
            endBlockOnly = True
            DrawFooter(g, m)
            e.HasMorePages = True
            Return
        End If

        DrawEndBlock(g, m, y + 16)
        DrawFooter(g, m)
        e.HasMorePages = False
    End Sub

    ' ---------------- bagian-bagian halaman ----------------

    Private Function DrawKop(g As Graphics, m As Rectangle, y As Single) As Single
        Dim lh As Single = If(compact, 52.0F, 66.0F)
        Dim k As Single = lh / 66.0F
        If logo IsNot Nothing Then
            Dim ratio As Single = Math.Min(lh / logo.Width, lh / logo.Height)
            Dim lw As Single = logo.Width * ratio
            Dim lhh As Single = logo.Height * ratio
            g.DrawImage(logo, m.Left + (lh - lw) / 2.0F, y + (lh - lhh) / 2.0F, lw, lhh)
        End If

        ' teks kop di tengah halaman (seimbang kiri-kanan dengan area logo)
        Dim tx As Single = m.Left + lh + 10.0F
        Dim tw As Single = m.Width - (lh + 10.0F) * 2.0F
        g.DrawString(LaporanInfo.Unit.ToUpper(Idn), fInstansi, brDark, New RectangleF(tx, y + 1.0F * k, tw, 22.0F * k), sfCenter)
        g.DrawString(LaporanInfo.Universitas.ToUpper(Idn), fUniv, brHead, New RectangleF(tx, y + 22.0F * k, tw, 26.0F * k), sfCenter)
        g.DrawString(LaporanInfo.Alamat, fSub, brMuted, New RectangleF(tx, y + 49.0F * k, tw, 16.0F * k), sfCenter)

        y += lh + 8.0F
        Using p As New Pen(Theme.SidebarBack, 3.0F)
            g.DrawLine(p, m.Left, y, m.Right, y)
        End Using
        Using p2 As New Pen(Theme.Coral, 1.2F)
            g.DrawLine(p2, m.Left, y + 4.5F, m.Right, y + 4.5F)
        End Using
        y += 18.0F

        ' Banner judul laporan modern
        Dim titleBand As New RectangleF(m.Left, y, m.Width, 34.0F)
        Using brBand As New SolidBrush(Color.FromArgb(244, 246, 251))
            g.FillRectangle(brBand, titleBand)
        End Using
        g.DrawString(Title, fTitle, brHead, titleBand, sfCenter)
        y += 40.0F
        For Each s As String In Subtitle
            g.DrawString(s, fSub, brMuted, New RectangleF(m.Left, y, m.Width, 16.0F), sfCenter)
            y += 16.0F
        Next
        Return y + 10.0F
    End Function

    Private Function DrawMiniHeader(g As Graphics, m As Rectangle, y As Single) As Single
        g.DrawString(Title & " (lanjutan)", fBold, brHead, New RectangleF(m.Left, y, m.Width, 20.0F), sfLeft)
        y += 22.0F
        Using p As New Pen(Theme.SidebarBack, 1.5F)
            g.DrawLine(p, m.Left, y, m.Right, y)
        End Using
        Return y + 10.0F
    End Function

    Private Function ColumnWidths(total As Single) As Single()
        Dim sum As Single = 0.0F
        For Each c As ReportColumn In Columns
            sum += c.Weight
        Next
        Dim w(Columns.Count - 1) As Single
        For i As Integer = 0 To Columns.Count - 1
            w(i) = total * Columns(i).Weight / sum
        Next
        Return w
    End Function

    Private Function Fmt(a As ColAlign) As StringFormat
        Select Case a
            Case ColAlign.Tengah
                Return sfCenter
            Case ColAlign.Kanan
                Return sfRight
            Case Else
                Return sfLeft
        End Select
    End Function

    Private Function DrawHeaderRow(g As Graphics, m As Rectangle, y As Single, widths As Single()) As Single
        Dim h As Single = 28.0F
        g.FillRectangle(brHead, CSng(m.Left), y, CSng(m.Width), h)
        Dim x As Single = m.Left
        For i As Integer = 0 To Columns.Count - 1
            Dim sf As StringFormat = If(Columns(i).IsImage, sfCenter, Fmt(Columns(i).Align))
            g.DrawString(Columns(i).Header, fHead, brWhite, New RectangleF(x + 4.0F, y, widths(i) - 8.0F, h), sf)
            x += widths(i)
        Next
        Return y + h
    End Function

    Private Function CellText(o As Object) As String
        If o Is Nothing Then Return ""
        Return o.ToString()
    End Function

    Private Function RowHeight(g As Graphics, row As Object(), widths As Single()) As Single
        Dim h As Single = 24.0F
        If ImageRowHeight > 0 Then h = Math.Max(h, CSng(ImageRowHeight) + 8.0F)
        For i As Integer = 0 To Columns.Count - 1
            If Columns(i).IsImage Then Continue For
            Dim sz As SizeF = g.MeasureString(CellText(row(i)), fBody, CInt(widths(i) - 10.0F))
            h = Math.Max(h, sz.Height + 10.0F)
        Next
        Return h
    End Function

    Private Sub DrawRow(g As Graphics, m As Rectangle, y As Single, h As Single,
                        widths As Single(), row As Object(), zebra As Boolean)
        If zebra Then g.FillRectangle(brZebra, CSng(m.Left), y, CSng(m.Width), h)
        Dim x As Single = m.Left
        For i As Integer = 0 To Columns.Count - 1
            Dim cell As New RectangleF(x + 4.0F, y + 2.0F, widths(i) - 8.0F, h - 4.0F)
            If Columns(i).IsImage Then
                Dim img As Image = TryCast(row(i), Image)
                If img IsNot Nothing Then
                    Dim ratio As Single = Math.Min(cell.Width / img.Width, cell.Height / img.Height)
                    Dim iw As Single = img.Width * ratio
                    Dim ih As Single = img.Height * ratio
                    g.DrawImage(img, cell.X + (cell.Width - iw) / 2.0F, cell.Y + (cell.Height - ih) / 2.0F, iw, ih)
                End If
            Else
                g.DrawString(CellText(row(i)), fBody, brDark, cell, Fmt(Columns(i).Align))
            End If
            x += widths(i)
        Next
        g.DrawLine(penGrid, m.Left, y + h, m.Right, y + h)
    End Sub

    Private Function EndBlockHeight() As Single
        Return If(Summary.Count > 0, Summary.Count * 19.0F + 26.0F, 0.0F) + 150.0F
    End Function

    Private Sub DrawEndBlock(g As Graphics, m As Rectangle, y As Single)
        If Summary.Count > 0 Then
            Dim boxH As Single = Summary.Count * 19.0F + 16.0F
            Using brBox As New SolidBrush(Color.FromArgb(244, 246, 251)),
                  penBox As New Pen(Color.FromArgb(224, 231, 246), 1.0F)
                g.FillRectangle(brBox, CSng(m.Left), y, CSng(m.Width), boxH)
                g.DrawRectangle(penBox, CSng(m.Left), y, CSng(m.Width), boxH)
                g.FillRectangle(brHead, CSng(m.Left), y, 4.0F, boxH)
            End Using
            Dim sy As Single = y + 8.0F
            For Each s As String In Summary
                g.DrawString(s, fBold, brDark, CSng(m.Left) + 14.0F, sy)
                sy += 19.0F
            Next
            y += boxH + 18.0F
        Else
            y += 14.0F
        End If

        Dim bw As Single = If(compact, 190.0F, 230.0F)
        Dim role As String = If(SignerRole <> "", SignerRole, LaporanInfo.Jabatan)
        Dim nama As String = If(SignerName <> "", SignerName, LaporanInfo.Penandatangan)
        Dim sx As Single = m.Right - bw
        g.DrawString(LaporanInfo.Kota & ", " & Date.Now.ToString("d MMMM yyyy", Idn), fBody, brDark,
                     New RectangleF(sx, y, bw, 16.0F), sfCenter)
        y += 17.0F
        g.DrawString(role, fBody, brDark, New RectangleF(sx, y, bw, 16.0F), sfCenter)
        If LeftSignRole <> "" Then
            g.DrawString(LeftSignRole, fBody, brDark, New RectangleF(m.Left, y, bw, 16.0F), sfCenter)
            g.DrawString(LeftSignName, fSign, brDark, New RectangleF(m.Left, y + 76.0F, bw, 18.0F), sfCenter)
        End If
        y += 76.0F
        g.DrawString(nama, fSign, brDark, New RectangleF(sx, y, bw, 18.0F), sfCenter)
    End Sub

    Private Sub DrawFooter(g As Graphics, m As Rectangle)
        Dim y As Single = m.Bottom + 8.0F
        g.DrawLine(penGrid, m.Left, y - 2.0F, m.Right, y - 2.0F)
        g.DrawString("Dicetak " & Date.Now.ToString("dd MMMM yyyy HH:mm", Idn) & " oleh " & Session.NamaUser,
                     fFoot, brMuted, New RectangleF(m.Left, y, m.Width, 14.0F), sfLeft)
        g.DrawString("Halaman " & pageNo, fFoot, brMuted, New RectangleF(m.Left, y, m.Width, 14.0F), sfRight)
    End Sub

End Class
