Public Class PanelSegera
    Inherits UserControl

    Public Sub New(judul As String, fase As String)
        BackColor = Theme.PageBack
        Dim lbl As New Label With {
            .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter,
            .Font = Theme.SubTitleFont, .ForeColor = Theme.TextMuted,
            .Text = judul & vbCrLf & vbCrLf & If(fase = "", "", "Akan dibuat pada " & fase)}
        Controls.Add(lbl)
    End Sub
End Class
