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
        Me.pnlKiri.Size = New System.Drawing.Size(340, 540)
        Me.pnlKiri.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.pnlKiri.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.Location = New System.Drawing.Point(40, 190)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.AutoSize = True
        Me.lblBrand.Text = "ZuLaundry"
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.TabIndex = 1
        '
        'lblTagline
        '
        Me.lblTagline.Location = New System.Drawing.Point(44, 252)
        Me.lblTagline.Name = "lblTagline"
        Me.lblTagline.AutoSize = False
        Me.lblTagline.Size = New System.Drawing.Size(250, 70)
        Me.lblTagline.Text = "Pesan laundry dari komputer, pantau status cucianmu kapan saja."
        Me.lblTagline.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblTagline.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225)
        Me.lblTagline.TabIndex = 2
        '
        'lblJudul
        '
        Me.lblJudul.Location = New System.Drawing.Point(396, 50)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Text = "Buat akun"
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblJudul.TabIndex = 3
        '
        'lblSub
        '
        Me.lblSub.Location = New System.Drawing.Point(400, 98)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.AutoSize = True
        Me.lblSub.Text = "Isi data singkat untuk mulai memesan."
        Me.lblSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblSub.TabIndex = 4
        '
        'lblNamaCap
        '
        Me.lblNamaCap.Location = New System.Drawing.Point(400, 142)
        Me.lblNamaCap.Name = "lblNamaCap"
        Me.lblNamaCap.AutoSize = True
        Me.lblNamaCap.Text = "Nama lengkap"
        Me.lblNamaCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNamaCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblNamaCap.TabIndex = 5
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(400, 166)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(400, 27)
        Me.txtNama.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtNama.TabIndex = 6
        '
        'lblNoHPCap
        '
        Me.lblNoHPCap.Location = New System.Drawing.Point(400, 210)
        Me.lblNoHPCap.Name = "lblNoHPCap"
        Me.lblNoHPCap.AutoSize = True
        Me.lblNoHPCap.Text = "No. HP"
        Me.lblNoHPCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblNoHPCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblNoHPCap.TabIndex = 7
        '
        'txtNoHP
        '
        Me.txtNoHP.Location = New System.Drawing.Point(400, 234)
        Me.txtNoHP.Name = "txtNoHP"
        Me.txtNoHP.Size = New System.Drawing.Size(400, 27)
        Me.txtNoHP.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtNoHP.TabIndex = 8
        '
        'lblUsernameCap
        '
        Me.lblUsernameCap.Location = New System.Drawing.Point(400, 278)
        Me.lblUsernameCap.Name = "lblUsernameCap"
        Me.lblUsernameCap.AutoSize = True
        Me.lblUsernameCap.Text = "Username"
        Me.lblUsernameCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblUsernameCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblUsernameCap.TabIndex = 9
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(400, 302)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(400, 27)
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtUsername.TabIndex = 10
        '
        'lblPasswordCap
        '
        Me.lblPasswordCap.Location = New System.Drawing.Point(400, 346)
        Me.lblPasswordCap.Name = "lblPasswordCap"
        Me.lblPasswordCap.AutoSize = True
        Me.lblPasswordCap.Text = "Password"
        Me.lblPasswordCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPasswordCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPasswordCap.TabIndex = 11
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(400, 370)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(400, 27)
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtPassword.UseSystemPasswordChar = True
        Me.txtPassword.TabIndex = 12
        '
        'btnDaftar
        '
        Me.btnDaftar.Location = New System.Drawing.Point(400, 428)
        Me.btnDaftar.Name = "btnDaftar"
        Me.btnDaftar.Size = New System.Drawing.Size(400, 44)
        Me.btnDaftar.Text = "Buat akun"
        Me.btnDaftar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDaftar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnDaftar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaftar.FlatAppearance.BorderSize = 0
        Me.btnDaftar.UseVisualStyleBackColor = False
        Me.btnDaftar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDaftar.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnDaftar.TabIndex = 13
        '
        'lnkMasuk
        '
        Me.lnkMasuk.Location = New System.Drawing.Point(400, 490)
        Me.lnkMasuk.Name = "lnkMasuk"
        Me.lnkMasuk.Text = "Sudah punya akun? Masuk"
        Me.lnkMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lnkMasuk.AutoSize = True
        Me.lnkMasuk.LinkColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.lnkMasuk.TabIndex = 14
        '
        'FormRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(860, 540)
        Me.pnlKiri.Controls.Add(Me.lblBrand)
        Me.pnlKiri.Controls.Add(Me.lblTagline)
        Me.Controls.Add(Me.pnlKiri)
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
        Me.Text = "ZuLaundry - Registrasi"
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
