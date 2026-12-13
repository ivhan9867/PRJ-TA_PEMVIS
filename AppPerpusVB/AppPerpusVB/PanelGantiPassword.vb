Imports MySqlConnector

Public Class PanelGantiPassword
    Inherits UserControl

    Private ReadOnly txtUsername As New TextBox With {.Width = 380, .ReadOnly = True, .Font = Theme.BaseFont}
    Private ReadOnly txtLama As New TextBox With {.Width = 380, .UseSystemPasswordChar = True, .PlaceholderText = "Masukkan Password Lama", .Font = Theme.BaseFont}
    Private ReadOnly txtBaru As New TextBox With {.Width = 380, .UseSystemPasswordChar = True, .PlaceholderText = "Masukkan Password Baru", .Font = Theme.BaseFont}
    Private ReadOnly txtKonfirm As New TextBox With {.Width = 380, .UseSystemPasswordChar = True, .PlaceholderText = "Masukkan Konfirmasi Password Baru", .Font = Theme.BaseFont}

    Public Sub New()
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        BackColor = Theme.PageBack
        Font = Theme.BaseFont
        txtUsername.Text = Session.Username

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Padding = New Padding(24, 16, 24, 16)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.Controls.Add(New Label With {.Text = "Pergantian Password", .Font = Theme.TitleFont, .ForeColor = Theme.TextDark, .AutoSize = True, .Margin = New Padding(0, 0, 0, 12)}, 0, 0)

        Dim card As New Panel With {.Dock = DockStyle.Top, .AutoSize = True, .AutoSizeMode = AutoSizeMode.GrowAndShrink, .BackColor = Color.White, .Padding = New Padding(28)}
        Dim t As New TableLayoutPanel With {.AutoSize = True, .ColumnCount = 2}
        t.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190.0F))
        t.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        Dim row As Integer = 0
        AddRow(t, row, "Username", txtUsername)
        AddRow(t, row, "Password Lama", txtLama)
        AddRow(t, row, "Password Baru", txtBaru)
        AddRow(t, row, "Konfirmasi Password Baru", txtKonfirm)

        Dim btnSave As Button = Theme.MakeButton("SIMPAN", Theme.Teal, 120)
        Dim btnCancel As Button = Theme.MakeButton("BATAL", Theme.Gray, 120)
        Dim pnlBtn As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = False, .Margin = New Padding(0, 16, 0, 0)}
        pnlBtn.Controls.AddRange(New Control() {btnSave, btnCancel})
        t.Controls.Add(pnlBtn, 1, row)

        card.Controls.Add(t)
        Dim host As New Panel With {.Dock = DockStyle.Fill}
        host.Controls.Add(card)
        root.Controls.Add(host, 0, 1)
        Controls.Add(root)

        AddHandler btnSave.Click, Sub(s, e) GantiPassword()
        AddHandler btnCancel.Click, Sub(s, e) ResetForm()
    End Sub

    Private Sub AddRow(t As TableLayoutPanel, ByRef row As Integer, text As String, ctl As Control)
        Dim lbl As New Label With {.Text = text, .AutoSize = True, .ForeColor = Theme.TextMuted, .Margin = New Padding(0, 10, 12, 0)}
        ctl.Margin = New Padding(0, 4, 0, 8)
        t.Controls.Add(lbl, 0, row)
        t.Controls.Add(ctl, 1, row)
        row += 1
    End Sub

    Private Sub ResetForm()
        txtLama.Text = ""
        txtBaru.Text = ""
        txtKonfirm.Text = ""
    End Sub

    Private Sub GantiPassword()
        If txtLama.Text = "" OrElse txtBaru.Text = "" OrElse txtKonfirm.Text = "" Then
            Theme.Warn("Semua kolom harus diisi !")
            Return
        End If
        If txtBaru.Text <> txtKonfirm.Text Then
            Theme.Warn("Konfirmasi password baru tidak sesuai")
            Return
        End If
        If txtBaru.Text.Length < 6 Then
            Theme.Warn("Password baru minimal 6 karakter")
            Return
        End If

        Try
            Dim dt As DataTable = Db.GetTable(
                "SELECT ID_User, Password FROM `user` WHERE Username = @u", Db.P("@u", txtUsername.Text))
            Dim idUser As String = ""
            For Each r As DataRow In dt.Rows
                If PasswordHasher.Verify(txtLama.Text, r("Password").ToString()) Then
                    idUser = r("ID_User").ToString()
                    Exit For
                End If
            Next
            If idUser = "" Then
                Theme.Warn("Password lama tidak sesuai")
                Return
            End If

            Db.Execute("UPDATE `user` SET Password = @baru WHERE ID_User = @id",
                       Db.P("@baru", PasswordHasher.Hash(txtBaru.Text)), Db.P("@id", idUser))
            AuditLog.Catat("Ganti password", "Petugas " & txtUsername.Text)
            Theme.Toast("Password berhasil diubah")
            ResetForm()
        Catch ex As MySqlException
            Theme.Fail("Password gagal diubah." & vbCrLf & ex.Message)
        End Try
    End Sub

End Class
