Imports System.Globalization
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Public Module Util

    ''' <summary>MD5 hex huruf kecil, sama seperti MD5() di MySQL / getMd5java di versi Java.</summary>
    Public Function HashMd5(text As String) As String
        Dim hash As Byte() = MD5.HashData(Encoding.UTF8.GetBytes(text))
        Return Convert.ToHexString(hash).ToLowerInvariant()
    End Function

    ''' <summary>ID otomatis: PREFIX + yyMM + nomor urut, contoh KTG2610001.</summary>
    Public Function NextId(table As String, column As String, prefix As String, digits As Integer) As String
        Dim pfx As String = prefix & Date.Now.ToString("yyMM", CultureInfo.InvariantCulture)
        Dim last As Object = Db.Scalar(
            $"SELECT MAX(`{column}`) FROM `{table}` WHERE `{column}` LIKE @p", Db.P("@p", pfx & "%"))
        Dim n As Integer = 1
        If last IsNot Nothing AndAlso Not IsDBNull(last) Then
            Dim tail As String = last.ToString().Substring(pfx.Length)
            Dim parsed As Integer
            If Integer.TryParse(tail, parsed) Then n = parsed + 1
        End If
        Return pfx & n.ToString(CultureInfo.InvariantCulture).PadLeft(digits, "0"c)
    End Function

    Public Function BytesToImage(data As Byte()) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing
        Try
            Using ms As New MemoryStream(data)
                Using tmp As Image = Image.FromStream(ms)
                    Return New Bitmap(tmp)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

    ''' <summary>Thumbnail dengan rasio asli (muat di kotak w x h, tidak diperbesar).</summary>
    Public Function BytesToThumb(data As Byte(), w As Integer, h As Integer) As Image
        If data Is Nothing OrElse data.Length = 0 Then Return Nothing
        Try
            Using ms As New MemoryStream(data)
                Using tmp As Image = Image.FromStream(ms, False, False)
                    Dim ratio As Double = Math.Min(w / tmp.Width, h / tmp.Height)
                    If ratio > 1.0 Then ratio = 1.0
                    Dim nw As Integer = Math.Max(1, CInt(tmp.Width * ratio))
                    Dim nh As Integer = Math.Max(1, CInt(tmp.Height * ratio))
                    Return New Bitmap(tmp, nw, nh)
                End Using
            End Using
        Catch
            Return Nothing
        End Try
    End Function

End Module
