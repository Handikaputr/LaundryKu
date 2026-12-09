Module Tampilan
    ' pindah halaman dan beri warna pada menu yang aktif
    Public Sub PilihMenu(tabs As TabControl, judul As Label, tombol() As Button, indeks As Integer)
        tabs.SelectedIndex = indeks
        judul.Text = tombol(indeks).Text
        For i As Integer = 0 To tombol.Length - 1
            tombol(i).BackColor = If(i = indeks, Color.FromArgb(14, 116, 144), Color.FromArgb(15, 40, 60))
            tombol(i).ForeColor = If(i = indeks, Color.White, Color.FromArgb(203, 213, 225))
        Next
    End Sub

    ' format angka uang dan warna status di tabel
    Public Sub FormatSel(grid As DataGridView, e As DataGridViewCellFormattingEventArgs)
        If e.ColumnIndex < 0 Then Return
        Dim kolom As String = grid.Columns(e.ColumnIndex).Name

        If kolom = "Harga" OrElse kolom = "Total" OrElse kolom = "Harga per kg" OrElse kolom = "Pendapatan" Then
            e.CellStyle.Format = "N0"
        End If
        If kolom <> "Status" Then Return

        Dim latar As Color
        Dim teks As Color
        Select Case e.Value & ""
            Case "Menunggu Konfirmasi"
                latar = Color.FromArgb(254, 243, 199) : teks = Color.FromArgb(146, 64, 14)
            Case "Diterima"
                latar = Color.FromArgb(224, 242, 254) : teks = Color.FromArgb(7, 89, 133)
            Case "Dicuci"
                latar = Color.FromArgb(224, 231, 255) : teks = Color.FromArgb(55, 48, 163)
            Case "Selesai", "Aktif"
                latar = Color.FromArgb(220, 252, 231) : teks = Color.FromArgb(22, 101, 52)
            Case "Diambil"
                latar = Color.FromArgb(226, 232, 240) : teks = Color.FromArgb(51, 65, 85)
            Case "Ditolak", "Nonaktif"
                latar = Color.FromArgb(254, 226, 226) : teks = Color.FromArgb(153, 27, 27)
            Case Else
                Return
        End Select
        e.CellStyle.BackColor = latar
        e.CellStyle.ForeColor = teks
        e.CellStyle.SelectionBackColor = latar
        e.CellStyle.SelectionForeColor = teks
    End Sub
End Module
