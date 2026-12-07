<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRegister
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
        Me.pnlKiri = New System.Windows.Forms.Panel()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblTagline = New System.Windows.Forms.Label()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblSub = New System.Windows.Forms.Label()
        Me.lblNamaCap = New System.Windows.Forms.Label()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.lblNoHPCap = New System.Windows.Forms.Label()
        Me.txtNoHP = New System.Windows.Forms.TextBox()
        Me.lblUsernameCap = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPasswordCap = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnDaftar = New System.Windows.Forms.Button()
        Me.lnkMasuk = New System.Windows.Forms.LinkLabel()
        Me.SuspendLayout()
        '
        'pnlKiri
        '
        Me.pnlKiri.Location = New System.Drawing.Point(0, 0)
        Me.pnlKiri.Name = "pnlKiri"
        Me.pnlKiri.Size = New System.Drawing.Size(300, 480)
        Me.pnlKiri.TabIndex = 0
        Me.pnlKiri.BackColor = System.Drawing.Color.FromArgb(22, 78, 99)
        '
        'lblBrand
        '
        Me.lblBrand.Location = New System.Drawing.Point(30, 170)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.AutoSize = True
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "LaundryKu"
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        '
        'lblTagline
        '
        Me.lblTagline.Location = New System.Drawing.Point(32, 225)
        Me.lblTagline.Name = "lblTagline"
        Me.lblTagline.Size = New System.Drawing.Size(240, 50)
        Me.lblTagline.TabIndex = 2
        Me.lblTagline.Text = "Pesan laundry dari komputer, pantau status cucianmu."
        Me.lblTagline.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.lblTagline.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        '
        'lblJudul
        '
        Me.lblJudul.Location = New System.Drawing.Point(338, 50)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.AutoSize = True
        Me.lblJudul.TabIndex = 3
        Me.lblJudul.Text = "Buat akun"
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        '
        'lblSub
        '
        Me.lblSub.Location = New System.Drawing.Point(340, 94)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.AutoSize = True
        Me.lblSub.TabIndex = 4
        Me.lblSub.Text = "Isi data singkat untuk mulai memesan."
        Me.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        '
        'lblNamaCap
        '
        Me.lblNamaCap.Location = New System.Drawing.Point(340, 140)
        Me.lblNamaCap.Name = "lblNamaCap"
        Me.lblNamaCap.AutoSize = True
        Me.lblNamaCap.TabIndex = 5
        Me.lblNamaCap.Text = "Nama lengkap"
        Me.lblNamaCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(340, 162)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(380, 23)
        Me.txtNama.TabIndex = 6
        '
        'lblNoHPCap
        '
        Me.lblNoHPCap.Location = New System.Drawing.Point(340, 202)
        Me.lblNoHPCap.Name = "lblNoHPCap"
        Me.lblNoHPCap.AutoSize = True
        Me.lblNoHPCap.TabIndex = 7
        Me.lblNoHPCap.Text = "No. HP"
        Me.lblNoHPCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtNoHP
        '
        Me.txtNoHP.Location = New System.Drawing.Point(340, 224)
        Me.txtNoHP.Name = "txtNoHP"
        Me.txtNoHP.Size = New System.Drawing.Size(380, 23)
        Me.txtNoHP.TabIndex = 8
        '
        'lblUsernameCap
        '
        Me.lblUsernameCap.Location = New System.Drawing.Point(340, 264)
        Me.lblUsernameCap.Name = "lblUsernameCap"
        Me.lblUsernameCap.AutoSize = True
        Me.lblUsernameCap.TabIndex = 9
        Me.lblUsernameCap.Text = "Username"
        Me.lblUsernameCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(340, 286)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(180, 23)
        Me.txtUsername.TabIndex = 10
        '
        'lblPasswordCap
        '
        Me.lblPasswordCap.Location = New System.Drawing.Point(540, 264)
        Me.lblPasswordCap.Name = "lblPasswordCap"
        Me.lblPasswordCap.AutoSize = True
        Me.lblPasswordCap.TabIndex = 11
        Me.lblPasswordCap.Text = "Password"
        Me.lblPasswordCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(540, 286)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(180, 23)
        Me.txtPassword.TabIndex = 12
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'btnDaftar
        '
        Me.btnDaftar.Location = New System.Drawing.Point(340, 345)
        Me.btnDaftar.Name = "btnDaftar"
        Me.btnDaftar.Size = New System.Drawing.Size(380, 38)
        Me.btnDaftar.TabIndex = 13
        Me.btnDaftar.Text = "Buat akun"
        Me.btnDaftar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaftar.FlatAppearance.BorderSize = 0
        Me.btnDaftar.UseVisualStyleBackColor = False
        Me.btnDaftar.BackColor = System.Drawing.Color.FromArgb(21, 94, 117)
        Me.btnDaftar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnDaftar.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDaftar.Cursor = System.Windows.Forms.Cursors.Hand
        '
        'lnkMasuk
        '
        Me.lnkMasuk.Location = New System.Drawing.Point(340, 402)
        Me.lnkMasuk.Name = "lnkMasuk"
        Me.lnkMasuk.AutoSize = True
        Me.lnkMasuk.TabIndex = 14
        Me.lnkMasuk.Text = "Sudah punya akun? Masuk"
        Me.lnkMasuk.LinkColor = System.Drawing.Color.FromArgb(14, 116, 144)
        '
        'FormRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(760, 480)
        Me.Controls.Add(Me.pnlKiri)
        Me.pnlKiri.Controls.Add(Me.lblBrand)
        Me.pnlKiri.Controls.Add(Me.lblTagline)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblNamaCap)
        Me.Controls.Add(Me.txtNama)
        Me.Controls.Add(Me.lblNoHPCap)
        Me.Controls.Add(Me.txtNoHP)
        Me.Controls.Add(Me.lblUsernameCap)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPasswordCap)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.btnDaftar)
        Me.Controls.Add(Me.lnkMasuk)
        Me.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AcceptButton = Me.btnDaftar
        Me.Name = "FormRegister"
        Me.Text = "LaundryKu - Registrasi"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlKiri As System.Windows.Forms.Panel
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblTagline As System.Windows.Forms.Label
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSub As System.Windows.Forms.Label
    Friend WithEvents lblNamaCap As System.Windows.Forms.Label
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents lblNoHPCap As System.Windows.Forms.Label
    Friend WithEvents txtNoHP As System.Windows.Forms.TextBox
    Friend WithEvents lblUsernameCap As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPasswordCap As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents btnDaftar As System.Windows.Forms.Button
    Friend WithEvents lnkMasuk As System.Windows.Forms.LinkLabel

End Class
