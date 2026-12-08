<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormCustomer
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
        Me.tabCustomer = New System.Windows.Forms.TabControl()
        Me.tpPesan = New System.Windows.Forms.TabPage()
        Me.pnlForm = New System.Windows.Forms.Panel()
        Me.lblLayananCap = New System.Windows.Forms.Label()
        Me.cmbLayanan = New System.Windows.Forms.ComboBox()
        Me.lblBeratCap = New System.Windows.Forms.Label()
        Me.txtBerat = New System.Windows.Forms.TextBox()
        Me.lblAntarCap = New System.Windows.Forms.Label()
        Me.rbYa = New System.Windows.Forms.RadioButton()
        Me.rbTidak = New System.Windows.Forms.RadioButton()
        Me.lblAlamatCap = New System.Windows.Forms.Label()
        Me.txtAlamat = New System.Windows.Forms.TextBox()
        Me.lblCatatanCap = New System.Windows.Forms.Label()
        Me.txtCatatan = New System.Windows.Forms.TextBox()
        Me.pnlRingkas = New System.Windows.Forms.Panel()
        Me.lblRingkasCap = New System.Windows.Forms.Label()
        Me.lblEstimasi = New System.Windows.Forms.Label()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.btnKirim = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.tpStatus = New System.Windows.Forms.TabPage()
        Me.pnlStatus = New System.Windows.Forms.Panel()
        Me.dgvStatus = New System.Windows.Forms.DataGridView()
        Me.tpRiwayat = New System.Windows.Forms.TabPage()
        Me.pnlRiwayat = New System.Windows.Forms.Panel()
        Me.lblCariCap = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.dgvRiwayat = New System.Windows.Forms.DataGridView()
        CType(Me.dgvStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.btnMenu1.Text = "Pesan Laundry"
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
        Me.btnMenu2.Text = "Status Pesanan"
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
        Me.btnMenu3.Text = "Riwayat"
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
        Me.pnlHeader.Size = New System.Drawing.Size(840, 72)
        Me.pnlHeader.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlHeader.TabIndex = 6
        '
        'lblHalaman
        '
        Me.lblHalaman.Location = New System.Drawing.Point(20, 19)
        Me.lblHalaman.Name = "lblHalaman"
        Me.lblHalaman.AutoSize = True
        Me.lblHalaman.Text = "Pesan Laundry"
        Me.lblHalaman.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblHalaman.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblHalaman.TabIndex = 7
        '
        'lblSapa
        '
        Me.lblSapa.Location = New System.Drawing.Point(520, 24)
        Me.lblSapa.Name = "lblSapa"
        Me.lblSapa.AutoSize = False
        Me.lblSapa.Size = New System.Drawing.Size(300, 24)
        Me.lblSapa.Text = "Halo, Customer"
        Me.lblSapa.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSapa.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblSapa.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblSapa.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblSapa.TabIndex = 8
        '
        'tabCustomer
        '
        Me.tabCustomer.Location = New System.Drawing.Point(210, 72)
        Me.tabCustomer.Name = "tabCustomer"
        Me.tabCustomer.Size = New System.Drawing.Size(840, 548)
        Me.tabCustomer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tabCustomer.Appearance = System.Windows.Forms.TabAppearance.FlatButtons
        Me.tabCustomer.ItemSize = New System.Drawing.Size(0, 1)
        Me.tabCustomer.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.tabCustomer.TabStop = False
        Me.tabCustomer.TabIndex = 9
        '
        'tpPesan
        '
        Me.tpPesan.Location = New System.Drawing.Point(4, 5)
        Me.tpPesan.Name = "tpPesan"
        Me.tpPesan.Size = New System.Drawing.Size(832, 539)
        Me.tpPesan.Text = "Pesan Laundry"
        Me.tpPesan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpPesan.UseVisualStyleBackColor = False
        Me.tpPesan.TabIndex = 10
        '
        'pnlForm
        '
        Me.pnlForm.Location = New System.Drawing.Point(20, 16)
        Me.pnlForm.Name = "pnlForm"
        Me.pnlForm.Size = New System.Drawing.Size(480, 507)
        Me.pnlForm.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.pnlForm.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlForm.TabIndex = 11
        '
        'lblLayananCap
        '
        Me.lblLayananCap.Location = New System.Drawing.Point(24, 20)
        Me.lblLayananCap.Name = "lblLayananCap"
        Me.lblLayananCap.AutoSize = True
        Me.lblLayananCap.Text = "Layanan"
        Me.lblLayananCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblLayananCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblLayananCap.TabIndex = 12
        '
        'cmbLayanan
        '
        Me.cmbLayanan.Location = New System.Drawing.Point(24, 44)
        Me.cmbLayanan.Name = "cmbLayanan"
        Me.cmbLayanan.Size = New System.Drawing.Size(432, 28)
        Me.cmbLayanan.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbLayanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLayanan.FormattingEnabled = True
        Me.cmbLayanan.TabIndex = 13
        '
        'lblBeratCap
        '
        Me.lblBeratCap.Location = New System.Drawing.Point(24, 90)
        Me.lblBeratCap.Name = "lblBeratCap"
        Me.lblBeratCap.AutoSize = True
        Me.lblBeratCap.Text = "Perkiraan berat (kg)"
        Me.lblBeratCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblBeratCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblBeratCap.TabIndex = 14
        '
        'txtBerat
        '
        Me.txtBerat.Location = New System.Drawing.Point(24, 114)
        Me.txtBerat.Name = "txtBerat"
        Me.txtBerat.Size = New System.Drawing.Size(200, 27)
        Me.txtBerat.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtBerat.TabIndex = 15
        '
        'lblAntarCap
        '
        Me.lblAntarCap.Location = New System.Drawing.Point(256, 90)
        Me.lblAntarCap.Name = "lblAntarCap"
        Me.lblAntarCap.AutoSize = True
        Me.lblAntarCap.Text = "Antar jemput"
        Me.lblAntarCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAntarCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblAntarCap.TabIndex = 16
        '
        'rbYa
        '
        Me.rbYa.Location = New System.Drawing.Point(258, 116)
        Me.rbYa.Name = "rbYa"
        Me.rbYa.Text = "Ya"
        Me.rbYa.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbYa.AutoSize = True
        Me.rbYa.UseVisualStyleBackColor = True
        Me.rbYa.Checked = True
        Me.rbYa.TabStop = True
        Me.rbYa.TabIndex = 17
        '
        'rbTidak
        '
        Me.rbTidak.Location = New System.Drawing.Point(326, 116)
        Me.rbTidak.Name = "rbTidak"
        Me.rbTidak.Text = "Tidak"
        Me.rbTidak.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rbTidak.AutoSize = True
        Me.rbTidak.UseVisualStyleBackColor = True
        Me.rbTidak.TabIndex = 18
        '
        'lblAlamatCap
        '
        Me.lblAlamatCap.Location = New System.Drawing.Point(24, 160)
        Me.lblAlamatCap.Name = "lblAlamatCap"
        Me.lblAlamatCap.AutoSize = True
        Me.lblAlamatCap.Text = "Alamat (wajib kalau antar jemput)"
        Me.lblAlamatCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblAlamatCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblAlamatCap.TabIndex = 19
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(24, 184)
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(432, 90)
        Me.txtAlamat.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtAlamat.Multiline = True
        Me.txtAlamat.TabIndex = 20
        '
        'lblCatatanCap
        '
        Me.lblCatatanCap.Location = New System.Drawing.Point(24, 292)
        Me.lblCatatanCap.Name = "lblCatatanCap"
        Me.lblCatatanCap.AutoSize = True
        Me.lblCatatanCap.Text = "Catatan"
        Me.lblCatatanCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblCatatanCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCatatanCap.TabIndex = 21
        '
        'txtCatatan
        '
        Me.txtCatatan.Location = New System.Drawing.Point(24, 316)
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(432, 27)
        Me.txtCatatan.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtCatatan.TabIndex = 22
        '
        'pnlRingkas
        '
        Me.pnlRingkas.Location = New System.Drawing.Point(516, 16)
        Me.pnlRingkas.Name = "pnlRingkas"
        Me.pnlRingkas.Size = New System.Drawing.Size(296, 250)
        Me.pnlRingkas.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlRingkas.TabIndex = 23
        '
        'lblRingkasCap
        '
        Me.lblRingkasCap.Location = New System.Drawing.Point(22, 20)
        Me.lblRingkasCap.Name = "lblRingkasCap"
        Me.lblRingkasCap.AutoSize = True
        Me.lblRingkasCap.Text = "Ringkasan"
        Me.lblRingkasCap.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblRingkasCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblRingkasCap.TabIndex = 24
        '
        'lblEstimasi
        '
        Me.lblEstimasi.Location = New System.Drawing.Point(22, 56)
        Me.lblEstimasi.Name = "lblEstimasi"
        Me.lblEstimasi.AutoSize = False
        Me.lblEstimasi.Size = New System.Drawing.Size(252, 56)
        Me.lblEstimasi.Text = "Perkiraan total: Rp 0"
        Me.lblEstimasi.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblEstimasi.ForeColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.lblEstimasi.TabIndex = 25
        '
        'lblInfo
        '
        Me.lblInfo.Location = New System.Drawing.Point(22, 114)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.AutoSize = False
        Me.lblInfo.Size = New System.Drawing.Size(252, 40)
        Me.lblInfo.Text = "Total akhir dihitung dari berat saat ditimbang."
        Me.lblInfo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblInfo.TabIndex = 26
        '
        'btnKirim
        '
        Me.btnKirim.Location = New System.Drawing.Point(22, 164)
        Me.btnKirim.Name = "btnKirim"
        Me.btnKirim.Size = New System.Drawing.Size(160, 42)
        Me.btnKirim.Text = "Kirim pesanan"
        Me.btnKirim.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnKirim.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnKirim.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKirim.FlatAppearance.BorderSize = 0
        Me.btnKirim.UseVisualStyleBackColor = False
        Me.btnKirim.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKirim.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnKirim.TabIndex = 27
        '
        'btnBatal
        '
        Me.btnBatal.Location = New System.Drawing.Point(190, 164)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(84, 42)
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.FlatAppearance.BorderSize = 1
        Me.btnBatal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnBatal.UseVisualStyleBackColor = False
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatal.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnBatal.TabIndex = 28
        '
        'tpStatus
        '
        Me.tpStatus.Location = New System.Drawing.Point(4, 5)
        Me.tpStatus.Name = "tpStatus"
        Me.tpStatus.Size = New System.Drawing.Size(832, 539)
        Me.tpStatus.Text = "Status Pesanan"
        Me.tpStatus.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpStatus.UseVisualStyleBackColor = False
        Me.tpStatus.TabIndex = 29
        '
        'pnlStatus
        '
        Me.pnlStatus.Location = New System.Drawing.Point(20, 16)
        Me.pnlStatus.Name = "pnlStatus"
        Me.pnlStatus.Size = New System.Drawing.Size(792, 507)
        Me.pnlStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlStatus.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlStatus.TabIndex = 30
        '
        'dgvStatus
        '
        Me.dgvStatus.Location = New System.Drawing.Point(12, 12)
        Me.dgvStatus.Name = "dgvStatus"
        Me.dgvStatus.Size = New System.Drawing.Size(768, 483)
        Me.dgvStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvStatus.AllowUserToAddRows = False
        Me.dgvStatus.AllowUserToDeleteRows = False
        Me.dgvStatus.AllowUserToResizeRows = False
        Me.dgvStatus.MultiSelect = False
        Me.dgvStatus.RowHeadersVisible = False
        Me.dgvStatus.EnableHeadersVisualStyles = False
        Me.dgvStatus.ReadOnly = True
        Me.dgvStatus.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvStatus.GridColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.dgvStatus.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvStatus.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvStatus.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvStatus.ColumnHeadersHeight = 40
        Me.dgvStatus.RowTemplate.Height = 36
        Me.dgvStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStatus.ColumnHeadersDefaultCellStyle = gayaHeader
        Me.dgvStatus.DefaultCellStyle = gayaSel
        Me.dgvStatus.TabIndex = 31
        '
        'tpRiwayat
        '
        Me.tpRiwayat.Location = New System.Drawing.Point(4, 5)
        Me.tpRiwayat.Name = "tpRiwayat"
        Me.tpRiwayat.Size = New System.Drawing.Size(832, 539)
        Me.tpRiwayat.Text = "Riwayat"
        Me.tpRiwayat.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpRiwayat.UseVisualStyleBackColor = False
        Me.tpRiwayat.TabIndex = 32
        '
        'pnlRiwayat
        '
        Me.pnlRiwayat.Location = New System.Drawing.Point(20, 16)
        Me.pnlRiwayat.Name = "pnlRiwayat"
        Me.pnlRiwayat.Size = New System.Drawing.Size(792, 507)
        Me.pnlRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlRiwayat.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.pnlRiwayat.TabIndex = 33
        '
        'lblCariCap
        '
        Me.lblCariCap.Location = New System.Drawing.Point(16, 20)
        Me.lblCariCap.Name = "lblCariCap"
        Me.lblCariCap.AutoSize = True
        Me.lblCariCap.Text = "Cari layanan"
        Me.lblCariCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblCariCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblCariCap.TabIndex = 34
        '
        'txtCari
        '
        Me.txtCari.Location = New System.Drawing.Point(120, 16)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(280, 27)
        Me.txtCari.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtCari.TabIndex = 35
        '
        'dgvRiwayat
        '
        Me.dgvRiwayat.Location = New System.Drawing.Point(12, 60)
        Me.dgvRiwayat.Name = "dgvRiwayat"
        Me.dgvRiwayat.Size = New System.Drawing.Size(768, 435)
        Me.dgvRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRiwayat.AllowUserToAddRows = False
        Me.dgvRiwayat.AllowUserToDeleteRows = False
        Me.dgvRiwayat.AllowUserToResizeRows = False
        Me.dgvRiwayat.MultiSelect = False
        Me.dgvRiwayat.RowHeadersVisible = False
        Me.dgvRiwayat.EnableHeadersVisualStyles = False
        Me.dgvRiwayat.ReadOnly = True
        Me.dgvRiwayat.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvRiwayat.GridColor = System.Drawing.Color.FromArgb(226, 232, 240)
        Me.dgvRiwayat.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayat.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayat.ColumnHeadersHeight = 40
        Me.dgvRiwayat.RowTemplate.Height = 36
        Me.dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayat.ColumnHeadersDefaultCellStyle = gayaHeader
        Me.dgvRiwayat.DefaultCellStyle = gayaSel
        Me.dgvRiwayat.TabIndex = 36
        '
        'FormCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1050, 620)
        Me.pnlSidebar.Controls.Add(Me.lblBrand)
        Me.pnlSidebar.Controls.Add(Me.btnMenu1)
        Me.pnlSidebar.Controls.Add(Me.btnMenu2)
        Me.pnlSidebar.Controls.Add(Me.btnMenu3)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlHeader.Controls.Add(Me.lblHalaman)
        Me.pnlHeader.Controls.Add(Me.lblSapa)
        Me.pnlForm.Controls.Add(Me.lblLayananCap)
        Me.pnlForm.Controls.Add(Me.cmbLayanan)
        Me.pnlForm.Controls.Add(Me.lblBeratCap)
        Me.pnlForm.Controls.Add(Me.txtBerat)
        Me.pnlForm.Controls.Add(Me.lblAntarCap)
        Me.pnlForm.Controls.Add(Me.rbYa)
        Me.pnlForm.Controls.Add(Me.rbTidak)
        Me.pnlForm.Controls.Add(Me.lblAlamatCap)
        Me.pnlForm.Controls.Add(Me.txtAlamat)
        Me.pnlForm.Controls.Add(Me.lblCatatanCap)
        Me.pnlForm.Controls.Add(Me.txtCatatan)
        Me.pnlRingkas.Controls.Add(Me.lblRingkasCap)
        Me.pnlRingkas.Controls.Add(Me.lblEstimasi)
        Me.pnlRingkas.Controls.Add(Me.lblInfo)
        Me.pnlRingkas.Controls.Add(Me.btnKirim)
        Me.pnlRingkas.Controls.Add(Me.btnBatal)
        Me.tpPesan.Controls.Add(Me.pnlForm)
        Me.tpPesan.Controls.Add(Me.pnlRingkas)
        Me.pnlStatus.Controls.Add(Me.dgvStatus)
        Me.tpStatus.Controls.Add(Me.pnlStatus)
        Me.pnlRiwayat.Controls.Add(Me.lblCariCap)
        Me.pnlRiwayat.Controls.Add(Me.txtCari)
        Me.pnlRiwayat.Controls.Add(Me.dgvRiwayat)
        Me.tpRiwayat.Controls.Add(Me.pnlRiwayat)
        Me.tabCustomer.Controls.Add(Me.tpPesan)
        Me.tabCustomer.Controls.Add(Me.tpStatus)
        Me.tabCustomer.Controls.Add(Me.tpRiwayat)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.tabCustomer)
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.MinimumSize = New System.Drawing.Size(1066, 659)
        Me.Name = "FormCustomer"
        Me.Text = "ZuLaundry - Customer"
        CType(Me.dgvStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents tabCustomer As System.Windows.Forms.TabControl
    Friend WithEvents tpPesan As System.Windows.Forms.TabPage
    Friend WithEvents pnlForm As System.Windows.Forms.Panel
    Friend WithEvents lblLayananCap As System.Windows.Forms.Label
    Friend WithEvents cmbLayanan As System.Windows.Forms.ComboBox
    Friend WithEvents lblBeratCap As System.Windows.Forms.Label
    Friend WithEvents txtBerat As System.Windows.Forms.TextBox
    Friend WithEvents lblAntarCap As System.Windows.Forms.Label
    Friend WithEvents rbYa As System.Windows.Forms.RadioButton
    Friend WithEvents rbTidak As System.Windows.Forms.RadioButton
    Friend WithEvents lblAlamatCap As System.Windows.Forms.Label
    Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
    Friend WithEvents lblCatatanCap As System.Windows.Forms.Label
    Friend WithEvents txtCatatan As System.Windows.Forms.TextBox
    Friend WithEvents pnlRingkas As System.Windows.Forms.Panel
    Friend WithEvents lblRingkasCap As System.Windows.Forms.Label
    Friend WithEvents lblEstimasi As System.Windows.Forms.Label
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents btnKirim As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents tpStatus As System.Windows.Forms.TabPage
    Friend WithEvents pnlStatus As System.Windows.Forms.Panel
    Friend WithEvents dgvStatus As System.Windows.Forms.DataGridView
    Friend WithEvents tpRiwayat As System.Windows.Forms.TabPage
    Friend WithEvents pnlRiwayat As System.Windows.Forms.Panel
    Friend WithEvents lblCariCap As System.Windows.Forms.Label
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents dgvRiwayat As System.Windows.Forms.DataGridView

End Class
