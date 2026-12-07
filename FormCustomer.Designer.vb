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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSapa = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.tabCustomer = New System.Windows.Forms.TabControl()
        Me.tpPesan = New System.Windows.Forms.TabPage()
        Me.tpStatus = New System.Windows.Forms.TabPage()
        Me.tpRiwayat = New System.Windows.Forms.TabPage()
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
        Me.lblEstimasi = New System.Windows.Forms.Label()
        Me.btnKirim = New System.Windows.Forms.Button()
        Me.btnBatal = New System.Windows.Forms.Button()
        Me.dgvStatus = New System.Windows.Forms.DataGridView()
        Me.lblCariCap = New System.Windows.Forms.Label()
        Me.txtCari = New System.Windows.Forms.TextBox()
        Me.dgvRiwayat = New System.Windows.Forms.DataGridView()
        CType(Me.dgvStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblSapa.Text = "Halo, Customer"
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
        'tabCustomer
        '
        Me.tabCustomer.Location = New System.Drawing.Point(0, 56)
        Me.tabCustomer.Name = "tabCustomer"
        Me.tabCustomer.Size = New System.Drawing.Size(900, 544)
        Me.tabCustomer.TabIndex = 3
        Me.tabCustomer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        '
        'tpPesan
        '
        Me.tpPesan.Name = "tpPesan"
        Me.tpPesan.TabIndex = 4
        Me.tpPesan.Text = "Pesan Laundry"
        Me.tpPesan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpPesan.UseVisualStyleBackColor = False
        '
        'tpStatus
        '
        Me.tpStatus.Name = "tpStatus"
        Me.tpStatus.TabIndex = 5
        Me.tpStatus.Text = "Status Pesanan"
        Me.tpStatus.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpStatus.UseVisualStyleBackColor = False
        '
        'tpRiwayat
        '
        Me.tpRiwayat.Name = "tpRiwayat"
        Me.tpRiwayat.TabIndex = 6
        Me.tpRiwayat.Text = "Riwayat"
        Me.tpRiwayat.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.tpRiwayat.UseVisualStyleBackColor = False
        '
        'lblLayananCap
        '
        Me.lblLayananCap.Location = New System.Drawing.Point(30, 24)
        Me.lblLayananCap.Name = "lblLayananCap"
        Me.lblLayananCap.AutoSize = True
        Me.lblLayananCap.TabIndex = 7
        Me.lblLayananCap.Text = "Layanan"
        Me.lblLayananCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'cmbLayanan
        '
        Me.cmbLayanan.Location = New System.Drawing.Point(30, 46)
        Me.cmbLayanan.Name = "cmbLayanan"
        Me.cmbLayanan.Size = New System.Drawing.Size(300, 23)
        Me.cmbLayanan.TabIndex = 8
        Me.cmbLayanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbLayanan.FormattingEnabled = True
        '
        'lblBeratCap
        '
        Me.lblBeratCap.Location = New System.Drawing.Point(30, 86)
        Me.lblBeratCap.Name = "lblBeratCap"
        Me.lblBeratCap.AutoSize = True
        Me.lblBeratCap.TabIndex = 9
        Me.lblBeratCap.Text = "Perkiraan berat (kg)"
        Me.lblBeratCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtBerat
        '
        Me.txtBerat.Location = New System.Drawing.Point(30, 108)
        Me.txtBerat.Name = "txtBerat"
        Me.txtBerat.Size = New System.Drawing.Size(140, 23)
        Me.txtBerat.TabIndex = 10
        '
        'lblAntarCap
        '
        Me.lblAntarCap.Location = New System.Drawing.Point(200, 86)
        Me.lblAntarCap.Name = "lblAntarCap"
        Me.lblAntarCap.AutoSize = True
        Me.lblAntarCap.TabIndex = 11
        Me.lblAntarCap.Text = "Antar jemput"
        Me.lblAntarCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'rbYa
        '
        Me.rbYa.Location = New System.Drawing.Point(200, 108)
        Me.rbYa.Name = "rbYa"
        Me.rbYa.AutoSize = True
        Me.rbYa.TabIndex = 12
        Me.rbYa.Text = "Ya"
        Me.rbYa.Checked = True
        Me.rbYa.TabStop = True
        Me.rbYa.UseVisualStyleBackColor = True
        '
        'rbTidak
        '
        Me.rbTidak.Location = New System.Drawing.Point(260, 108)
        Me.rbTidak.Name = "rbTidak"
        Me.rbTidak.AutoSize = True
        Me.rbTidak.TabIndex = 13
        Me.rbTidak.Text = "Tidak"
        Me.rbTidak.UseVisualStyleBackColor = True
        '
        'lblAlamatCap
        '
        Me.lblAlamatCap.Location = New System.Drawing.Point(30, 148)
        Me.lblAlamatCap.Name = "lblAlamatCap"
        Me.lblAlamatCap.AutoSize = True
        Me.lblAlamatCap.TabIndex = 14
        Me.lblAlamatCap.Text = "Alamat (wajib kalau antar jemput)"
        Me.lblAlamatCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtAlamat
        '
        Me.txtAlamat.Location = New System.Drawing.Point(30, 170)
        Me.txtAlamat.Name = "txtAlamat"
        Me.txtAlamat.Size = New System.Drawing.Size(300, 60)
        Me.txtAlamat.TabIndex = 15
        Me.txtAlamat.Multiline = True
        '
        'lblCatatanCap
        '
        Me.lblCatatanCap.Location = New System.Drawing.Point(30, 244)
        Me.lblCatatanCap.Name = "lblCatatanCap"
        Me.lblCatatanCap.AutoSize = True
        Me.lblCatatanCap.TabIndex = 16
        Me.lblCatatanCap.Text = "Catatan"
        Me.lblCatatanCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtCatatan
        '
        Me.txtCatatan.Location = New System.Drawing.Point(30, 266)
        Me.txtCatatan.Name = "txtCatatan"
        Me.txtCatatan.Size = New System.Drawing.Size(300, 23)
        Me.txtCatatan.TabIndex = 17
        '
        'lblEstimasi
        '
        Me.lblEstimasi.Location = New System.Drawing.Point(30, 312)
        Me.lblEstimasi.Name = "lblEstimasi"
        Me.lblEstimasi.AutoSize = True
        Me.lblEstimasi.TabIndex = 18
        Me.lblEstimasi.Text = "Perkiraan total: Rp 0"
        Me.lblEstimasi.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblEstimasi.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        '
        'btnKirim
        '
        Me.btnKirim.Location = New System.Drawing.Point(30, 352)
        Me.btnKirim.Name = "btnKirim"
        Me.btnKirim.Size = New System.Drawing.Size(200, 38)
        Me.btnKirim.TabIndex = 19
        Me.btnKirim.Text = "Kirim pesanan"
        Me.btnKirim.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKirim.FlatAppearance.BorderSize = 0
        Me.btnKirim.UseVisualStyleBackColor = False
        Me.btnKirim.BackColor = System.Drawing.Color.FromArgb(21, 94, 117)
        Me.btnKirim.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnKirim.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnKirim.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'btnBatal
        '
        Me.btnBatal.Location = New System.Drawing.Point(240, 352)
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(90, 38)
        Me.btnBatal.TabIndex = 20
        Me.btnBatal.Text = "Batal"
        Me.btnBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatal.FlatAppearance.BorderSize = 1
        Me.btnBatal.UseVisualStyleBackColor = False
        Me.btnBatal.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnBatal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.btnBatal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.btnBatal.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'dgvStatus
        '
        Me.dgvStatus.Location = New System.Drawing.Point(20, 20)
        Me.dgvStatus.Name = "dgvStatus"
        Me.dgvStatus.Size = New System.Drawing.Size(850, 470)
        Me.dgvStatus.TabIndex = 21
        Me.dgvStatus.AllowUserToAddRows = False
        Me.dgvStatus.AllowUserToDeleteRows = False
        Me.dgvStatus.ReadOnly = True
        Me.dgvStatus.MultiSelect = False
        Me.dgvStatus.RowHeadersVisible = False
        Me.dgvStatus.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvStatus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStatus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        '
        'lblCariCap
        '
        Me.lblCariCap.Location = New System.Drawing.Point(20, 24)
        Me.lblCariCap.Name = "lblCariCap"
        Me.lblCariCap.AutoSize = True
        Me.lblCariCap.TabIndex = 22
        Me.lblCariCap.Text = "Cari layanan"
        Me.lblCariCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtCari
        '
        Me.txtCari.Location = New System.Drawing.Point(110, 20)
        Me.txtCari.Name = "txtCari"
        Me.txtCari.Size = New System.Drawing.Size(250, 23)
        Me.txtCari.TabIndex = 23
        '
        'dgvRiwayat
        '
        Me.dgvRiwayat.Location = New System.Drawing.Point(20, 60)
        Me.dgvRiwayat.Name = "dgvRiwayat"
        Me.dgvRiwayat.Size = New System.Drawing.Size(850, 430)
        Me.dgvRiwayat.TabIndex = 24
        Me.dgvRiwayat.AllowUserToAddRows = False
        Me.dgvRiwayat.AllowUserToDeleteRows = False
        Me.dgvRiwayat.ReadOnly = True
        Me.dgvRiwayat.MultiSelect = False
        Me.dgvRiwayat.RowHeadersVisible = False
        Me.dgvRiwayat.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.dgvRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        '
        'FormCustomer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.pnlHeader)
        Me.pnlHeader.Controls.Add(Me.lblSapa)
        Me.pnlHeader.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.tabCustomer)
        Me.tabCustomer.Controls.Add(Me.tpPesan)
        Me.tabCustomer.Controls.Add(Me.tpStatus)
        Me.tabCustomer.Controls.Add(Me.tpRiwayat)
        Me.tpPesan.Controls.Add(Me.lblLayananCap)
        Me.tpPesan.Controls.Add(Me.cmbLayanan)
        Me.tpPesan.Controls.Add(Me.lblBeratCap)
        Me.tpPesan.Controls.Add(Me.txtBerat)
        Me.tpPesan.Controls.Add(Me.lblAntarCap)
        Me.tpPesan.Controls.Add(Me.rbYa)
        Me.tpPesan.Controls.Add(Me.rbTidak)
        Me.tpPesan.Controls.Add(Me.lblAlamatCap)
        Me.tpPesan.Controls.Add(Me.txtAlamat)
        Me.tpPesan.Controls.Add(Me.lblCatatanCap)
        Me.tpPesan.Controls.Add(Me.txtCatatan)
        Me.tpPesan.Controls.Add(Me.lblEstimasi)
        Me.tpPesan.Controls.Add(Me.btnKirim)
        Me.tpPesan.Controls.Add(Me.btnBatal)
        Me.tpStatus.Controls.Add(Me.dgvStatus)
        Me.tpRiwayat.Controls.Add(Me.lblCariCap)
        Me.tpRiwayat.Controls.Add(Me.txtCari)
        Me.tpRiwayat.Controls.Add(Me.dgvRiwayat)
        Me.BackColor = System.Drawing.Color.FromArgb(241, 245, 249)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.MinimumSize = New System.Drawing.Size(916, 639)
        Me.Name = "FormCustomer"
        Me.Text = "LaundryKu - Customer"
        CType(Me.dgvStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvRiwayat, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblSapa As System.Windows.Forms.Label
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents tabCustomer As System.Windows.Forms.TabControl
    Friend WithEvents tpPesan As System.Windows.Forms.TabPage
    Friend WithEvents tpStatus As System.Windows.Forms.TabPage
    Friend WithEvents tpRiwayat As System.Windows.Forms.TabPage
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
    Friend WithEvents lblEstimasi As System.Windows.Forms.Label
    Friend WithEvents btnKirim As System.Windows.Forms.Button
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents dgvStatus As System.Windows.Forms.DataGridView
    Friend WithEvents lblCariCap As System.Windows.Forms.Label
    Friend WithEvents txtCari As System.Windows.Forms.TextBox
    Friend WithEvents dgvRiwayat As System.Windows.Forms.DataGridView

End Class
