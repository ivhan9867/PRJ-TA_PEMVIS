Imports System.Drawing.Drawing2D
Imports System.Drawing.Printing
Imports System.Drawing.Text
Imports System.Globalization

''' <summary>Cetak kartu anggota (ukuran kartu ID 85,6 x 54 mm) lewat pratinjau cetak.</summary>
Public Module KartuAnggota

    Private Const CardW As Single = 337.0F   ' 1/100 inci
    Private Const CardH As Single = 213.0F

    Public Sub Preview(owner As IWin32Window, idAnggota As String)
        Dim dt As DataTable
        Try
            dt = Db.GetTable("SELECT * FROM anggota WHERE ID_Anggota = @id", Db.P("@id", idAnggota))
        Catch ex As Exception
            Theme.Fail("Gagal memuat data anggota." & vbCrLf & ex.Message)
            Return
        End Try
        If dt.Rows.Count = 0 Then
            Theme.Warn("Data anggota tidak ditemukan")
            Return
        End If

        Dim r As DataRow = dt.Rows(0)
        Dim nilai As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("ID Anggota", r("ID_Anggota").ToString()),
            New KeyValuePair(Of String, String)("Nama", r("Nama_Anggota").ToString()),
            New KeyValuePair(Of String, String)("Email", r("Email").ToString()),
            New KeyValuePair(Of String, String)("Telepon", r("Telepon").ToString()),
            New KeyValuePair(Of String, String)("Jenis Kelamin", r("Jenis_Kelamin").ToString()),
            New KeyValuePair(Of String, String)("Bergabung", CDate(r("Tanggal_Bergabung")).ToString("dd MMMM yyyy", New CultureInfo("id-ID")))
        }

        Using logo As Image = Theme.LoadLogoInstansi()
            Using pd As New PrintDocument()
                pd.DocumentName = "Kartu Anggota " & idAnggota
                pd.DefaultPageSettings.Margins = New Margins(60, 60, 60, 60)
                AddHandler pd.PrintPage, Sub(s, e) DrawPage(e, logo, nilai)
                Using dlg As New PrintPreviewDialog()
                    dlg.Document = pd
                    dlg.Text = "Pratinjau Kartu Anggota"
                    dlg.WindowState = FormWindowState.Maximized
                    dlg.ShowIcon = False
                    dlg.UseAntiAlias = True
                    dlg.ShowDialog(owner)
                End Using
            End Using
        End Using
    End Sub

    Private Sub DrawPage(e As PrintPageEventArgs, logo As Image, nilai As List(Of KeyValuePair(Of String, String)))
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        Dim x As Single = e.MarginBounds.Left
        Dim y As Single = e.MarginBounds.Top
        Dim teal As Color = Color.FromArgb(0, 153, 153)

        Using fHead As New Font("Segoe UI", 10.5F, FontStyle.Bold),
              fSmall As New Font("Segoe UI", 7.5F),
              fLabel As New Font("Segoe UI", 8.0F),
              fValue As New Font("Segoe UI", 9.0F, FontStyle.Bold),
              fHint As New Font("Segoe UI", 8.0F, FontStyle.Italic),
              brTeal As New SolidBrush(teal),
              brWhite As New SolidBrush(Color.White),
              brDark As New SolidBrush(Color.FromArgb(40, 40, 40)),
              brMuted As New SolidBrush(Color.FromArgb(105, 112, 120)),
              penBorder As New Pen(Color.FromArgb(170, 178, 182), 1.0F),
              sfValue As New StringFormat With {.LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}

            Using path As GraphicsPath = RoundedRect(x, y, CardW, CardH, 14.0F)
                g.FillPath(Brushes.White, path)

                ' pita header (dipotong mengikuti sudut kartu)
                g.SetClip(path)
                g.FillRectangle(brTeal, x, y, CardW, 58.0F)
                g.FillRectangle(brTeal, x, y + CardH - 8.0F, CardW, 8.0F)
                g.ResetClip()
                g.DrawPath(penBorder, path)
            End Using

            ' logo
            g.FillEllipse(brWhite, x + 10.0F, y + 7.0F, 44.0F, 44.0F)
            If logo IsNot Nothing Then
                Dim ratio As Single = Math.Min(34.0F / logo.Width, 34.0F / logo.Height)
                Dim lw As Single = logo.Width * ratio
                Dim lh As Single = logo.Height * ratio
                g.DrawImage(logo, x + 32.0F - lw / 2.0F, y + 29.0F - lh / 2.0F, lw, lh)
            End If

            g.DrawString("KARTU ANGGOTA PERPUSTAKAAN", fHead, brWhite, x + 64.0F, y + 11.0F)
            g.DrawString(LaporanInfo.Instansi, fSmall, brWhite, x + 64.0F, y + 32.0F)

            ' isi
            Dim ry As Single = y + 68.0F
            For Each kv As KeyValuePair(Of String, String) In nilai
                g.DrawString(kv.Key, fLabel, brMuted, x + 16.0F, ry + 2.0F)
                g.DrawString(":", fLabel, brMuted, x + 92.0F, ry + 2.0F)
                g.DrawString(kv.Value, fValue, brDark, New RectangleF(x + 100.0F, ry, CardW - 116.0F, 18.0F), sfValue)
                ry += 20.0F
            Next

            g.DrawString("Gunting mengikuti garis tepi kartu.", fHint, brMuted, x, y + CardH + 10.0F)
        End Using

        e.HasMorePages = False
    End Sub

    Private Function RoundedRect(x As Single, y As Single, w As Single, h As Single, r As Single) As GraphicsPath
        Dim d As Single = r * 2.0F
        Dim p As New GraphicsPath()
        p.AddArc(x, y, d, d, 180.0F, 90.0F)
        p.AddArc(x + w - d, y, d, d, 270.0F, 90.0F)
        p.AddArc(x + w - d, y + h - d, d, d, 0.0F, 90.0F)
        p.AddArc(x, y + h - d, d, d, 90.0F, 90.0F)
        p.CloseFigure()
        Return p
    End Function

End Module
