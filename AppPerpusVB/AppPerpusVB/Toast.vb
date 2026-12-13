Imports System.Drawing.Drawing2D

''' <summary>
''' Notifikasi kecil di pojok kanan bawah yang hilang sendiri (tidak memblokir pekerjaan).
''' Pakai lewat Theme.Toast("teks", Tone.Sukses).
''' </summary>
Friend Class ToastForm
    Inherits Form

    Private Shared current As ToastForm = Nothing

    Private Const FadeMs As Integer = 250
    Private Const HoldMs As Integer = 2800

    Private ReadOnly msg As String
    Private ReadOnly kind As Tone
    Private ReadOnly timer As New System.Windows.Forms.Timer With {.Interval = 30}
    Private elapsed As Integer = 0

    Public Shared Sub Tampil(text As String, kind As Tone)
        If current IsNot Nothing AndAlso Not current.IsDisposed Then current.Close()

        Dim owner As Form = Form.ActiveForm
        If owner Is Nothing AndAlso Application.OpenForms.Count > 0 Then owner = Application.OpenForms(0)

        Dim t As New ToastForm(text, kind)
        current = t
        Dim area As Rectangle = If(owner IsNot Nothing, owner.Bounds, Screen.PrimaryScreen.WorkingArea)
        t.Location = New Point(area.Right - t.Width - 28, area.Bottom - t.Height - 56)
        If owner IsNot Nothing Then
            t.Show(owner)
        Else
            t.Show()
        End If
    End Sub

    Private Sub New(text As String, kind As Tone)
        msg = text
        Me.kind = kind
        FormBorderStyle = FormBorderStyle.None
        ShowInTaskbar = False
        StartPosition = FormStartPosition.Manual
        BackColor = Color.FromArgb(35, 45, 56)
        DoubleBuffered = True
        Opacity = 0.0

        Dim sz As Size = TextRenderer.MeasureText(text, Theme.BaseFont, New Size(360, 0), TextFormatFlags.WordBreak)
        Size = New Size(Math.Max(230, sz.Width + 78), Math.Max(50, sz.Height + 28))
        Using p As GraphicsPath = DrawUtil.RoundRect(New RectangleF(0.0F, 0.0F, Width, Height), 10.0F)
            Region = New Region(p)
        End Using

        AddHandler timer.Tick, AddressOf OnTick
        timer.Start()
    End Sub

    Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
        Get
            Return True
        End Get
    End Property

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            cp.ExStyle = cp.ExStyle Or &H8000000 Or &H80
            Return cp
        End Get
    End Property

    Private Sub OnTick(sender As Object, e As EventArgs)
        elapsed += timer.Interval
        If elapsed < FadeMs Then
            Opacity = 0.96 * elapsed / FadeMs
        ElseIf elapsed < FadeMs + HoldMs Then
            Opacity = 0.96
        ElseIf elapsed < FadeMs + HoldMs + FadeMs Then
            Opacity = Math.Max(0.0, 0.96 * (1.0 - (elapsed - FadeMs - HoldMs) / FadeMs))
        Else
            timer.Stop()
            Close()
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        DrawUtil.Setup(g)

        Dim accent As Color
        Dim glyph As String
        Select Case kind
            Case Tone.Sukses
                accent = Color.FromArgb(27, 175, 122)
                glyph = ChrW(&HE73E)
            Case Tone.Peringatan
                accent = Color.FromArgb(240, 160, 40)
                glyph = ChrW(&HE7BA)
            Case Tone.Bahaya
                accent = Color.FromArgb(225, 75, 85)
                glyph = ChrW(&HE711)
            Case Else
                accent = Color.FromArgb(42, 120, 214)
                glyph = ChrW(&HE946)
        End Select

        Using brAccent As New SolidBrush(accent),
              brText As New SolidBrush(Color.White),
              sf As New StringFormat With {.LineAlignment = StringAlignment.Center}
            g.FillRectangle(brAccent, 0, 0, 6, Height)
            g.DrawString(glyph, Theme.IconFont, brAccent, 20.0F, (Height - Theme.IconFont.GetHeight(g)) / 2.0F)
            g.DrawString(msg, Theme.BaseFont, brText, New RectangleF(54.0F, 0.0F, Width - 64.0F, Height), sf)
        End Using
    End Sub

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        timer.Stop()
        timer.Dispose()
        If current Is Me Then current = Nothing
        MyBase.OnFormClosed(e)
    End Sub

End Class
