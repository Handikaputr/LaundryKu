Imports MySql.Data.MySqlClient

Public Class FormAdmin

    Dim idPesananDipilih As Integer = 0
    Dim idLayananDipilih As Integer = 0

    Private Sub FormAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSapa.Text = "Halo, " & namaUser
        PilihMenu(tabAdmin, lblHalaman, {btnMenu1, btnMenu2, btnMenu3, btnMenu4}, 0)
        dtpDari.Value = New DateTime(Date.Today.Year, Date.Today.Month, 1)
        ' tambah Ditolak ke pilihan status kalau belum ada di Designer
        If Not cmbStatus.Items.Contains("Ditolak") Then cmbStatus.Items.Add("Ditolak")
        cmbStatus.SelectedIndex = 0
        MuatPesanan()
        MuatLayanan()
        MuatMember()
        btnTampilkan_Click(Nothing, Nothing)
    End Sub

    ' ---------- Tab Pesanan Masuk ----------
    Private Sub MuatPesanan()
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT p.id_pesanan AS ID, u.nama AS Customer, l.nama_layanan AS Layanan, " &
                "p.berat_estimasi AS Estimasi, p.berat_aktual AS Aktual, l.harga_per_kg AS Harga, " &
                "p.total_harga AS Total, p.antar_jemput AS Antar, p.status AS Status, p.alasan_tolak AS Alasan " &
                "FROM pesanan p JOIN users u ON p.id_user = u.id_user " &
                "JOIN layanan l ON p.id_layanan = l.id_layanan ORDER BY p.id_pesanan DESC", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvPesanan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    Private Sub dgvPesanan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPesanan.SelectionChanged
        If dgvPesanan.CurrentRow Is Nothing OrElse Not dgvPesanan.Columns.Contains("Status") Then Return
        Dim r As DataGridViewRow = dgvPesanan.CurrentRow
        idPesananDipilih = Convert.ToInt32(r.Cells("ID").Value)
        lblCustomer.Text = r.Cells("Customer").Value & ""
        lblLayanan.Text = r.Cells("Layanan").Value & ""
        lblBeratEstimasi.Text = r.Cells("Estimasi").Value & " kg"
        txtBeratAktual.Text = r.Cells("Aktual").Value & ""
        cmbStatus.Text = r.Cells("Status").Value & ""
        ' pesanan Ditolak itu final, kolom tidak bisa diubah
        Dim terkunci As Boolean = (cmbStatus.Text = "Ditolak")
        txtBeratAktual.Enabled = Not terkunci
        cmbStatus.Enabled = Not terkunci
        btnSimpanPesanan.Enabled = Not terkunci
        HitungTotal(Nothing, Nothing)
    End Sub

    Private Sub HitungTotal(sender As Object, e As EventArgs) Handles txtBeratAktual.TextChanged
        Dim berat As Double
        If dgvPesanan.CurrentRow IsNot Nothing AndAlso dgvPesanan.Columns.Contains("Harga") AndAlso
           Double.TryParse(txtBeratAktual.Text, berat) AndAlso berat > 0 Then
            Dim harga As Double = Convert.ToDouble(dgvPesanan.CurrentRow.Cells("Harga").Value)
            lblTotal.Text = "Rp " & Math.Round(berat * harga, MidpointRounding.AwayFromZero).ToString("N0")
        Else
            lblTotal.Text = "Rp 0"
        End If
    End Sub

    Private Sub btnSimpanPesanan_Click(sender As Object, e As EventArgs) Handles btnSimpanPesanan.Click
        If idPesananDipilih = 0 OrElse dgvPesanan.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih pesanan dulu.")
            Return
        End If

        Dim statusLama As String = dgvPesanan.CurrentRow.Cells("Status").Value & ""
        Dim statusBaru As String = cmbStatus.Text

        If statusLama = "Ditolak" Then
            MessageBox.Show("Pesanan yang sudah ditolak tidak bisa diubah.")
            Return
        End If

        ' ---------- Tolak pesanan ----------
        If statusBaru = "Ditolak" Then
            If statusLama <> "Menunggu Konfirmasi" Then
                MessageBox.Show("Hanya pesanan Menunggu Konfirmasi yang bisa ditolak.")
                cmbStatus.Text = statusLama
                Return
            End If
            Dim alasan As String = InputBox("Alasan menolak pesanan (wajib diisi):", "Tolak pesanan").Trim()
            If alasan = "" Then
                MessageBox.Show("Alasan penolakan wajib diisi. Pesanan tidak jadi ditolak.")
                Return
            End If
            If alasan.Length > 255 Then alasan = alasan.Substring(0, 255)
            Try
                Buka()
                Dim cmdTolak As New MySqlCommand("UPDATE pesanan SET status = 'Ditolak', alasan_tolak = @a WHERE id_pesanan = @id", conn)
                cmdTolak.Parameters.AddWithValue("@a", alasan)
                cmdTolak.Parameters.AddWithValue("@id", idPesananDipilih)
                cmdTolak.ExecuteNonQuery()
                MessageBox.Show("Pesanan ditolak.")
            Catch ex As Exception
                MessageBox.Show("Gagal: " & ex.Message)
                Return
            Finally
                Tutup()
            End Try
            MuatPesanan()
            Return
        End If

        ' ---------- Ubah status biasa ----------
        ' berat aktual boleh kosong (belum ditimbang), tapi kalau diisi harus > 0
        Dim berat As Double
        Dim beratParam As Object = DBNull.Value
        If txtBeratAktual.Text.Trim() <> "" Then
            If Not Double.TryParse(txtBeratAktual.Text, berat) OrElse berat <= 0 Then
                MessageBox.Show("Berat aktual harus angka lebih dari 0.")
                Return
            End If
            beratParam = berat
        End If

        If (statusBaru = "Selesai" OrElse statusBaru = "Diambil") AndAlso txtBeratAktual.Text.Trim() = "" Then
            MessageBox.Show("Isi berat aktual dulu sebelum status Selesai atau Diambil.")
            Return
        End If

        Try
            Buka()
            Dim cmd As New MySqlCommand("UPDATE pesanan p JOIN layanan l ON p.id_layanan = l.id_layanan " &
                "SET p.berat_aktual = @b, p.total_harga = ROUND(@b * l.harga_per_kg), p.status = @s, " &
                "p.tanggal_selesai = IF(@s = 'Selesai', CURDATE(), p.tanggal_selesai) " &
                "WHERE p.id_pesanan = @id", conn)
            cmd.Parameters.AddWithValue("@b", beratParam)
            cmd.Parameters.AddWithValue("@s", statusBaru)
            cmd.Parameters.AddWithValue("@id", idPesananDipilih)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Perubahan tersimpan.")
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try
        MuatPesanan()
    End Sub

    ' ---------- Tab Kelola Layanan ----------
    Private Sub MuatLayanan()
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT id_layanan AS ID, nama_layanan AS Layanan, harga_per_kg AS `Harga per kg` FROM layanan WHERE status_aktif = 1", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvLayanan.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    Private Sub dgvLayanan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvLayanan.SelectionChanged
        If dgvLayanan.CurrentRow Is Nothing OrElse Not dgvLayanan.Columns.Contains("Harga per kg") Then Return
        Dim r As DataGridViewRow = dgvLayanan.CurrentRow
        idLayananDipilih = Convert.ToInt32(r.Cells("ID").Value)
        txtNamaLayanan.Text = r.Cells("Layanan").Value & ""
        txtHarga.Text = r.Cells("Harga per kg").Value & ""
    End Sub

    Private Sub btnSimpanLayanan_Click(sender As Object, e As EventArgs) Handles btnSimpanLayanan.Click
        If idLayananDipilih = 0 Then
            MessageBox.Show("Pilih layanan dulu.")
            Return
        End If
        SimpanLayanan("UPDATE layanan SET nama_layanan=@n, harga_per_kg=@h WHERE id_layanan=@id")
    End Sub

    Private Sub btnTambahLayanan_Click(sender As Object, e As EventArgs) Handles btnTambahLayanan.Click
        ' kalau nama ini pernah dihapus, data lamanya dipakai lagi
        Try
            Buka()
            Dim cek As New MySqlCommand("SELECT COUNT(*) FROM layanan WHERE nama_layanan = @n AND status_aktif = 0", conn)
            cek.Parameters.AddWithValue("@n", txtNamaLayanan.Text.Trim())
            If Convert.ToInt32(cek.ExecuteScalar()) > 0 Then
                SimpanLayanan("UPDATE layanan SET harga_per_kg = @h, status_aktif = 1 WHERE nama_layanan = @n")
                Return
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try
        SimpanLayanan("INSERT INTO layanan (nama_layanan, harga_per_kg) VALUES (@n, @h)")
    End Sub

    ' di aplikasi terhapus, di database cuma status_aktif = 0 supaya pesanan lama aman
    Private Sub btnStatusLayanan_Click(sender As Object, e As EventArgs) Handles btnStatusLayanan.Click
        If dgvLayanan.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih layanan dulu.")
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvLayanan.CurrentRow.Cells("ID").Value)
        Dim nama As String = dgvLayanan.CurrentRow.Cells("Layanan").Value & ""
        If MessageBox.Show("Hapus layanan " & nama & "?", "Konfirmasi", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return

        Try
            Buka()
            Dim cmd As New MySqlCommand("UPDATE layanan SET status_aktif = 0 WHERE id_layanan = @id", conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try
        idLayananDipilih = 0
        txtNamaLayanan.Clear()
        txtHarga.Clear()
        MuatLayanan()
    End Sub

    ' dipakai tombol Simpan (UPDATE) dan Tambah (INSERT)
    Private Sub SimpanLayanan(sql As String)
        Dim harga As Integer
        If txtNamaLayanan.Text.Trim() = "" OrElse Not Integer.TryParse(txtHarga.Text, harga) OrElse harga <= 0 Then
            MessageBox.Show("Nama harus diisi dan harga berupa angka lebih dari 0.")
            Return
        End If
        Try
            Buka()
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@n", txtNamaLayanan.Text.Trim())
            cmd.Parameters.AddWithValue("@h", harga)
            cmd.Parameters.AddWithValue("@id", idLayananDipilih)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Layanan tersimpan.")
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try
        MuatLayanan()
    End Sub

    ' ---------- Tab Laporan ----------
    ' hanya Selesai dan Diambil, jadi pesanan Ditolak otomatis tidak masuk
    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT l.nama_layanan AS Layanan, COUNT(*) AS `Jumlah pesanan`, " &
                "SUM(p.berat_aktual) AS `Total berat (kg)`, SUM(p.total_harga) AS Pendapatan " &
                "FROM pesanan p JOIN layanan l ON p.id_layanan = l.id_layanan " &
                "WHERE p.status IN ('Selesai', 'Diambil') AND p.tanggal_masuk BETWEEN @d1 AND @d2 " &
                "GROUP BY l.nama_layanan", conn)
            da.SelectCommand.Parameters.AddWithValue("@d1", dtpDari.Value.Date)
            da.SelectCommand.Parameters.AddWithValue("@d2", dtpSampai.Value.Date)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvLaporan.DataSource = dt

            Dim jumlah As Integer = 0
            Dim total As Double = 0
            For Each r As DataRow In dt.Rows
                jumlah += Convert.ToInt32(r("Jumlah pesanan"))
                If Not IsDBNull(r("Pendapatan")) Then total += Convert.ToDouble(r("Pendapatan"))
            Next
            lblJumlah.Text = jumlah.ToString()
            lblPendapatan.Text = "Rp " & total.ToString("N0")
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    ' ---------- Tab Daftar Member ----------
    Private Sub MuatMember()
        Try
            Buka()
            Dim da As New MySqlDataAdapter("SELECT id_user AS ID, nama AS Nama, no_hp AS `No HP`, username AS Username, " &
                "IF(status_aktif = 1, 'Aktif', 'Nonaktif') AS Status FROM users WHERE peran = 'customer' ORDER BY nama", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            dgvMember.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
        Finally
            Tutup()
        End Try
    End Sub

    Private Sub dgvMember_SelectionChanged(sender As Object, e As EventArgs) Handles dgvMember.SelectionChanged
        If dgvMember.CurrentRow Is Nothing OrElse Not dgvMember.Columns.Contains("Status") Then Return
        lblNamaMember.Text = dgvMember.CurrentRow.Cells("Nama").Value & ""
        btnStatusMember.Text = If(dgvMember.CurrentRow.Cells("Status").Value & "" = "Aktif", "Nonaktifkan", "Aktifkan")
    End Sub

    ' "hapus" member = status_aktif jadi 0, datanya tidak dihapus
    Private Sub btnStatusMember_Click(sender As Object, e As EventArgs) Handles btnStatusMember.Click
        If dgvMember.CurrentRow Is Nothing Then
            MessageBox.Show("Pilih member dulu.")
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvMember.CurrentRow.Cells("ID").Value)
        Dim nama As String = dgvMember.CurrentRow.Cells("Nama").Value & ""
        Dim statusBaru As Integer = If(dgvMember.CurrentRow.Cells("Status").Value & "" = "Aktif", 0, 1)
        Dim aksi As String = If(statusBaru = 0, "Nonaktifkan", "Aktifkan")
        If MessageBox.Show(aksi & " member " & nama & "?", "Konfirmasi", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return

        Try
            Buka()
            Dim cmd As New MySqlCommand("UPDATE users SET status_aktif = @s WHERE id_user = @id AND peran = 'customer'", conn)
            cmd.Parameters.AddWithValue("@s", statusBaru)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Gagal: " & ex.Message)
            Return
        Finally
            Tutup()
        End Try
        MuatMember()
    End Sub

    ' pesanan baru dari customer muncul tiap pindah tab
    Private Sub tabAdmin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabAdmin.SelectedIndexChanged
        MuatPesanan()
        MuatLayanan()
        MuatMember()
    End Sub

    ' ---------- Menu sidebar ----------
    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu1.Click, btnMenu2.Click, btnMenu3.Click, btnMenu4.Click
        Dim tombol() As Button = {btnMenu1, btnMenu2, btnMenu3, btnMenu4}
        PilihMenu(tabAdmin, lblHalaman, tombol, Array.IndexOf(tombol, DirectCast(sender, Button)))
    End Sub

    Private Sub dgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvPesanan.CellFormatting, dgvLayanan.CellFormatting, dgvLaporan.CellFormatting, dgvMember.CellFormatting
        FormatSel(DirectCast(sender, DataGridView), e)
    End Sub

    ' klik dua kali baris pesanan untuk lihat detail
    Private Sub dgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPesanan.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        TampilkanDetail(Convert.ToInt32(grid.Rows(e.RowIndex).Cells("ID").Value))
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
    End Sub

End Class
