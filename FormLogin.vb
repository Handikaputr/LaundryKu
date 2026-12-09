Imports MySql.Data.MySqlClient

Public Class FormLogin

    Private Sub btnMasuk_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        If txtUsername.Text.Trim() = "" OrElse txtPassword.Text = "" Then
            MessageBox.Show("Username dan password harus diisi.")
            Return
        End If

        Dim berhasil As Boolean = False
        Dim nonaktif As Boolean = False
        Try
            Buka()
            Dim cmd As New MySqlCommand("SELECT id_user, nama, peran, status_aktif FROM users WHERE username=@u AND password=@p", conn)
            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@p", Hash(txtPassword.Text))
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            If dr.Read() Then
                idUser = Convert.ToInt32(dr("id_user"))
                namaUser = dr("nama").ToString()
                peran = dr("peran").ToString()
                berhasil = True
                nonaktif = Not Convert.ToBoolean(dr("status_aktif"))
            End If
            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal konek ke database: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try

        If Not berhasil Then
            MessageBox.Show("Username atau password salah.")
            Return
        End If

        If nonaktif Then
            MessageBox.Show("Akun ini sudah dinonaktifkan. Hubungi admin.")
            Return
        End If

        txtPassword.Clear()
        Me.Hide()
        If peran = "admin" Then
            FormAdmin.ShowDialog()
        Else
            FormCustomer.ShowDialog()
        End If
        Me.Show()
    End Sub

    Private Sub lnkDaftar_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkDaftar.LinkClicked
        FormRegister.ShowDialog()
    End Sub

End Class
