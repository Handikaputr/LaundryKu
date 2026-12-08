<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLogin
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
        Me.lblUsernameCap = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPasswordCap = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnMasuk = New System.Windows.Forms.Button()
        Me.lnkDaftar = New System.Windows.Forms.LinkLabel()
        Me.SuspendLayout()
        '
        'pnlKiri
        '
        Me.pnlKiri.Location = New System.Drawing.Point(0, 0)
        Me.pnlKiri.Name = "pnlKiri"
        Me.pnlKiri.Size = New System.Drawing.Size(340, 520)
        Me.pnlKiri.BackColor = System.Drawing.Color.FromArgb(15, 40, 60)
        Me.pnlKiri.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.Location = New System.Drawing.Point(40, 180)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.AutoSize = True
        Me.lblBrand.Text = "ZuLaundry"
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.lblBrand.TabIndex = 1
        '
        'lblTagline
        '
        Me.lblTagline.Location = New System.Drawing.Point(44, 242)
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
        Me.lblJudul.Location = New System.Drawing.Point(396, 90)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Text = "Selamat datang"
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblJudul.TabIndex = 3
        '
        'lblSub
        '
        Me.lblSub.Location = New System.Drawing.Point(400, 138)
        Me.lblSub.Name = "lblSub"
        Me.lblSub.AutoSize = True
        Me.lblSub.Text = "Masuk dengan akun yang sudah terdaftar."
        Me.lblSub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139)
        Me.lblSub.TabIndex = 4
        '
        'lblUsernameCap
        '
        Me.lblUsernameCap.Location = New System.Drawing.Point(400, 192)
        Me.lblUsernameCap.Name = "lblUsernameCap"
        Me.lblUsernameCap.AutoSize = True
        Me.lblUsernameCap.Text = "Username"
        Me.lblUsernameCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblUsernameCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblUsernameCap.TabIndex = 5
        '
        'txtUsername
        '
        Me.txtUsername.Location = New System.Drawing.Point(400, 216)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(400, 27)
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtUsername.TabIndex = 6
        '
        'lblPasswordCap
        '
        Me.lblPasswordCap.Location = New System.Drawing.Point(400, 264)
        Me.lblPasswordCap.Name = "lblPasswordCap"
        Me.lblPasswordCap.AutoSize = True
        Me.lblPasswordCap.Text = "Password"
        Me.lblPasswordCap.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblPasswordCap.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        Me.lblPasswordCap.TabIndex = 7
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(400, 288)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(400, 27)
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtPassword.UseSystemPasswordChar = True
        Me.txtPassword.TabIndex = 8
        '
        'btnMasuk
        '
        Me.btnMasuk.Location = New System.Drawing.Point(400, 348)
        Me.btnMasuk.Name = "btnMasuk"
        Me.btnMasuk.Size = New System.Drawing.Size(400, 44)
        Me.btnMasuk.Text = "Masuk"
        Me.btnMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnMasuk.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.btnMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMasuk.FlatAppearance.BorderSize = 0
        Me.btnMasuk.UseVisualStyleBackColor = False
        Me.btnMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMasuk.BackColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.btnMasuk.TabIndex = 9
        '
        'lnkDaftar
        '
        Me.lnkDaftar.Location = New System.Drawing.Point(400, 414)
        Me.lnkDaftar.Name = "lnkDaftar"
        Me.lnkDaftar.Text = "Belum punya akun? Daftar"
        Me.lnkDaftar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lnkDaftar.AutoSize = True
        Me.lnkDaftar.LinkColor = System.Drawing.Color.FromArgb(14, 116, 144)
        Me.lnkDaftar.TabIndex = 10
        '
        'FormLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(860, 520)
        Me.pnlKiri.Controls.Add(Me.lblBrand)
        Me.pnlKiri.Controls.Add(Me.lblTagline)
        Me.Controls.Add(Me.pnlKiri)
        Me.Controls.Add(Me.lblJudul)
        Me.Controls.Add(Me.lblSub)
        Me.Controls.Add(Me.lblUsernameCap)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPasswordCap)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.btnMasuk)
        Me.Controls.Add(Me.lnkDaftar)
        Me.BackColor = System.Drawing.Color.FromArgb(255, 255, 255)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AcceptButton = Me.btnMasuk
        Me.Name = "FormLogin"
        Me.Text = "ZuLaundry - Login"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlKiri As System.Windows.Forms.Panel
    Friend WithEvents lblBrand As System.Windows.Forms.Label
    Friend WithEvents lblTagline As System.Windows.Forms.Label
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblSub As System.Windows.Forms.Label
    Friend WithEvents lblUsernameCap As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPasswordCap As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents btnMasuk As System.Windows.Forms.Button
    Friend WithEvents lnkDaftar As System.Windows.Forms.LinkLabel

End Class
