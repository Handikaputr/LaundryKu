Imports MySql.Data.MySqlClient

Public Class FormRegister

    Private Sub btnDaftar_Click(sender As Object, e As EventArgs) Handles btnDaftar.Click
        If txtNama.Text.Trim() = "" OrElse txtNoHP.Text.Trim() = "" OrElse txtUsername.Text.Trim() = "" OrElse txtPassword.Text = "" Then
            MessageBox.Show("Semua kolom harus diisi.")
            Return
        End If

        Try
            Buka()
            Dim cek As New MySqlCommand("SELECT COUNT(*) FROM users WHERE username=@u", conn)
            cek.Parameters.AddWithValue("@u", txtUsername.Text.Trim())
            If Convert.ToInt32(cek.ExecuteScalar()) > 0 Then
                MessageBox.Show("Username sudah terdaftar.")
                Return
            End If

            Dim cmd As New MySqlCommand("INSERT INTO users (nama, no_hp, username, password, peran) VALUES (@n, @h, @u, @p, 'customer')", conn)
            cmd.Parameters.AddWithValue("@n", txtNama.Text.Trim())
            cmd.Parameters.AddWithValue("@h", txtNoHP.Text.Trim())
            cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@p", Hash(txtPassword.Text))
            cmd.ExecuteNonQuery()
            MessageBox.Show("Akun berhasil dibuat. Silakan masuk.")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    Private Sub lnkMasuk_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkMasuk.LinkClicked
        Me.Close()
    End Sub

End Class
