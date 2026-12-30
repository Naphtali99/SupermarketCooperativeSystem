Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPass = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Location = New System.Drawing.Point(30, 33)
        Me.lblUser.TabIndex = 0
        Me.lblUser.Text = "Username:"
        Me.lblUser.AutoSize = True
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Location = New System.Drawing.Point(120, 30)
        Me.txtUsername.TabIndex = 1
        Me.txtUsername.Size = New System.Drawing.Size(220, 23)
        Me.lblPass.Name = "lblPass"
        Me.lblPass.Location = New System.Drawing.Point(30, 73)
        Me.lblPass.TabIndex = 2
        Me.lblPass.Text = "Password:"
        Me.lblPass.AutoSize = True
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Location = New System.Drawing.Point(120, 70)
        Me.txtPassword.TabIndex = 3
        Me.txtPassword.Size = New System.Drawing.Size(220, 23)
        Me.txtPassword.UseSystemPasswordChar = True
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Location = New System.Drawing.Point(120, 120)
        Me.btnLogin.TabIndex = 4
        Me.btnLogin.Size = New System.Drawing.Size(105, 34)
        Me.btnLogin.Text = "Login"
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Location = New System.Drawing.Point(235, 120)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Size = New System.Drawing.Size(105, 34)
        Me.btnExit.Text = "Exit"
        Me.ClientSize = New System.Drawing.Size(380, 200)
        Me.Controls.Add(Me.lblUser)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPass)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.btnExit)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "LoginForm"
        Me.Text = "Login"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.AcceptButton = Me.btnLogin
        Me.CancelButton = Me.btnExit
        Me.BackColor = System.Drawing.Color.FromArgb(225,240,255)
        Me.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnLogin.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExit.BackColor = System.Drawing.Color.Crimson
        Me.btnExit.ForeColor = System.Drawing.Color.White
        Me.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPass As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents btnLogin As System.Windows.Forms.Button
    Friend WithEvents btnExit As System.Windows.Forms.Button
End Class
