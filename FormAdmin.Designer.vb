<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormAdmin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSapa = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.tabAdmin = New System.Windows.Forms.TabControl()
        Me.tpPesanan = New System.Windows.Forms.TabPage()
        Me.tpLayanan = New System.Windows.Forms.TabPage()
        Me.tpLaporan = New System.Windows.Forms.TabPage()
        Me.dgvPesanan = New System.Windows.Forms.DataGridView()
        Me.lblDetailCap = New System.Windows.Forms.Label()
        Me.lblCustomerCap = New System.Windows.Forms.Label()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.lblLayananCap = New System.Windows.Forms.Label()
        Me.lblLayanan = New System.Windows.Forms.Label()
        Me.lblBeratEstimasiCap = New System.Windows.Forms.Label()
        Me.lblBeratEstimasi = New System.Windows.Forms.Label()
        Me.lblBeratAktualCap = New System.Windows.Forms.Label()
        Me.txtBeratAktual = New System.Windows.Forms.TextBox()
        Me.lblTotalCap = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblStatusCap = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.btnSimpanPesanan = New System.Windows.Forms.Button()
        Me.dgvLayanan = New System.Windows.Forms.DataGridView()
        Me.lblNamaLayananCap = New System.Windows.Forms.Label()
        Me.txtNamaLayanan = New System.Windows.Forms.TextBox()
        Me.lblHargaCap = New System.Windows.Forms.Label()
        Me.txtHarga = New System.Windows.Forms.TextBox()
        Me.btnSimpanLayanan = New System.Windows.Forms.Button()
        Me.btnTambahLayanan = New System.Windows.Forms.Button()
        Me.lblDariCap = New System.Windows.Forms.Label()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblSampaiCap = New System.Windows.Forms.Label()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.lblJumlahCap = New System.Windows.Forms.Label()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.lblPendapatanCap = New System.Windows.Forms.Label()
        Me.lblPendapatan = New System.Windows.Forms.Label()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvLayanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(900, 56)
        Me.pnlHeader.TabIndex = 0
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(22, 78, 99)
        Me.pnlHeader.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'lblSapa
        '
        Me.lblSapa.Location = New System.Drawing.Point(20, 15)
        Me.lblSapa.Name = "lblSapa"
        Me.lblSapa.AutoSize = True
        Me.lblSapa.TabIndex = 1
        Me.lblSapa.Text = "Halo, Admin"
        Me.lblSapa.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblSapa.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(790, 12)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(90, 32)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.UseVisualStyleBackColor = False
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'tabAdmin
        '
        Me.tabAdmin.Location = New System.Drawing.Point(0, 56)
        Me.tabAdmin.Name = "tabAdmin"
        Me.tabAdmin.Size = New System.Drawing.Size(900, 544)
        Me.tabAdmin.TabIndex = 3
        Me.tabAdmin.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'tpPesanan
        '
        Me.tpPesanan.Name = "tpPesanan"
        Me.tpPesanan.TabIndex = 4
        Me.tpPesanan.Text = "Pesanan Masuk"
        Me.tpPesanan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpPesanan.UseVisualStyleBackColor = False
        '
        'tpLayanan
        '
        Me.tpLayanan.Name = "tpLayanan"
        Me.tpLayanan.TabIndex = 5
        Me.tpLayanan.Text = "Kelola Layanan"
        Me.tpLayanan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpLayanan.UseVisualStyleBackColor = False
        '
        'tpLaporan
        '
        Me.tpLaporan.Name = "tpLaporan"
        Me.tpLaporan.TabIndex = 6
        Me.tpLaporan.Text = "Laporan"
        Me.tpLaporan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpLaporan.UseVisualStyleBackColor = False
        '
        'dgvPesanan
        '
        Me.dgvPesanan.Location = New System.Drawing.Point(20, 20)
        Me.dgvPesanan.Name = "dgvPesanan"
        Me.dgvPesanan.Size = New System.Drawing.Size(520, 470)
        Me.dgvPesanan.TabIndex = 7
        Me.dgvPesanan.AllowUserToAddRows = False
        Me.dgvPesanan.AllowUserToDeleteRows = False
        Me.dgvPesanan.ReadOnly = True
        Me.dgvPesanan.MultiSelect = False
        Me.dgvPesanan.RowHeadersVisible = False
        Me.dgvPesanan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvPesanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dgvPesanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        '
        'lblDetailCap
        '
        Me.lblDetailCap.Location = New System.Drawing.Point(560, 20)
        Me.lblDetailCap.Name = "lblDetailCap"
        Me.lblDetailCap.AutoSize = True
        Me.lblDetailCap.TabIndex = 8
        Me.lblDetailCap.Text = "Detail pesanan"
        Me.lblDetailCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblDetailCap.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        '
        'lblCustomerCap
        '
        Me.lblCustomerCap.Location = New System.Drawing.Point(560, 58)
        Me.lblCustomerCap.Name = "lblCustomerCap"
        Me.lblCustomerCap.AutoSize = True
        Me.lblCustomerCap.TabIndex = 9
        Me.lblCustomerCap.Text = "Customer"
        Me.lblCustomerCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblCustomer
        '
        Me.lblCustomer.Location = New System.Drawing.Point(680, 58)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.TabIndex = 10
        Me.lblCustomer.Text = "-"
        Me.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'lblLayananCap
        '
        Me.lblLayananCap.Location = New System.Drawing.Point(560, 84)
        Me.lblLayananCap.Name = "lblLayananCap"
        Me.lblLayananCap.AutoSize = True
        Me.lblLayananCap.TabIndex = 11
        Me.lblLayananCap.Text = "Layanan"
        Me.lblLayananCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblLayanan
        '
        Me.lblLayanan.Location = New System.Drawing.Point(680, 84)
        Me.lblLayanan.Name = "lblLayanan"
        Me.lblLayanan.AutoSize = True
        Me.lblLayanan.TabIndex = 12
        Me.lblLayanan.Text = "-"
        Me.lblLayanan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'lblBeratEstimasiCap
        '
        Me.lblBeratEstimasiCap.Location = New System.Drawing.Point(560, 110)
        Me.lblBeratEstimasiCap.Name = "lblBeratEstimasiCap"
        Me.lblBeratEstimasiCap.AutoSize = True
        Me.lblBeratEstimasiCap.TabIndex = 13
        Me.lblBeratEstimasiCap.Text = "Berat estimasi"
        Me.lblBeratEstimasiCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblBeratEstimasi
        '
        Me.lblBeratEstimasi.Location = New System.Drawing.Point(680, 110)
        Me.lblBeratEstimasi.Name = "lblBeratEstimasi"
        Me.lblBeratEstimasi.AutoSize = True
        Me.lblBeratEstimasi.TabIndex = 14
        Me.lblBeratEstimasi.Text = "-"
        Me.lblBeratEstimasi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'lblBeratAktualCap
        '
        Me.lblBeratAktualCap.Location = New System.Drawing.Point(560, 152)
        Me.lblBeratAktualCap.Name = "lblBeratAktualCap"
        Me.lblBeratAktualCap.AutoSize = True
        Me.lblBeratAktualCap.TabIndex = 15
        Me.lblBeratAktualCap.Text = "Berat aktual (kg)"
        Me.lblBeratAktualCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtBeratAktual
        '
        Me.txtBeratAktual.Location = New System.Drawing.Point(560, 174)
        Me.txtBeratAktual.Name = "txtBeratAktual"
        Me.txtBeratAktual.Size = New System.Drawing.Size(200, 23)
        Me.txtBeratAktual.TabIndex = 16
        '
        'lblTotalCap
        '
        Me.lblTotalCap.Location = New System.Drawing.Point(560, 216)
        Me.lblTotalCap.Name = "lblTotalCap"
        Me.lblTotalCap.AutoSize = True
        Me.lblTotalCap.TabIndex = 17
        Me.lblTotalCap.Text = "Total"
        Me.lblTotalCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblTotal
        '
        Me.lblTotal.Location = New System.Drawing.Point(680, 212)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.AutoSize = True
        Me.lblTotal.TabIndex = 18
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        '
        'lblStatusCap
        '
        Me.lblStatusCap.Location = New System.Drawing.Point(560, 252)
        Me.lblStatusCap.Name = "lblStatusCap"
        Me.lblStatusCap.AutoSize = True
        Me.lblStatusCap.TabIndex = 19
        Me.lblStatusCap.Text = "Ubah status"
        Me.lblStatusCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'cmbStatus
        '
        Me.cmbStatus.Location = New System.Drawing.Point(560, 274)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(200, 23)
        Me.cmbStatus.TabIndex = 20
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Menunggu Konfirmasi", "Diterima", "Dicuci", "Selesai", "Diambil"})
        '
        'btnSimpanPesanan
        '
        Me.btnSimpanPesanan.Location = New System.Drawing.Point(560, 322)
        Me.btnSimpanPesanan.Name = "btnSimpanPesanan"
        Me.btnSimpanPesanan.Size = New System.Drawing.Size(200, 38)
        Me.btnSimpanPesanan.TabIndex = 21
        Me.btnSimpanPesanan.Text = "Simpan perubahan"
        Me.btnSimpanPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanPesanan.FlatAppearance.BorderSize = 0
        Me.btnSimpanPesanan.UseVisualStyleBackColor = False
        Me.btnSimpanPesanan.BackColor = System.Drawing.Color.FromArgb(21, 94, 117)
        Me.btnSimpanPesanan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnSimpanPesanan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'dgvLayanan
        '
        Me.dgvLayanan.Location = New System.Drawing.Point(20, 20)
        Me.dgvLayanan.Name = "dgvLayanan"
        Me.dgvLayanan.Size = New System.Drawing.Size(520, 470)
        Me.dgvLayanan.TabIndex = 22
        Me.dgvLayanan.AllowUserToAddRows = False
        Me.dgvLayanan.AllowUserToDeleteRows = False
        Me.dgvLayanan.ReadOnly = True
        Me.dgvLayanan.MultiSelect = False
        Me.dgvLayanan.RowHeadersVisible = False
        Me.dgvLayanan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvLayanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.dgvLayanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLayanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        '
        'lblNamaLayananCap
        '
        Me.lblNamaLayananCap.Location = New System.Drawing.Point(560, 24)
        Me.lblNamaLayananCap.Name = "lblNamaLayananCap"
        Me.lblNamaLayananCap.AutoSize = True
        Me.lblNamaLayananCap.TabIndex = 23
        Me.lblNamaLayananCap.Text = "Nama layanan"
        Me.lblNamaLayananCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtNamaLayanan
        '
        Me.txtNamaLayanan.Location = New System.Drawing.Point(560, 46)
        Me.txtNamaLayanan.Name = "txtNamaLayanan"
        Me.txtNamaLayanan.Size = New System.Drawing.Size(260, 23)
        Me.txtNamaLayanan.TabIndex = 24
        '
        'lblHargaCap
        '
        Me.lblHargaCap.Location = New System.Drawing.Point(560, 86)
        Me.lblHargaCap.Name = "lblHargaCap"
        Me.lblHargaCap.AutoSize = True
        Me.lblHargaCap.TabIndex = 25
        Me.lblHargaCap.Text = "Harga per kg (angka)"
        Me.lblHargaCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtHarga
        '
        Me.txtHarga.Location = New System.Drawing.Point(560, 108)
        Me.txtHarga.Name = "txtHarga"
        Me.txtHarga.Size = New System.Drawing.Size(260, 23)
        Me.txtHarga.TabIndex = 26
        '
        'btnSimpanLayanan
        '
        Me.btnSimpanLayanan.Location = New System.Drawing.Point(560, 152)
        Me.btnSimpanLayanan.Name = "btnSimpanLayanan"
        Me.btnSimpanLayanan.Size = New System.Drawing.Size(260, 36)
        Me.btnSimpanLayanan.TabIndex = 27
        Me.btnSimpanLayanan.Text = "Simpan perubahan"
        Me.btnSimpanLayanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanLayanan.FlatAppearance.BorderSize = 0
        Me.btnSimpanLayanan.UseVisualStyleBackColor = False
        Me.btnSimpanLayanan.BackColor = System.Drawing.Color.FromArgb(21, 94, 117)
        Me.btnSimpanLayanan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnSimpanLayanan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanLayanan.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'btnTambahLayanan
        '
        Me.btnTambahLayanan.Location = New System.Drawing.Point(560, 196)
        Me.btnTambahLayanan.Name = "btnTambahLayanan"
        Me.btnTambahLayanan.Size = New System.Drawing.Size(260, 36)
        Me.btnTambahLayanan.TabIndex = 28
        Me.btnTambahLayanan.Text = "Tambah layanan baru"
        Me.btnTambahLayanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahLayanan.FlatAppearance.BorderSize = 1
        Me.btnTambahLayanan.UseVisualStyleBackColor = False
        Me.btnTambahLayanan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnTambahLayanan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnTambahLayanan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnTambahLayanan.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lblDariCap
        '
        Me.lblDariCap.Location = New System.Drawing.Point(20, 20)
        Me.lblDariCap.Name = "lblDariCap"
        Me.lblDariCap.AutoSize = True
        Me.lblDariCap.TabIndex = 29
        Me.lblDariCap.Text = "Dari"
        Me.lblDariCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'dtpDari
        '
        Me.dtpDari.Location = New System.Drawing.Point(20, 42)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(150, 23)
        Me.dtpDari.TabIndex = 30
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Short
        '
        'lblSampaiCap
        '
        Me.lblSampaiCap.Location = New System.Drawing.Point(190, 20)
        Me.lblSampaiCap.Name = "lblSampaiCap"
        Me.lblSampaiCap.AutoSize = True
        Me.lblSampaiCap.TabIndex = 31
        Me.lblSampaiCap.Text = "Sampai"
        Me.lblSampaiCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'dtpSampai
        '
        Me.dtpSampai.Location = New System.Drawing.Point(190, 42)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(150, 23)
        Me.dtpSampai.TabIndex = 32
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Short
        '
        'btnTampilkan
        '
        Me.btnTampilkan.Location = New System.Drawing.Point(360, 38)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Size = New System.Drawing.Size(110, 32)
        Me.btnTampilkan.TabIndex = 33
        Me.btnTampilkan.Text = "Tampilkan"
        Me.btnTampilkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTampilkan.FlatAppearance.BorderSize = 0
        Me.btnTampilkan.UseVisualStyleBackColor = False
        Me.btnTampilkan.BackColor = System.Drawing.Color.FromArgb(21, 94, 117)
        Me.btnTampilkan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnTampilkan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTampilkan.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lblJumlahCap
        '
        Me.lblJumlahCap.Location = New System.Drawing.Point(20, 94)
        Me.lblJumlahCap.Name = "lblJumlahCap"
        Me.lblJumlahCap.AutoSize = True
        Me.lblJumlahCap.TabIndex = 34
        Me.lblJumlahCap.Text = "Jumlah pesanan (Selesai / Diambil)"
        Me.lblJumlahCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblJumlah
        '
        Me.lblJumlah.Location = New System.Drawing.Point(20, 116)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.AutoSize = True
        Me.lblJumlah.TabIndex = 35
        Me.lblJumlah.Text = "0"
        Me.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblJumlah.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        '
        'lblPendapatanCap
        '
        Me.lblPendapatanCap.Location = New System.Drawing.Point(340, 94)
        Me.lblPendapatanCap.Name = "lblPendapatanCap"
        Me.lblPendapatanCap.AutoSize = True
        Me.lblPendapatanCap.TabIndex = 36
        Me.lblPendapatanCap.Text = "Total pendapatan"
        Me.lblPendapatanCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblPendapatan
        '
        Me.lblPendapatan.Location = New System.Drawing.Point(340, 116)
        Me.lblPendapatan.Name = "lblPendapatan"
        Me.lblPendapatan.AutoSize = True
        Me.lblPendapatan.TabIndex = 37
        Me.lblPendapatan.Text = "Rp 0"
        Me.lblPendapatan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPendapatan.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        '
        'dgvLaporan
        '
        Me.dgvLaporan.Location = New System.Drawing.Point(20, 175)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.Size = New System.Drawing.Size(850, 315)
        Me.dgvLaporan.TabIndex = 38
        Me.dgvLaporan.AllowUserToAddRows = False
        Me.dgvLaporan.AllowUserToDeleteRows = False
        Me.dgvLaporan.ReadOnly = True
        Me.dgvLaporan.MultiSelect = False
        Me.dgvLaporan.RowHeadersVisible = False
        Me.dgvLaporan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvLaporan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        '
        'FormAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.pnlHeader)
        Me.pnlHeader.Controls.Add(Me.lblSapa)
        Me.pnlHeader.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.tabAdmin)
        Me.tabAdmin.Controls.Add(Me.tpPesanan)
        Me.tabAdmin.Controls.Add(Me.tpLayanan)
        Me.tabAdmin.Controls.Add(Me.tpLaporan)
        Me.tpPesanan.Controls.Add(Me.dgvPesanan)
        Me.tpPesanan.Controls.Add(Me.lblDetailCap)
        Me.tpPesanan.Controls.Add(Me.lblCustomerCap)
        Me.tpPesanan.Controls.Add(Me.lblCustomer)
        Me.tpPesanan.Controls.Add(Me.lblLayananCap)
        Me.tpPesanan.Controls.Add(Me.lblLayanan)
        Me.tpPesanan.Controls.Add(Me.lblBeratEstimasiCap)
        Me.tpPesanan.Controls.Add(Me.lblBeratEstimasi)
        Me.tpPesanan.Controls.Add(Me.lblBeratAktualCap)
        Me.tpPesanan.Controls.Add(Me.txtBeratAktual)
        Me.tpPesanan.Controls.Add(Me.lblTotalCap)
        Me.tpPesanan.Controls.Add(Me.lblTotal)
        Me.tpPesanan.Controls.Add(Me.lblStatusCap)
        Me.tpPesanan.Controls.Add(Me.cmbStatus)
        Me.tpPesanan.Controls.Add(Me.btnSimpanPesanan)
        Me.tpLayanan.Controls.Add(Me.dgvLayanan)
        Me.tpLayanan.Controls.Add(Me.lblNamaLayananCap)
        Me.tpLayanan.Controls.Add(Me.txtNamaLayanan)
        Me.tpLayanan.Controls.Add(Me.lblHargaCap)
        Me.tpLayanan.Controls.Add(Me.txtHarga)
        Me.tpLayanan.Controls.Add(Me.btnSimpanLayanan)
        Me.tpLayanan.Controls.Add(Me.btnTambahLayanan)
        Me.tpLaporan.Controls.Add(Me.lblDariCap)
        Me.tpLaporan.Controls.Add(Me.dtpDari)
        Me.tpLaporan.Controls.Add(Me.lblSampaiCap)
        Me.tpLaporan.Controls.Add(Me.dtpSampai)
        Me.tpLaporan.Controls.Add(Me.btnTampilkan)
        Me.tpLaporan.Controls.Add(Me.lblJumlahCap)
        Me.tpLaporan.Controls.Add(Me.lblJumlah)
        Me.tpLaporan.Controls.Add(Me.lblPendapatanCap)
        Me.tpLaporan.Controls.Add(Me.lblPendapatan)
        Me.tpLaporan.Controls.Add(Me.dgvLaporan)
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.MinimumSize = New System.Drawing.Size(916, 639)
        Me.Name = "FormAdmin"
        Me.Text = "LaundryKu - Admin"
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvLayanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblSapa As System.Windows.Forms.Label
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents tabAdmin As System.Windows.Forms.TabControl
    Friend WithEvents tpPesanan As System.Windows.Forms.TabPage
    Friend WithEvents tpLayanan As System.Windows.Forms.TabPage
    Friend WithEvents tpLaporan As System.Windows.Forms.TabPage
    Friend WithEvents dgvPesanan As System.Windows.Forms.DataGridView
    Friend WithEvents lblDetailCap As System.Windows.Forms.Label
    Friend WithEvents lblCustomerCap As System.Windows.Forms.Label
    Friend WithEvents lblCustomer As System.Windows.Forms.Label
    Friend WithEvents lblLayananCap As System.Windows.Forms.Label
    Friend WithEvents lblLayanan As System.Windows.Forms.Label
    Friend WithEvents lblBeratEstimasiCap As System.Windows.Forms.Label
    Friend WithEvents lblBeratEstimasi As System.Windows.Forms.Label
    Friend WithEvents lblBeratAktualCap As System.Windows.Forms.Label
    Friend WithEvents txtBeratAktual As System.Windows.Forms.TextBox
    Friend WithEvents lblTotalCap As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents lblStatusCap As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents btnSimpanPesanan As System.Windows.Forms.Button
    Friend WithEvents dgvLayanan As System.Windows.Forms.DataGridView
    Friend WithEvents lblNamaLayananCap As System.Windows.Forms.Label
    Friend WithEvents txtNamaLayanan As System.Windows.Forms.TextBox
    Friend WithEvents lblHargaCap As System.Windows.Forms.Label
    Friend WithEvents txtHarga As System.Windows.Forms.TextBox
    Friend WithEvents btnSimpanLayanan As System.Windows.Forms.Button
    Friend WithEvents btnTambahLayanan As System.Windows.Forms.Button
    Friend WithEvents lblDariCap As System.Windows.Forms.Label
    Friend WithEvents dtpDari As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampaiCap As System.Windows.Forms.Label
    Friend WithEvents dtpSampai As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnTampilkan As System.Windows.Forms.Button
    Friend WithEvents lblJumlahCap As System.Windows.Forms.Label
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents lblPendapatanCap As System.Windows.Forms.Label
    Friend WithEvents lblPendapatan As System.Windows.Forms.Label
    Friend WithEvents dgvLaporan As System.Windows.Forms.DataGridView

End Class
