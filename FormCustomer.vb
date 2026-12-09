Imports MySql.Data.MySqlClient

Public Class FormCustomer

    Dim dtLayanan As New DataTable

    Private Sub FormCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSapa.Text = "Halo, " & namaUser
        PilihMenu(tabCustomer, lblHalaman, {btnMenu1, btnMenu2, btnMenu3}, 0)
        dtLayanan.Clear()   ' supaya layanan tidak dobel saat login ulang
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT id_layanan, nama_layanan, harga_per_kg FROM layanan WHERE status_aktif = 1", conn)
            da.Fill(dtLayanan)
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
        cmbLayanan.DataSource = dtLayanan
        cmbLayanan.DisplayMember = "nama_layanan"
        cmbLayanan.ValueMember = "id_layanan"
        HitungEstimasi(Nothing, Nothing)
        MuatStatus()
        MuatRiwayat()
    End Sub

    ' ---------- Tab Pesan Laundry ----------
    Private Sub HitungEstimasi(sender As Object, e As EventArgs) Handles cmbLayanan.SelectedIndexChanged, txtBerat.TextChanged
        Dim berat As Double
        If cmbLayanan.SelectedIndex >= 0 AndAlso Double.TryParse(txtBerat.Text, berat) AndAlso berat > 0 Then
            Dim harga As Integer = Convert.ToInt32(dtLayanan.Rows(cmbLayanan.SelectedIndex)("harga_per_kg"))
            lblEstimasi.Text = "Perkiraan total: Rp " & Math.Round(berat * harga, MidpointRounding.AwayFromZero).ToString("N0")
        Else
            lblEstimasi.Text = "Perkiraan total: Rp 0"
        End If
    End Sub

    Private Sub btnKirim_Click(sender As Object, e As EventArgs) Handles btnKirim.Click
        If cmbLayanan.SelectedIndex < 0 Then
            MessageBox.Show("Belum ada layanan yang tersedia.")
            Return
        End If
        Dim berat As Double
        If Not Double.TryParse(txtBerat.Text, berat) OrElse berat <= 0 Then
            MessageBox.Show("Berat harus berupa angka lebih dari 0.")
            Return
        End If
        If rbYa.Checked AndAlso txtAlamat.Text.Trim() = "" Then
            MessageBox.Show("Alamat harus diisi kalau pilih antar jemput.")
            Return
        End If

        Try
            Buka()
            Dim cmd As New MySqlCommand("INSERT INTO pesanan (id_user, id_layanan, berat_estimasi, antar_jemput, alamat, catatan, status, tanggal_masuk) " &
                                        "VALUES (@u, @l, @b, @a, @al, @c, 'Menunggu Konfirmasi', CURDATE())", conn)
            cmd.Parameters.AddWithValue("@u", idUser)
            cmd.Parameters.AddWithValue("@l", cmbLayanan.SelectedValue)
            cmd.Parameters.AddWithValue("@b", berat)
            cmd.Parameters.AddWithValue("@a", If(rbYa.Checked, "Ya", "Tidak"))
            cmd.Parameters.AddWithValue("@al", txtAlamat.Text.Trim())
            cmd.Parameters.AddWithValue("@c", txtCatatan.Text.Trim())
            cmd.ExecuteNonQuery()
            MessageBox.Show("Pesanan terkirim. Status: Menunggu Konfirmasi.")
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try

        btnBatal_Click(Nothing, Nothing)
        MuatStatus()
        MuatRiwayat()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        txtBerat.Clear()
        txtAlamat.Clear()
        txtCatatan.Clear()
        rbYa.Checked = True
    End Sub

    ' ---------- Tab Status & Riwayat ----------
    Private Sub MuatStatus()
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT p.id_pesanan AS ID, l.nama_layanan AS Layanan, p.berat_estimasi AS `Berat (kg)`, " &
                                           "DATE_FORMAT(p.tanggal_masuk, '%d-%m-%Y') AS `Tanggal masuk`, p.status AS Status " &
                                           "FROM pesanan p JOIN layanan l ON p.id_layanan = l.id_layanan " &
                                           "WHERE p.id_user = @u AND p.status <> 'Diambil' ORDER BY p.id_pesanan DESC", conn)
            da.SelectCommand.Parameters.AddWithValue("@u", idUser)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvStatus.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    Private Sub MuatRiwayat()
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT p.id_pesanan AS ID, DATE_FORMAT(p.tanggal_masuk, '%d-%m-%Y') AS Tanggal, l.nama_layanan AS Layanan, " &
                                           "COALESCE(p.berat_aktual, p.berat_estimasi) AS `Berat (kg)`, p.total_harga AS Total, p.status AS Status " &
                                           "FROM pesanan p JOIN layanan l ON p.id_layanan = l.id_layanan " &
                                           "WHERE p.id_user = @u AND l.nama_layanan LIKE @c ORDER BY p.id_pesanan DESC", conn)
            da.SelectCommand.Parameters.AddWithValue("@u", idUser)
            da.SelectCommand.Parameters.AddWithValue("@c", "%" & txtCari.Text.Trim() & "%")
            Dim dt As New DataTable
            da.Fill(dt)
            dgvRiwayat.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        MuatRiwayat()
    End Sub

    ' status terbaru dari admin muncul tiap pindah tab
    Private Sub tabCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabCustomer.SelectedIndexChanged
        MuatStatus()
        MuatRiwayat()
    End Sub

    ' ---------- Menu sidebar ----------
    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu1.Click, btnMenu2.Click, btnMenu3.Click
        Dim tombol() As Button = {btnMenu1, btnMenu2, btnMenu3}
        PilihMenu(tabCustomer, lblHalaman, tombol, Array.IndexOf(tombol, DirectCast(sender, Button)))
    End Sub

    Private Sub dgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvStatus.CellFormatting, dgvRiwayat.CellFormatting
        FormatSel(DirectCast(sender, DataGridView), e)
    End Sub

    ' klik dua kali baris pesanan untuk lihat detail
    Private Sub dgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStatus.CellDoubleClick, dgvRiwayat.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        TampilkanDetail(Convert.ToInt32(grid.Rows(e.RowIndex).Cells("ID").Value))
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
    End Sub

End Class
