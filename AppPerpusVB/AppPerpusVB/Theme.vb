Imports System.IO

Public Enum Tone
    Sukses
    Peringatan
    Bahaya
End Enum

''' <summary>Warna, font, dan helper UI yang dipakai semua form.</summary>
Public Module Theme

    Public ReadOnly Teal As Color = Color.FromArgb(0, 153, 153)
    Public ReadOnly TealDark As Color = Color.FromArgb(0, 120, 120)
    Public ReadOnly SidebarBack As Color = Color.FromArgb(33, 43, 54)
    Public ReadOnly PageBack As Color = Color.FromArgb(241, 244, 247)
    Public ReadOnly TextDark As Color = Color.FromArgb(51, 51, 51)
    Public ReadOnly TextMuted As Color = Color.FromArgb(105, 112, 120)
    Public ReadOnly Danger As Color = Color.FromArgb(220, 53, 69)
    Public ReadOnly Amber As Color = Color.FromArgb(240, 160, 40)
    Public ReadOnly Gray As Color = Color.FromArgb(108, 117, 125)

    Public ReadOnly BaseFont As New Font("Segoe UI", 10.0F)
    Public ReadOnly BoldFont As New Font("Segoe UI", 10.0F, FontStyle.Bold)
    Public ReadOnly TitleFont As New Font("Segoe UI", 16.0F, FontStyle.Bold)
    Public ReadOnly SubTitleFont As New Font("Segoe UI", 13.0F, FontStyle.Bold)
    Public ReadOnly IconFont As New Font("Segoe MDL2 Assets", 13.0F)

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
        g.GridColor = Color.FromArgb(230, 233, 236)
        g.EnableHeadersVisualStyles = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = 40
        g.ColumnHeadersDefaultCellStyle.BackColor = Teal
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        g.ColumnHeadersDefaultCellStyle.Font = BoldFont
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Teal
        g.DefaultCellStyle.Font = BaseFont
        g.DefaultCellStyle.ForeColor = TextDark
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 235, 235)
        g.DefaultCellStyle.SelectionForeColor = TextDark
        g.RowTemplate.Height = 34
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 250)
        g.DefaultCellStyle.Padding = New Padding(4, 0, 4, 0)
        g.ColumnHeadersDefaultCellStyle.Padding = New Padding(4, 0, 4, 0)
        EnableDoubleBuffer(g)
    End Sub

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

    ''' <summary>Menampilkan pesan singkat via MessageBox.</summary>
    Public Sub Toast(text As String, Optional kind As Tone = Tone.Sukses)
        If kind = Tone.Sukses Then
            Info(text)
        Else
            Warn(text)
        End If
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
