Imports MySql.Data.MySqlClient

Module DetailPesanan
    ' popup berisi semua data satu pesanan
    Public Sub TampilkanDetail(idPesanan As Integer)
        Dim teks As String = ""
        Try
            Buka()
            Dim cmd As New MySqlCommand("SELECT u.nama, u.no_hp, l.nama_layanan, l.harga_per_kg, p.berat_estimasi, p.berat_aktual, " &
                "p.total_harga, p.antar_jemput, p.alamat, p.catatan, p.status, p.alasan_tolak, " &
                "DATE_FORMAT(p.tanggal_masuk, '%d-%m-%Y') AS masuk, DATE_FORMAT(p.tanggal_selesai, '%d-%m-%Y') AS selesai " &
                "FROM pesanan p JOIN users u ON p.id_user = u.id_user " &
                "JOIN layanan l ON p.id_layanan = l.id_layanan WHERE p.id_pesanan = @id", conn)
            cmd.Parameters.AddWithValue("@id", idPesanan)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                teks = "Customer: " & Isi(dr("nama")) & vbCrLf &
                    "No. HP: " & Isi(dr("no_hp")) & vbCrLf &
                    "Layanan: " & Isi(dr("nama_layanan")) & vbCrLf &
                    "Harga per kg: " & Rupiah(dr("harga_per_kg")) & vbCrLf &
                    "Berat estimasi: " & Isi(dr("berat_estimasi")) & " kg" & vbCrLf &
                    "Berat aktual: " & Isi(dr("berat_aktual")) & " kg" & vbCrLf &
                    "Total: " & Rupiah(dr("total_harga")) & vbCrLf &
                    "Antar jemput: " & Isi(dr("antar_jemput")) & vbCrLf &
                    "Alamat: " & Isi(dr("alamat")) & vbCrLf &
                    "Catatan: " & Isi(dr("catatan")) & vbCrLf &
                    "Tanggal masuk: " & Isi(dr("masuk")) & vbCrLf &
                    "Tanggal selesai: " & Isi(dr("selesai")) & vbCrLf &
                    "Status: " & Isi(dr("status"))
                If Isi(dr("status")) = "Ditolak" Then
                    teks &= vbCrLf & vbCrLf & "Alasan ditolak: " & Isi(dr("alasan_tolak"))
                End If
            End If
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try

        If teks <> "" Then MessageBox.Show(teks, "Detail pesanan #" & idPesanan)
    End Sub

    ' kolom kosong ditampilkan sebagai "-"
    Private Function Isi(nilai As Object) As String
        Dim s As String = nilai & ""
        Return If(s = "", "-", s)
    End Function

    Private Function Rupiah(nilai As Object) As String
        If IsDBNull(nilai) Then Return "-"
        Return "Rp " & Convert.ToDouble(nilai).ToString("N0")
    End Function
End Module
