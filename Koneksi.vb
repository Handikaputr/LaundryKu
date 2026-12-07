Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text

Module Koneksi
    ' Pwd= kosong kalau XAMPP bawaan. Kalau MySQL kamu pakai password, isi di sini.
    Public conn As New MySqlConnection("Server=localhost;Database=laundryku;Uid=root;Pwd=;")

    Public idUser As Integer     ' diisi saat login
    Public peran As String       ' "customer" atau "admin"

    Public Sub Buka()
        If conn.State = ConnectionState.Closed Then conn.Open()
    End Sub

    Public Sub Tutup()
        If conn.State = ConnectionState.Open Then conn.Close()
    End Sub

    Public Function Hash(teks As String) As String
        Return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(teks))).ToLower()
    End Function
End Module
