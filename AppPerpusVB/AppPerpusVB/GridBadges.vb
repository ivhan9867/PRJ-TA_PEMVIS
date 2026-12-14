Imports System.Drawing.Drawing2D

''' <summary>Menggambar status peminjaman sebagai lencana berwarna di dalam tabel.</summary>
Friend Module GridBadges

    Public Sub Attach(g As DataGridView, columnName As String)
        AddHandler g.CellPainting,
            Sub(sender As Object, e As DataGridViewCellPaintingEventArgs)
                If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
                If g.Columns(e.ColumnIndex).Name <> columnName Then Return
                Dim text As String = Convert.ToString(e.FormattedValue)
                If String.IsNullOrEmpty(text) Then Return

                Dim low As String = text.ToLowerInvariant()
                Dim bg As Color
                Dim fg As Color
                If low.StartsWith("terlambat") Then
                    bg = Color.FromArgb(253, 236, 238)
                    fg = Color.FromArgb(176, 42, 55)
                ElseIf low.StartsWith("sebagian") Then
                    bg = Color.FromArgb(255, 243, 214)
                    fg = Color.FromArgb(150, 95, 0)
                ElseIf low.Contains("dikembalikan") Then
                    bg = Color.FromArgb(226, 246, 236)
                    fg = Color.FromArgb(20, 120, 75)
                ElseIf low.Contains("dipinjam") Then
                    bg = Color.FromArgb(226, 238, 252)
                    fg = Color.FromArgb(30, 95, 180)
                Else
                    Return
                End If

                e.Paint(e.CellBounds, DataGridViewPaintParts.Background Or DataGridViewPaintParts.Border)
                Dim gr As Graphics = e.Graphics
                gr.SmoothingMode = SmoothingMode.AntiAlias
                Using fnt As New Font("Segoe UI", 8.5F, FontStyle.Bold)
                    Dim w As Single = gr.MeasureString(text, fnt).Width + 18.0F
                    Dim h As Single = 22.0F
                    Dim r As New RectangleF(e.CellBounds.X + 6.0F, e.CellBounds.Y + (e.CellBounds.Height - h) / 2.0F,
                                            Math.Min(w, e.CellBounds.Width - 12.0F), h)
                    Using p As GraphicsPath = DrawUtil.RoundRect(r, 10.0F),
                          brBg As New SolidBrush(bg),
                          brFg As New SolidBrush(fg),
                          sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center,
                                                       .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}
                        gr.FillPath(brBg, p)
                        gr.DrawString(text, fnt, brFg, r, sf)
                    End Using
                End Using
                e.Handled = True
            End Sub
    End Sub

End Module
