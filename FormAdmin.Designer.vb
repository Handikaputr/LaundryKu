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
        Dim gayaHeader As New System.Windows.Forms.DataGridViewCellStyle()
        Dim gayaSel As New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.btnMenu1 = New System.Windows.Forms.Button()
        Me.btnMenu2 = New System.Windows.Forms.Button()
        Me.btnMenu3 = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblHalaman = New System.Windows.Forms.Label()
        Me.lblSapa = New System.Windows.Forms.Label()
        Me.tabAdmin = New System.Windows.Forms.TabControl()
        Me.tpPesanan = New System.Windows.Forms.TabPage()
        Me.pnlPesanan = New System.Windows.Forms.Panel()
        Me.dgvPesanan = New System.Windows.Forms.DataGridView()
        Me.pnlDetail = New System.Windows.Forms.Panel()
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
        Me.tpLayanan = New System.Windows.Forms.TabPage()
        Me.pnlLayanan = New System.Windows.Forms.Panel()
        Me.dgvLayanan = New System.Windows.Forms.DataGridView()
        Me.pnlEditLayanan = New System.Windows.Forms.Panel()
        Me.lblEditCap = New System.Windows.Forms.Label()
        Me.lblNamaLayananCap = New System.Windows.Forms.Label()
        Me.txtNamaLayanan = New System.Windows.Forms.TextBox()
        Me.lblHargaCap = New System.Windows.Forms.Label()
        Me.txtHarga = New System.Windows.Forms.TextBox()
        Me.btnSimpanLayanan = New System.Windows.Forms.Button()
        Me.btnTambahLayanan = New System.Windows.Forms.Button()
        Me.tpLaporan = New System.Windows.Forms.TabPage()
        Me.pnlFilter = New System.Windows.Forms.Panel()
        Me.lblDariCap = New System.Windows.Forms.Label()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.lblSampaiCap = New System.Windows.Forms.Label()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.pnlJumlah = New System.Windows.Forms.Panel()
        Me.lblJumlahCap = New System.Windows.Forms.Label()
        Me.lblJumlah = New System.Windows.Forms.Label()
        Me.pnlPendapatan = New System.Windows.Forms.Panel()
        Me.lblPendapatanCap = New System.Windows.Forms.Label()
        Me.lblPendapatan = New System.Windows.Forms.Label()
        Me.pnlTabelLaporan = New System.Windows.Forms.Panel()
        Me.dgvLaporan = New System.Windows.Forms.DataGridView()
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvLayanan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnMenu4 = New System.Windows.Forms.Button()
        Me.tpMember = New System.Windows.Forms.TabPage()
        Me.pnlMember = New System.Windows.Forms.Panel()
        Me.dgvMember = New System.Windows.Forms.DataGridView()
        Me.pnlDetailMember = New System.Windows.Forms.Panel()
        Me.lblMemberCap = New System.Windows.Forms.Label()
        Me.lblNamaMember = New System.Windows.Forms.Label()
        Me.lblInfoMember = New System.Windows.Forms.Label()
        Me.btnStatusMember = New System.Windows.Forms.Button()
        CType(Me.dgvMember, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btnStatusLayanan = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        gayaHeader.BackColor = System.Drawing.Color.FromArgb(236, 243, 248)
        gayaHeader.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        gayaHeader.SelectionBackColor = System.Drawing.Color.FromArgb(236, 243, 248)
        gayaHeader.SelectionForeColor = System.Drawing.Color.FromArgb(51, 65, 85)
        gayaHeader.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        gayaHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        gayaHeader.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        gayaSel.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        gayaSel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        gayaSel.SelectionBackColor = System.Drawing.Color.FromArgb(224, 242, 254)
        gayaSel.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        gayaSel.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        gayaSel.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(210, 620)
        Me.pnlSidebar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.pnlSidebar.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.Location = New System.Drawing.Point(22, 24)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.AutoSize = True
        Me.lblBrand.Text = "ZuLaundry"
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.TabIndex = 1
        '
        'btnMenu1
        '
        Me.btnMenu1.Location = New System.Drawing.Point(0, 92)
        Me.btnMenu1.Name = "btnMenu1"
        Me.btnMenu1.Size = New System.Drawing.Size(210, 44)
        Me.btnMenu1.Text = "Pesanan Masuk"
        Me.btnMenu1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenu1.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenu1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenu1.FlatAppearance.BorderSize = 0
        Me.btnMenu1.UseVisualStyleBackColor = False
        Me.btnMenu1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenu1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenu1.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnMenu1.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.btnMenu1.TabIndex = 2
        '
        'btnMenu2
        '
        Me.btnMenu2.Location = New System.Drawing.Point(0, 140)
        Me.btnMenu2.Name = "btnMenu2"
        Me.btnMenu2.Size = New System.Drawing.Size(210, 44)
        Me.btnMenu2.Text = "Kelola Layanan"
        Me.btnMenu2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenu2.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenu2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenu2.FlatAppearance.BorderSize = 0
        Me.btnMenu2.UseVisualStyleBackColor = False
        Me.btnMenu2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenu2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenu2.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnMenu2.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.btnMenu2.TabIndex = 3
        '
        'btnMenu3
        '
        Me.btnMenu3.Location = New System.Drawing.Point(0, 188)
        Me.btnMenu3.Name = "btnMenu3"
        Me.btnMenu3.Size = New System.Drawing.Size(210, 44)
        Me.btnMenu3.Text = "Laporan"
        Me.btnMenu3.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenu3.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenu3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenu3.FlatAppearance.BorderSize = 0
        Me.btnMenu3.UseVisualStyleBackColor = False
        Me.btnMenu3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenu3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenu3.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnMenu3.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.btnMenu3.TabIndex = 4
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(20, 560)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(170, 38)
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 1
        Me.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(51, 78, 100)
        Me.btnLogout.UseVisualStyleBackColor = False
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.btnLogout.TabIndex = 5
        '
        'pnlHeader
        '
        Me.pnlHeader.Location = New System.Drawing.Point(210, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(950, 72)
        Me.pnlHeader.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlHeader.TabIndex = 6
        '
        'lblHalaman
        '
        Me.lblHalaman.Location = New System.Drawing.Point(20, 19)
        Me.lblHalaman.Name = "lblHalaman"
        Me.lblHalaman.AutoSize = True
        Me.lblHalaman.Text = "Pesanan Masuk"
        Me.lblHalaman.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblHalaman.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblHalaman.TabIndex = 7
        '
        'lblSapa
        '
        Me.lblSapa.Location = New System.Drawing.Point(630, 24)
        Me.lblSapa.Name = "lblSapa"
        Me.lblSapa.AutoSize = False
        Me.lblSapa.Size = New System.Drawing.Size(300, 24)
        Me.lblSapa.Text = "Halo, Admin"
        Me.lblSapa.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSapa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblSapa.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSapa.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSapa.TabIndex = 8
        '
        'tabAdmin
        '
        Me.tabAdmin.Location = New System.Drawing.Point(210, 72)
        Me.tabAdmin.Name = "tabAdmin"
        Me.tabAdmin.Size = New System.Drawing.Size(950, 548)
        Me.tabAdmin.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabAdmin.Appearance = System.Windows.Forms.TabAppearance.FlatButtons
        Me.tabAdmin.ItemSize = New System.Drawing.Size(0, 1)
        Me.tabAdmin.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.tabAdmin.TabStop = False
        Me.tabAdmin.TabIndex = 9
        '
        'tpPesanan
        '
        Me.tpPesanan.Location = New System.Drawing.Point(4, 5)
        Me.tpPesanan.Name = "tpPesanan"
        Me.tpPesanan.Size = New System.Drawing.Size(942, 539)
        Me.tpPesanan.Text = "Pesanan Masuk"
        Me.tpPesanan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpPesanan.UseVisualStyleBackColor = False
        Me.tpPesanan.TabIndex = 10
        '
        'pnlPesanan
        '
        Me.pnlPesanan.Location = New System.Drawing.Point(16, 16)
        Me.pnlPesanan.Name = "pnlPesanan"
        Me.pnlPesanan.Size = New System.Drawing.Size(600, 507)
        Me.pnlPesanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlPesanan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlPesanan.TabIndex = 11
        '
        'dgvPesanan
        '
        Me.dgvPesanan.Location = New System.Drawing.Point(8, 8)
        Me.dgvPesanan.Name = "dgvPesanan"
        Me.dgvPesanan.Size = New System.Drawing.Size(584, 491)
        Me.dgvPesanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPesanan.AllowUserToAddRows = False
        Me.dgvPesanan.AllowUserToDeleteRows = False
        Me.dgvPesanan.AllowUserToResizeRows = False
        Me.dgvPesanan.MultiSelect = False
        Me.dgvPesanan.RowHeadersVisible = False
        Me.dgvPesanan.EnableHeadersVisualStyles = False
        Me.dgvPesanan.ReadOnly = True
        Me.dgvPesanan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvPesanan.GridColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.dgvPesanan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvPesanan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvPesanan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvPesanan.ColumnHeadersHeight = 40
        Me.dgvPesanan.RowTemplate.Height = 36
        Me.dgvPesanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPesanan.ColumnHeadersDefaultCellStyle = gayaHeader
        Me.dgvPesanan.DefaultCellStyle = gayaSel
        Me.dgvPesanan.TabIndex = 12
        '
        'pnlDetail
        '
        Me.pnlDetail.Location = New System.Drawing.Point(632, 16)
        Me.pnlDetail.Name = "pnlDetail"
        Me.pnlDetail.Size = New System.Drawing.Size(290, 507)
        Me.pnlDetail.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlDetail.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlDetail.TabIndex = 13
        '
        'lblDetailCap
        '
        Me.lblDetailCap.Location = New System.Drawing.Point(20, 18)
        Me.lblDetailCap.Name = "lblDetailCap"
        Me.lblDetailCap.AutoSize = True
        Me.lblDetailCap.Text = "Detail pesanan"
        Me.lblDetailCap.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblDetailCap.TabIndex = 14
        '
        'lblCustomerCap
        '
        Me.lblCustomerCap.Location = New System.Drawing.Point(20, 56)
        Me.lblCustomerCap.Name = "lblCustomerCap"
        Me.lblCustomerCap.AutoSize = True
        Me.lblCustomerCap.Text = "Customer"
        Me.lblCustomerCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblCustomerCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblCustomerCap.TabIndex = 15
        '
        'lblCustomer
        '
        Me.lblCustomer.Location = New System.Drawing.Point(130, 56)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.AutoSize = False
        Me.lblCustomer.Size = New System.Drawing.Size(145, 20)
        Me.lblCustomer.Text = "-"
        Me.lblCustomer.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCustomer.TabIndex = 16
        '
        'lblLayananCap
        '
        Me.lblLayananCap.Location = New System.Drawing.Point(20, 84)
        Me.lblLayananCap.Name = "lblLayananCap"
        Me.lblLayananCap.AutoSize = True
        Me.lblLayananCap.Text = "Layanan"
        Me.lblLayananCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblLayananCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblLayananCap.TabIndex = 17
        '
        'lblLayanan
        '
        Me.lblLayanan.Location = New System.Drawing.Point(130, 84)
        Me.lblLayanan.Name = "lblLayanan"
        Me.lblLayanan.AutoSize = False
        Me.lblLayanan.Size = New System.Drawing.Size(145, 20)
        Me.lblLayanan.Text = "-"
        Me.lblLayanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblLayanan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblLayanan.TabIndex = 18
        '
        'lblBeratEstimasiCap
        '
        Me.lblBeratEstimasiCap.Location = New System.Drawing.Point(20, 112)
        Me.lblBeratEstimasiCap.Name = "lblBeratEstimasiCap"
        Me.lblBeratEstimasiCap.AutoSize = True
        Me.lblBeratEstimasiCap.Text = "Berat estimasi"
        Me.lblBeratEstimasiCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBeratEstimasiCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblBeratEstimasiCap.TabIndex = 19
        '
        'lblBeratEstimasi
        '
        Me.lblBeratEstimasi.Location = New System.Drawing.Point(130, 112)
        Me.lblBeratEstimasi.Name = "lblBeratEstimasi"
        Me.lblBeratEstimasi.AutoSize = False
        Me.lblBeratEstimasi.Size = New System.Drawing.Size(145, 20)
        Me.lblBeratEstimasi.Text = "-"
        Me.lblBeratEstimasi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblBeratEstimasi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblBeratEstimasi.TabIndex = 20
        '
        'lblBeratAktualCap
        '
        Me.lblBeratAktualCap.Location = New System.Drawing.Point(20, 152)
        Me.lblBeratAktualCap.Name = "lblBeratAktualCap"
        Me.lblBeratAktualCap.AutoSize = True
        Me.lblBeratAktualCap.Text = "Berat aktual (kg)"
        Me.lblBeratAktualCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBeratAktualCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblBeratAktualCap.TabIndex = 21
        '
        'txtBeratAktual
        '
        Me.txtBeratAktual.Location = New System.Drawing.Point(20, 176)
        Me.txtBeratAktual.Name = "txtBeratAktual"
        Me.txtBeratAktual.Size = New System.Drawing.Size(250, 27)
        Me.txtBeratAktual.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtBeratAktual.TabIndex = 22
        '
        'lblTotalCap
        '
        Me.lblTotalCap.Location = New System.Drawing.Point(20, 222)
        Me.lblTotalCap.Name = "lblTotalCap"
        Me.lblTotalCap.AutoSize = True
        Me.lblTotalCap.Text = "Total"
        Me.lblTotalCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblTotalCap.TabIndex = 23
        '
        'lblTotal
        '
        Me.lblTotal.Location = New System.Drawing.Point(16, 242)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Text = "Rp 0"
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.lblTotal.TabIndex = 24
        '
        'lblStatusCap
        '
        Me.lblStatusCap.Location = New System.Drawing.Point(20, 292)
        Me.lblStatusCap.Name = "lblStatusCap"
        Me.lblStatusCap.AutoSize = True
        Me.lblStatusCap.Text = "Ubah status"
        Me.lblStatusCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblStatusCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblStatusCap.TabIndex = 25
        '
        'cmbStatus
        '
        Me.cmbStatus.Location = New System.Drawing.Point(20, 316)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(250, 28)
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Menunggu Konfirmasi", "Diterima", "Dicuci", "Selesai", "Diambil"})
        Me.cmbStatus.TabIndex = 26
        '
        'btnSimpanPesanan
        '
        Me.btnSimpanPesanan.Location = New System.Drawing.Point(20, 368)
        Me.btnSimpanPesanan.Name = "btnSimpanPesanan"
        Me.btnSimpanPesanan.Size = New System.Drawing.Size(250, 42)
        Me.btnSimpanPesanan.Text = "Simpan perubahan"
        Me.btnSimpanPesanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanPesanan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnSimpanPesanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanPesanan.FlatAppearance.BorderSize = 0
        Me.btnSimpanPesanan.UseVisualStyleBackColor = False
        Me.btnSimpanPesanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanPesanan.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnSimpanPesanan.TabIndex = 27
        '
        'tpLayanan
        '
        Me.tpLayanan.Location = New System.Drawing.Point(4, 5)
        Me.tpLayanan.Name = "tpLayanan"
        Me.tpLayanan.Size = New System.Drawing.Size(942, 539)
        Me.tpLayanan.Text = "Kelola Layanan"
        Me.tpLayanan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpLayanan.UseVisualStyleBackColor = False
        Me.tpLayanan.TabIndex = 28
        '
        'pnlLayanan
        '
        Me.pnlLayanan.Location = New System.Drawing.Point(16, 16)
        Me.pnlLayanan.Name = "pnlLayanan"
        Me.pnlLayanan.Size = New System.Drawing.Size(600, 507)
        Me.pnlLayanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlLayanan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlLayanan.TabIndex = 29
        '
        'dgvLayanan
        '
        Me.dgvLayanan.Location = New System.Drawing.Point(8, 8)
        Me.dgvLayanan.Name = "dgvLayanan"
        Me.dgvLayanan.Size = New System.Drawing.Size(584, 491)
        Me.dgvLayanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLayanan.AllowUserToAddRows = False
        Me.dgvLayanan.AllowUserToDeleteRows = False
        Me.dgvLayanan.AllowUserToResizeRows = False
        Me.dgvLayanan.MultiSelect = False
        Me.dgvLayanan.RowHeadersVisible = False
        Me.dgvLayanan.EnableHeadersVisualStyles = False
        Me.dgvLayanan.ReadOnly = True
        Me.dgvLayanan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvLayanan.GridColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.dgvLayanan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLayanan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLayanan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvLayanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvLayanan.ColumnHeadersHeight = 40
        Me.dgvLayanan.RowTemplate.Height = 36
        Me.dgvLayanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLayanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLayanan.ColumnHeadersDefaultCellStyle = gayaHeader
        Me.dgvLayanan.DefaultCellStyle = gayaSel
        Me.dgvLayanan.TabIndex = 30
        '
        'pnlEditLayanan
        '
        Me.pnlEditLayanan.Location = New System.Drawing.Point(632, 16)
        Me.pnlEditLayanan.Name = "pnlEditLayanan"
        Me.pnlEditLayanan.Size = New System.Drawing.Size(290, 507)
        Me.pnlEditLayanan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlEditLayanan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlEditLayanan.TabIndex = 31
        '
        'lblEditCap
        '
        Me.lblEditCap.Location = New System.Drawing.Point(20, 18)
        Me.lblEditCap.Name = "lblEditCap"
        Me.lblEditCap.AutoSize = True
        Me.lblEditCap.Text = "Data layanan"
        Me.lblEditCap.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblEditCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblEditCap.TabIndex = 32
        '
        'lblNamaLayananCap
        '
        Me.lblNamaLayananCap.Location = New System.Drawing.Point(20, 56)
        Me.lblNamaLayananCap.Name = "lblNamaLayananCap"
        Me.lblNamaLayananCap.AutoSize = True
        Me.lblNamaLayananCap.Text = "Nama layanan"
        Me.lblNamaLayananCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNamaLayananCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblNamaLayananCap.TabIndex = 33
        '
        'txtNamaLayanan
        '
        Me.txtNamaLayanan.Location = New System.Drawing.Point(20, 80)
        Me.txtNamaLayanan.Name = "txtNamaLayanan"
        Me.txtNamaLayanan.Size = New System.Drawing.Size(250, 27)
        Me.txtNamaLayanan.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtNamaLayanan.TabIndex = 34
        '
        'lblHargaCap
        '
        Me.lblHargaCap.Location = New System.Drawing.Point(20, 124)
        Me.lblHargaCap.Name = "lblHargaCap"
        Me.lblHargaCap.AutoSize = True
        Me.lblHargaCap.Text = "Harga per kg (angka)"
        Me.lblHargaCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblHargaCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblHargaCap.TabIndex = 35
        '
        'txtHarga
        '
        Me.txtHarga.Location = New System.Drawing.Point(20, 148)
        Me.txtHarga.Name = "txtHarga"
        Me.txtHarga.Size = New System.Drawing.Size(250, 27)
        Me.txtHarga.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtHarga.TabIndex = 36
        '
        'btnSimpanLayanan
        '
        Me.btnSimpanLayanan.Location = New System.Drawing.Point(20, 200)
        Me.btnSimpanLayanan.Name = "btnSimpanLayanan"
        Me.btnSimpanLayanan.Size = New System.Drawing.Size(250, 42)
        Me.btnSimpanLayanan.Text = "Simpan perubahan"
        Me.btnSimpanLayanan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanLayanan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnSimpanLayanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanLayanan.FlatAppearance.BorderSize = 0
        Me.btnSimpanLayanan.UseVisualStyleBackColor = False
        Me.btnSimpanLayanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanLayanan.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnSimpanLayanan.TabIndex = 37
        '
        'btnTambahLayanan
        '
        Me.btnTambahLayanan.Location = New System.Drawing.Point(20, 252)
        Me.btnTambahLayanan.Name = "btnTambahLayanan"
        Me.btnTambahLayanan.Size = New System.Drawing.Size(250, 42)
        Me.btnTambahLayanan.Text = "Tambah layanan baru"
        Me.btnTambahLayanan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnTambahLayanan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnTambahLayanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahLayanan.FlatAppearance.BorderSize = 1
        Me.btnTambahLayanan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnTambahLayanan.UseVisualStyleBackColor = False
        Me.btnTambahLayanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahLayanan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnTambahLayanan.TabIndex = 38
        '
        'tpLaporan
        '
        Me.tpLaporan.Location = New System.Drawing.Point(4, 5)
        Me.tpLaporan.Name = "tpLaporan"
        Me.tpLaporan.Size = New System.Drawing.Size(942, 539)
        Me.tpLaporan.Text = "Laporan"
        Me.tpLaporan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpLaporan.UseVisualStyleBackColor = False
        Me.tpLaporan.TabIndex = 39
        '
        'pnlFilter
        '
        Me.pnlFilter.Location = New System.Drawing.Point(16, 16)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.Size = New System.Drawing.Size(910, 80)
        Me.pnlFilter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFilter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlFilter.TabIndex = 40
        '
        'lblDariCap
        '
        Me.lblDariCap.Location = New System.Drawing.Point(20, 12)
        Me.lblDariCap.Name = "lblDariCap"
        Me.lblDariCap.AutoSize = True
        Me.lblDariCap.Text = "Dari"
        Me.lblDariCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDariCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblDariCap.TabIndex = 41
        '
        'dtpDari
        '
        Me.dtpDari.Location = New System.Drawing.Point(20, 36)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(170, 27)
        Me.dtpDari.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDari.TabIndex = 42
        '
        'lblSampaiCap
        '
        Me.lblSampaiCap.Location = New System.Drawing.Point(210, 12)
        Me.lblSampaiCap.Name = "lblSampaiCap"
        Me.lblSampaiCap.AutoSize = True
        Me.lblSampaiCap.Text = "Sampai"
        Me.lblSampaiCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSampaiCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblSampaiCap.TabIndex = 43
        '
        'dtpSampai
        '
        Me.dtpSampai.Location = New System.Drawing.Point(210, 36)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(170, 27)
        Me.dtpSampai.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpSampai.TabIndex = 44
        '
        'btnTampilkan
        '
        Me.btnTampilkan.Location = New System.Drawing.Point(400, 33)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Size = New System.Drawing.Size(130, 34)
        Me.btnTampilkan.Text = "Tampilkan"
        Me.btnTampilkan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnTampilkan.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnTampilkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTampilkan.FlatAppearance.BorderSize = 0
        Me.btnTampilkan.UseVisualStyleBackColor = False
        Me.btnTampilkan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTampilkan.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnTampilkan.TabIndex = 45
        '
        'pnlJumlah
        '
        Me.pnlJumlah.Location = New System.Drawing.Point(16, 108)
        Me.pnlJumlah.Name = "pnlJumlah"
        Me.pnlJumlah.Size = New System.Drawing.Size(447, 92)
        Me.pnlJumlah.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlJumlah.TabIndex = 46
        '
        'lblJumlahCap
        '
        Me.lblJumlahCap.Location = New System.Drawing.Point(20, 14)
        Me.lblJumlahCap.Name = "lblJumlahCap"
        Me.lblJumlahCap.AutoSize = True
        Me.lblJumlahCap.Text = "Jumlah pesanan (Selesai / Diambil)"
        Me.lblJumlahCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblJumlahCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblJumlahCap.TabIndex = 47
        '
        'lblJumlah
        '
        Me.lblJumlah.Location = New System.Drawing.Point(16, 38)
        Me.lblJumlah.Name = "lblJumlah"
        Me.lblJumlah.AutoSize = True
        Me.lblJumlah.Text = "0"
        Me.lblJumlah.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlah.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblJumlah.TabIndex = 48
        '
        'pnlPendapatan
        '
        Me.pnlPendapatan.Location = New System.Drawing.Point(479, 108)
        Me.pnlPendapatan.Name = "pnlPendapatan"
        Me.pnlPendapatan.Size = New System.Drawing.Size(447, 92)
        Me.pnlPendapatan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlPendapatan.TabIndex = 49
        '
        'lblPendapatanCap
        '
        Me.lblPendapatanCap.Location = New System.Drawing.Point(20, 14)
        Me.lblPendapatanCap.Name = "lblPendapatanCap"
        Me.lblPendapatanCap.AutoSize = True
        Me.lblPendapatanCap.Text = "Total pendapatan"
        Me.lblPendapatanCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPendapatanCap.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblPendapatanCap.TabIndex = 50
        '
        'lblPendapatan
        '
        Me.lblPendapatan.Location = New System.Drawing.Point(16, 38)
        Me.lblPendapatan.Name = "lblPendapatan"
        Me.lblPendapatan.AutoSize = True
        Me.lblPendapatan.Text = "Rp 0"
        Me.lblPendapatan.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblPendapatan.ForeColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.lblPendapatan.TabIndex = 51
        '
        'pnlTabelLaporan
        '
        Me.pnlTabelLaporan.Location = New System.Drawing.Point(16, 212)
        Me.pnlTabelLaporan.Name = "pnlTabelLaporan"
        Me.pnlTabelLaporan.Size = New System.Drawing.Size(910, 311)
        Me.pnlTabelLaporan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlTabelLaporan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlTabelLaporan.TabIndex = 52
        '
        'dgvLaporan
        '
        Me.dgvLaporan.Location = New System.Drawing.Point(8, 8)
        Me.dgvLaporan.Name = "dgvLaporan"
        Me.dgvLaporan.Size = New System.Drawing.Size(894, 295)
        Me.dgvLaporan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporan.AllowUserToAddRows = False
        Me.dgvLaporan.AllowUserToDeleteRows = False
        Me.dgvLaporan.AllowUserToResizeRows = False
        Me.dgvLaporan.MultiSelect = False
        Me.dgvLaporan.RowHeadersVisible = False
        Me.dgvLaporan.EnableHeadersVisualStyles = False
        Me.dgvLaporan.ReadOnly = True
        Me.dgvLaporan.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvLaporan.GridColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.dgvLaporan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLaporan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLaporan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvLaporan.ColumnHeadersHeight = 40
        Me.dgvLaporan.RowTemplate.Height = 36
        Me.dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporan.ColumnHeadersDefaultCellStyle = gayaHeader
        Me.dgvLaporan.DefaultCellStyle = gayaSel
        Me.dgvLaporan.TabIndex = 53
        '
        'btnMenu4
        '
        Me.btnMenu4.Name = "btnMenu4"
        Me.btnMenu4.Size = New System.Drawing.Size(210, 44)
        Me.btnMenu4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnMenu4.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnMenu4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenu4.FlatAppearance.BorderSize = 0
        Me.btnMenu4.UseVisualStyleBackColor = False
        Me.btnMenu4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenu4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenu4.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.btnMenu4.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.btnMenu4.TabIndex = 4
        Me.btnMenu4.Location = New System.Drawing.Point(0, 236)
        Me.btnMenu4.Text = "Daftar Member"
        '
        'tpMember
        '
        Me.tpMember.Location = New System.Drawing.Point(4, 5)
        Me.tpMember.Name = "tpMember"
        Me.tpMember.Size = New System.Drawing.Size(942, 539)
        Me.tpMember.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpMember.UseVisualStyleBackColor = False
        Me.tpMember.TabIndex = 28
        Me.tpMember.Text = "Daftar Member"
        '
        'pnlMember
        '
        Me.pnlMember.Location = New System.Drawing.Point(16, 16)
        Me.pnlMember.Name = "pnlMember"
        Me.pnlMember.Size = New System.Drawing.Size(600, 507)
        Me.pnlMember.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlMember.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlMember.TabIndex = 29
        '
        'dgvMember
        '
        Me.dgvMember.Location = New System.Drawing.Point(8, 8)
        Me.dgvMember.Name = "dgvMember"
        Me.dgvMember.Size = New System.Drawing.Size(584, 491)
        Me.dgvMember.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvMember.AllowUserToAddRows = False
        Me.dgvMember.AllowUserToDeleteRows = False
        Me.dgvMember.AllowUserToResizeRows = False
        Me.dgvMember.MultiSelect = False
        Me.dgvMember.RowHeadersVisible = False
        Me.dgvMember.EnableHeadersVisualStyles = False
        Me.dgvMember.ReadOnly = True
        Me.dgvMember.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvMember.GridColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.dgvMember.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvMember.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvMember.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvMember.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvMember.ColumnHeadersHeight = 40
        Me.dgvMember.RowTemplate.Height = 36
        Me.dgvMember.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMember.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMember.ColumnHeadersDefaultCellStyle = gayaHeader
        Me.dgvMember.DefaultCellStyle = gayaSel
        Me.dgvMember.TabIndex = 30
        '
        'pnlDetailMember
        '
        Me.pnlDetailMember.Location = New System.Drawing.Point(632, 16)
        Me.pnlDetailMember.Name = "pnlDetailMember"
        Me.pnlDetailMember.Size = New System.Drawing.Size(290, 507)
        Me.pnlDetailMember.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlDetailMember.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlDetailMember.TabIndex = 31
        '
        'lblMemberCap
        '
        Me.lblMemberCap.Location = New System.Drawing.Point(20, 18)
        Me.lblMemberCap.Name = "lblMemberCap"
        Me.lblMemberCap.AutoSize = True
        Me.lblMemberCap.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblMemberCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblMemberCap.TabIndex = 32
        Me.lblMemberCap.Text = "Data member"
        '
        'lblNamaMember
        '
        Me.lblNamaMember.Location = New System.Drawing.Point(20, 56)
        Me.lblNamaMember.Name = "lblNamaMember"
        Me.lblNamaMember.AutoSize = True
        Me.lblNamaMember.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNamaMember.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblNamaMember.TabIndex = 33
        Me.lblNamaMember.Text = "-"
        '
        'lblInfoMember
        '
        Me.lblInfoMember.Name = "lblInfoMember"
        Me.lblInfoMember.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblInfoMember.TabIndex = 33
        Me.lblInfoMember.Location = New System.Drawing.Point(20, 114)
        Me.lblInfoMember.AutoSize = False
        Me.lblInfoMember.Size = New System.Drawing.Size(250, 60)
        Me.lblInfoMember.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblInfoMember.Text = "Member nonaktif tidak bisa login. Riwayat pesanannya tetap tersimpan."
        '
        'btnStatusMember
        '
        Me.btnStatusMember.Name = "btnStatusMember"
        Me.btnStatusMember.Size = New System.Drawing.Size(250, 42)
        Me.btnStatusMember.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnStatusMember.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnStatusMember.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStatusMember.FlatAppearance.BorderSize = 0
        Me.btnStatusMember.UseVisualStyleBackColor = False
        Me.btnStatusMember.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStatusMember.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnStatusMember.TabIndex = 37
        Me.btnStatusMember.Location = New System.Drawing.Point(20, 188)
        Me.btnStatusMember.Text = "Nonaktifkan"
        '
        'btnStatusLayanan
        '
        Me.btnStatusLayanan.Location = New System.Drawing.Point(20, 304)
        Me.btnStatusLayanan.Name = "btnStatusLayanan"
        Me.btnStatusLayanan.Size = New System.Drawing.Size(250, 42)
        Me.btnStatusLayanan.Text = "Nonaktifkan layanan"
        Me.btnStatusLayanan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnStatusLayanan.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnStatusLayanan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStatusLayanan.FlatAppearance.BorderSize = 1
        Me.btnStatusLayanan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnStatusLayanan.UseVisualStyleBackColor = False
        Me.btnStatusLayanan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnStatusLayanan.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnStatusLayanan.TabIndex = 38
        '
        'FormAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1160, 620)
        Me.pnlEditLayanan.Controls.Add(Me.btnStatusLayanan)
        Me.pnlMember.Controls.Add(Me.dgvMember)
        Me.pnlDetailMember.Controls.Add(Me.lblMemberCap)
        Me.pnlDetailMember.Controls.Add(Me.lblNamaMember)
        Me.pnlDetailMember.Controls.Add(Me.lblInfoMember)
        Me.pnlDetailMember.Controls.Add(Me.btnStatusMember)
        Me.tpMember.Controls.Add(Me.pnlMember)
        Me.tpMember.Controls.Add(Me.pnlDetailMember)
        Me.pnlSidebar.Controls.Add(Me.btnMenu4)
        Me.pnlSidebar.Controls.Add(Me.lblBrand)
        Me.pnlSidebar.Controls.Add(Me.btnMenu1)
        Me.pnlSidebar.Controls.Add(Me.btnMenu2)
        Me.pnlSidebar.Controls.Add(Me.btnMenu3)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlHeader.Controls.Add(Me.lblHalaman)
        Me.pnlHeader.Controls.Add(Me.lblSapa)
        Me.pnlPesanan.Controls.Add(Me.dgvPesanan)
        Me.pnlDetail.Controls.Add(Me.lblDetailCap)
        Me.pnlDetail.Controls.Add(Me.lblCustomerCap)
        Me.pnlDetail.Controls.Add(Me.lblCustomer)
        Me.pnlDetail.Controls.Add(Me.lblLayananCap)
        Me.pnlDetail.Controls.Add(Me.lblLayanan)
        Me.pnlDetail.Controls.Add(Me.lblBeratEstimasiCap)
        Me.pnlDetail.Controls.Add(Me.lblBeratEstimasi)
        Me.pnlDetail.Controls.Add(Me.lblBeratAktualCap)
        Me.pnlDetail.Controls.Add(Me.txtBeratAktual)
        Me.pnlDetail.Controls.Add(Me.lblTotalCap)
        Me.pnlDetail.Controls.Add(Me.lblTotal)
        Me.pnlDetail.Controls.Add(Me.lblStatusCap)
        Me.pnlDetail.Controls.Add(Me.cmbStatus)
        Me.pnlDetail.Controls.Add(Me.btnSimpanPesanan)
        Me.tpPesanan.Controls.Add(Me.pnlPesanan)
        Me.tpPesanan.Controls.Add(Me.pnlDetail)
        Me.pnlLayanan.Controls.Add(Me.dgvLayanan)
        Me.pnlEditLayanan.Controls.Add(Me.lblEditCap)
        Me.pnlEditLayanan.Controls.Add(Me.lblNamaLayananCap)
        Me.pnlEditLayanan.Controls.Add(Me.txtNamaLayanan)
        Me.pnlEditLayanan.Controls.Add(Me.lblHargaCap)
        Me.pnlEditLayanan.Controls.Add(Me.txtHarga)
        Me.pnlEditLayanan.Controls.Add(Me.btnSimpanLayanan)
        Me.pnlEditLayanan.Controls.Add(Me.btnTambahLayanan)
        Me.tpLayanan.Controls.Add(Me.pnlLayanan)
        Me.tpLayanan.Controls.Add(Me.pnlEditLayanan)
        Me.pnlFilter.Controls.Add(Me.lblDariCap)
        Me.pnlFilter.Controls.Add(Me.dtpDari)
        Me.pnlFilter.Controls.Add(Me.lblSampaiCap)
        Me.pnlFilter.Controls.Add(Me.dtpSampai)
        Me.pnlFilter.Controls.Add(Me.btnTampilkan)
        Me.pnlJumlah.Controls.Add(Me.lblJumlahCap)
        Me.pnlJumlah.Controls.Add(Me.lblJumlah)
        Me.pnlPendapatan.Controls.Add(Me.lblPendapatanCap)
        Me.pnlPendapatan.Controls.Add(Me.lblPendapatan)
        Me.pnlTabelLaporan.Controls.Add(Me.dgvLaporan)
        Me.tpLaporan.Controls.Add(Me.pnlFilter)
        Me.tpLaporan.Controls.Add(Me.pnlJumlah)
        Me.tpLaporan.Controls.Add(Me.pnlPendapatan)
        Me.tpLaporan.Controls.Add(Me.pnlTabelLaporan)
        Me.tabAdmin.Controls.Add(Me.tpPesanan)
        Me.tabAdmin.Controls.Add(Me.tpLayanan)
        Me.tabAdmin.Controls.Add(Me.tpLaporan)
        Me.tabAdmin.Controls.Add(Me.tpMember)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.tabAdmin)
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.MinimumSize = New System.Drawing.Size(1176, 659)
        Me.Name = "FormAdmin"
        Me.Text = "ZuLaundry - Admin"
        CType(Me.dgvPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvLayanan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvMember, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents btnMenu1 As System.Windows.Forms.Button
    Friend WithEvents btnMenu2 As System.Windows.Forms.Button
    Friend WithEvents btnMenu3 As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblHalaman As System.Windows.Forms.Label
    Friend WithEvents lblSapa As System.Windows.Forms.Label
    Friend WithEvents tabAdmin As System.Windows.Forms.TabControl
    Friend WithEvents tpPesanan As System.Windows.Forms.TabPage
    Friend WithEvents pnlPesanan As System.Windows.Forms.Panel
    Friend WithEvents dgvPesanan As System.Windows.Forms.DataGridView
    Friend WithEvents pnlDetail As System.Windows.Forms.Panel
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
    Friend WithEvents tpLayanan As System.Windows.Forms.TabPage
    Friend WithEvents pnlLayanan As System.Windows.Forms.Panel
    Friend WithEvents dgvLayanan As System.Windows.Forms.DataGridView
    Friend WithEvents pnlEditLayanan As System.Windows.Forms.Panel
    Friend WithEvents lblEditCap As System.Windows.Forms.Label
    Friend WithEvents lblNamaLayananCap As System.Windows.Forms.Label
    Friend WithEvents txtNamaLayanan As System.Windows.Forms.TextBox
    Friend WithEvents lblHargaCap As System.Windows.Forms.Label
    Friend WithEvents txtHarga As System.Windows.Forms.TextBox
    Friend WithEvents btnSimpanLayanan As System.Windows.Forms.Button
    Friend WithEvents btnTambahLayanan As System.Windows.Forms.Button
    Friend WithEvents tpLaporan As System.Windows.Forms.TabPage
    Friend WithEvents pnlFilter As System.Windows.Forms.Panel
    Friend WithEvents lblDariCap As System.Windows.Forms.Label
    Friend WithEvents dtpDari As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampaiCap As System.Windows.Forms.Label
    Friend WithEvents dtpSampai As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnTampilkan As System.Windows.Forms.Button
    Friend WithEvents pnlJumlah As System.Windows.Forms.Panel
    Friend WithEvents lblJumlahCap As System.Windows.Forms.Label
    Friend WithEvents lblJumlah As System.Windows.Forms.Label
    Friend WithEvents pnlPendapatan As System.Windows.Forms.Panel
    Friend WithEvents lblPendapatanCap As System.Windows.Forms.Label
    Friend WithEvents lblPendapatan As System.Windows.Forms.Label
    Friend WithEvents pnlTabelLaporan As System.Windows.Forms.Panel
    Friend WithEvents dgvLaporan As System.Windows.Forms.DataGridView
    Friend WithEvents btnMenu4 As System.Windows.Forms.Button
    Friend WithEvents tpMember As System.Windows.Forms.TabPage
    Friend WithEvents pnlMember As System.Windows.Forms.Panel
    Friend WithEvents dgvMember As System.Windows.Forms.DataGridView
    Friend WithEvents pnlDetailMember As System.Windows.Forms.Panel
    Friend WithEvents lblMemberCap As System.Windows.Forms.Label
    Friend WithEvents lblNamaMember As System.Windows.Forms.Label
    Friend WithEvents lblInfoMember As System.Windows.Forms.Label
    Friend WithEvents btnStatusMember As System.Windows.Forms.Button
    Friend WithEvents btnStatusLayanan As System.Windows.Forms.Button

End Class
